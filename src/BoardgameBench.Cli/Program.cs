using System.Text.Json;
using BoardgameBench.Core;

try
{
    var command = args.Length == 0 ? "help" : args[0].ToLowerInvariant();
    if (command is "help" or "--help" or "-h")
    {
        Console.WriteLine("Boardgame Bench: run [seed] [turns] | batch [count] [turns] [seed] | replay [seed] [turns]");
        return 0;
    }
    if (command is not ("run" or "batch" or "replay")) throw new ArgumentException("Unknown command.");
    uint seed = uint.Parse(args.ElementAtOrDefault(command == "batch" ? 3 : 1) ?? "12345");
    int turns = int.Parse(args.ElementAtOrDefault(command == "batch" ? 2 : 2) ?? "8");
    int count = command == "batch" ? int.Parse(args.ElementAtOrDefault(1) ?? "100") : 1;
    if (turns is < 1 or > 10000 || count is < 1 or > 100000) throw new ArgumentException("Turns must be 1..10000 and count 1..100000.");
    var outcomes = new List<object>();
    for (int i = 0; i < count; i++)
    {
        var scenarioSeed = checked(seed + (uint)i);
        GameState state = Simulation.Sample(scenarioSeed);
        for (int t = 0; t < turns; t++)
        {
            if (state.Aircraft.All(a => a.Health == 0) || state.Aircraft.Where(a => a.Health > 0).Select(a => a.Owner).Distinct().Count() < 2) break;
            var orders = state.Aircraft.Where(a => a.Health > 0)
                .Select(a => new Order(a.Id, a.Owner == 0 ? 0 : (t % 2 == 0 ? 0 : 1), 1)).ToArray();
            state = Simulation.Resolve(state, orders).State;
        }
        if (command == "replay")
        {
            GameState replay = Simulation.Sample(scenarioSeed);
            for (int t = 0; t < state.Turn; t++)
                replay = Simulation.Resolve(replay, replay.Aircraft.Where(a => a.Health > 0)
                    .Select(a => new Order(a.Id, a.Owner == 0 ? 0 : (t % 2 == 0 ? 0 : 1), 1)).ToArray()).State;
            if (Simulation.Checksum(state) != Simulation.Checksum(replay)) throw new InvalidOperationException("Replay diverged.");
        }
        outcomes.Add(new { seed = scenarioSeed, state.Turn, checksum = Simulation.Checksum(state),
            survivors = state.Aircraft.Where(a => a.Health > 0).GroupBy(a => a.Owner).ToDictionary(g => g.Key, g => g.Count()),
            hits = state.Events.Count });
    }
    Console.WriteLine(JsonSerializer.Serialize(new { command, rules = Simulation.RulesVersion, count, turns, outcomes }, new JsonSerializerOptions { WriteIndented = true }));
    return 0;
}
catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException or InvalidOperationException)
{
    Console.Error.WriteLine($"ERROR: {ex.Message} No game files were changed.");
    return 1;
}
