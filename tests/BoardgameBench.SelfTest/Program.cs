using BoardgameBench.Core;
using System.Text.Json;

static void Require(bool condition, string reason)
{
    if (!condition) throw new Exception($"FAILED: {reason}");
}

static bool Rejects(GameState state, IReadOnlyList<Order> orders)
{
    try { Simulation.Resolve(state, orders); return false; }
    catch (ArgumentException) { return true; }
}

var initial = Simulation.Sample(42);
var orders = new[] { new Order("blue-1", 0, 2), new Order("red-1", 0, 2) };
var first = Simulation.Resolve(initial, orders);
var second = Simulation.Resolve(initial, orders.Reverse().ToArray());
Require(first.Checksum == second.Checksum, "order enumeration must not affect result");
Require(first.Checksum == Simulation.Resolve(Simulation.Sample(42), orders).Checksum, "same seed must replay");
Require(first.Checksum == Simulation.Checksum(first.State), "checksum matches state");
Require(initial.Turn == 0 && initial.Events.Count == 0, "original state is unchanged");
Require(Rejects(initial, [new("blue-1", 0, 1)]), "missing simultaneous order is rejected");
Require(Rejects(initial, [new("blue-1", 0, 1), new("blue-1", 0, 1)]), "duplicate order rejected");
Require(Rejects(initial, [new("blue-1", 0, 3), new("red-1", 0, 1)]), "illegal throttle rejected");
Require(Rejects(initial, [new("blue-1", 0, 1), new("unknown", 0, 1)]), "unknown actor rejected");
var deserialized = JsonSerializer.Deserialize<GameState>(JsonSerializer.Serialize(first.State))!;
Require(Simulation.Checksum(deserialized) == first.Checksum, "serialized snapshot checksum stable");
for (uint seed = 0; seed < 500; seed++)
{
    var state = Simulation.Sample(seed);
    for (int turn = 0; turn < 12; turn++)
    {
        var actions = state.Aircraft.Where(a => a.Health > 0).Select(a => new Order(a.Id, turn % 3 - 1, 1)).ToArray();
        if (actions.Length == 0) break;
        var output = Simulation.Resolve(state, actions);
        Require(output.State.Aircraft.All(a => a.Health >= 0), "nonnegative health invariant");
        Require(output.State.Turn == state.Turn + 1, "turn advances exactly once");
        state = output.State;
    }
}
Console.WriteLine("PASS: deterministic order, replay, rejection, serialization, and 500-seed invariants.");
