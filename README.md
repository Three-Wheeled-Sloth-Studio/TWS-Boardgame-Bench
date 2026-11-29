# TWS Boardgame Bench

Internal Three-Wheeled Sloth Studio workbench for building, testing, and balancing turn-based board and strategy games.

## Direction

- Simulation-first: deterministic rules and headless execution are independent of rendering.
- Development-time AI assistance, not LLM-dependent shipped games. Small local classifiers may be used where appropriate.
- Subscription-authenticated Codex first when it meets quality and quota needs; local Ollama and LM Studio are first-class alternatives; separately billed API calls are controlled fallbacks.
- Explicit budgets, cost visibility, provider health checks, and safe failure behavior from the beginning.
- Reuse existing TWS tools and Godot 4/C# workflows. OpenGame is a research reference, not a fork target.

## Development

- `main`: stable and reviewed.
- `dev`: active application development; no feature branches.
- No runtime or provider integrations are implemented yet.

## First simulation prototype (dev)

The `dev` branch contains a dependency-free .NET 8 simulation core, headless CLI, and self-test harness. This is a small programmed-air-combat reference ruleset, not production-ready flight physics.

- Double-click `scripts/verify-bench.bat` on Windows to build, self-test, and check replay.
- Use `scripts/launch-bench.bat run 12345 8` for one JSON simulation, or `batch 100 8 12345` for 100 runs.
- Read [slice 1 notes](docs/slice1-simulation.md), [architecture](docs/architecture.md), and [roadmap](docs/roadmap.md).

No LLM provider or paid API is called by this prototype. Build and Windows QA are pending.
