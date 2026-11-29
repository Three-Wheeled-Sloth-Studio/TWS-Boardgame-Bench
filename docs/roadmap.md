# Roadmap and verification

## Slice 0: Research and foundation (current)

- [x] Initialize public repository and dev branch.
- [x] Record scope, architectural boundaries, model routing, and spend controls.
- [ ] Audit relevant OpenGame source and its dependencies/licenses, not a fork.
- [ ] Inspect TWS Model Library interface and existing Godot/boardgame repositories before choosing adapters.

## Slice 1: Executable simulation core

- Define versioned scenario/state/action schemas, seed policy, rule interface, event log, checksums, replay.
- Implement one minimal programmed aerial combat scenario (or similarly small deterministic turn case).
- Unit and property tests for legal action validation, deterministic replay, state invariants.
- Headless batch command with reference, weak, and idle policies; report sample count, wins, duration, and seed distribution.
- Windows batch launcher for routine use.

## Slice 2: Model routing foundation

- Detect Codex CLI auth mode safely via supported status/config surfaces, Ollama, and LM Studio; do not expose credentials.
- Discover live local models and establish versioned capability measurements.
- Implement task profiles, configurable quality gates, local/subscription selection, explicit metered opt-in.
- Budget ledger, reservations, estimates, warnings, hard stops, failure recovery and cancellation.
- Tests for routing accuracy, no surprise billed mode, budget exhaustion and concurrent requests.

## Slice 3: Workbench UI and agent bridge

- Compact project/scenario management, simulations, queue/progress, result comparison, review and acceptance.
- Local MCP/CLI bridge for safe, explicit operations.
- Export or adapter integration for Godot 4/C#.
- Cross-project discovery of TWS Model Library/Asset Forge/World Forge as relevant.

## QA gates

- No production promotion without explicit approval.
- Every run records engine/schema revision and seed; same inputs yield same result.
- Running without any LLM provider must still allow core simulation.
- Paid routes remain disabled by default and never fire during local-only or subscription-only runs.
- Tests distinguish an exhausted subscription from a broken CLI; failure never silently changes billing route.
- Existing user projects and assets remain untouched until an explicit import/accept operation.

## Known limitations

Only research/planning and repository bootstrap are complete. No executable simulator, model connector, budget enforcement, Windows launcher, or UI is implemented yet.
