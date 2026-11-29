using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BoardgameBench.Core;

public sealed record Aircraft(string Id, int Owner, int X, int Y, int Heading, int Health);
public sealed record Order(string AircraftId, int Turn, int Throttle);
public sealed record CombatEvent(int Turn, string Kind, string Actor, string Target, int Value);
public sealed record GameState(int Turn, uint Seed, IReadOnlyList<Aircraft> Aircraft, IReadOnlyList<CombatEvent> Events);
public sealed record TurnResult(GameState State, string Checksum);

/// <summary>A small deterministic reference ruleset, not a general aircraft physics model.</summary>
public static class Simulation
{
    public const string RulesVersion = "air-combat-v1";
    public static GameState Sample(uint seed) => new(0, seed,
        [new("blue-1", 0, 0, 0, 0, 3), new("red-1", 1, 6, 0, 2, 3)], []);

    public static TurnResult Resolve(GameState state, IReadOnlyList<Order> orders)
    {
        if (state.Aircraft.Count == 0) throw new ArgumentException("Scenario has no aircraft.");
        if (state.Aircraft.Select(a => a.Id).Distinct(StringComparer.Ordinal).Count() != state.Aircraft.Count)
            throw new ArgumentException("Duplicate aircraft ID.");
        if (state.Aircraft.Any(a => a.Health < 0 || a.Heading is < 0 or > 3))
            throw new ArgumentException("Invalid aircraft state.");
        var alive = state.Aircraft.Where(a => a.Health > 0).ToDictionary(a => a.Id, StringComparer.Ordinal);
        if (orders.Count != alive.Count || orders.Select(o => o.AircraftId).Distinct(StringComparer.Ordinal).Count() != orders.Count)
            throw new ArgumentException("Every living aircraft requires exactly one order.");
        foreach (var order in orders)
            if (!alive.ContainsKey(order.AircraftId) || order.Turn is < -1 or > 1 || order.Throttle is < 0 or > 2)
                throw new ArgumentException($"Illegal order for {order.AircraftId}.");

        // Resolve simultaneously from the same starting state; caller order does not matter.
        var byId = orders.ToDictionary(o => o.AircraftId, StringComparer.Ordinal);
        var moved = state.Aircraft.Select(a =>
        {
            if (a.Health == 0) return a;
            var order = byId[a.Id];
            var heading = (a.Heading + order.Turn + 4) % 4;
            var (dx, dy) = heading switch { 0 => (1, 0), 1 => (0, 1), 2 => (-1, 0), _ => (0, -1) };
            return a with { X = checked(a.X + dx * order.Throttle), Y = checked(a.Y + dy * order.Throttle), Heading = heading };
        }).OrderBy(a => a.Id, StringComparer.Ordinal).ToArray();
        var events = new List<CombatEvent>(state.Events);
        var damage = moved.ToDictionary(a => a.Id, _ => 0, StringComparer.Ordinal);
        // Adjacent opponents fire simultaneously; seed controls deterministic hit rolls.
        foreach (var attacker in moved.Where(a => a.Health > 0))
        foreach (var target in moved.Where(a => a.Health > 0 && a.Owner != attacker.Owner))
        {
            if (Math.Abs((long)attacker.X - target.X) + Math.Abs((long)attacker.Y - target.Y) > 2) continue;
            uint roll = Roll(state.Seed, state.Turn, attacker.Id, target.Id);
            if (roll % 100 >= 65) continue;
            damage[target.Id]++;
            events.Add(new(state.Turn + 1, "hit", attacker.Id, target.Id, 1));
        }
        var next = moved.Select(a => a with { Health = Math.Max(0, a.Health - damage[a.Id]) }).ToArray();
        var result = new GameState(state.Turn + 1, state.Seed, next,
            events.OrderBy(e => e.Turn).ThenBy(e => e.Actor, StringComparer.Ordinal).ThenBy(e => e.Target, StringComparer.Ordinal).ToArray());
        return new(result, Checksum(result));
    }

    private static uint Roll(uint seed, int turn, string actor, string target)
    {
        // FNV-1a over explicit UTF-8 bytes gives portable deterministic results.
        var bytes = Encoding.UTF8.GetBytes($"{RulesVersion}|{seed}|{turn}|{actor}|{target}");
        uint hash = 2166136261;
        foreach (byte value in bytes) { hash ^= value; hash = unchecked(hash * 16777619); }
        return hash;
    }

    public static string Checksum(GameState state)
    {
        var canonical = new
        {
            RulesVersion,
            state.Turn,
            state.Seed,
            Aircraft = state.Aircraft.OrderBy(a => a.Id, StringComparer.Ordinal).ToArray(),
            Events = state.Events.OrderBy(e => e.Turn).ThenBy(e => e.Actor, StringComparer.Ordinal).ThenBy(e => e.Target, StringComparer.Ordinal).ToArray()
        };
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(canonical))).ToLowerInvariant();
    }
}
