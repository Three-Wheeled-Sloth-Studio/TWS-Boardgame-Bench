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

See the architecture and implementation plan on `dev` as the project is bootstrapped.
