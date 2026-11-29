# Roadmap and verification

## Slice 0: Research and foundation (current)

- [x] Initialize public repository and dev branch.
- [x] Record scope, architectural boundaries, model routing, and spend controls.
- [x] Audit relevant OpenGame source, schemas, runtime architecture and top-level licensing (file-level dependency/asset review remains open if code is copied).
- [x] Inspect TWS Model Library dev HTTP/MCP inventory implementation and Parchment Worlds project ownership boundaries. No existing Godot boardgame runtime was verified. See integration audit.
- [ ] Validate .NET/Godot runtime compatibility and choose a target framework on the actual Windows development machine.

Audit result: [Integration and source audit](integration-audit-2026-11-29.md). Recommended first executable implementation uses a pure C#/.NET core, CLI simulator and optional Godot view. Model Library is not yet a model-quality registry.

## Slice 1: Executable simulation core

- [x] Initial C# state/order contract, seeded rules, event log, checksums and sample replay (in-memory, no persisted order log yet).
- [x] Minimal programmed aerial combat sample with simultaneous orders.
- [x] Dependency-free self-test source for legal actions, same-seed replay and invariants.
- [x] Headless run/batch/replay CLI and Windows launch/verification scripts.
- [ ] **Run .NET build and tests** on SDK-equipped Windows machine; no SDK available in current runner.
- [ ] Add durable scenario/order files with versioned replay input.
- [ ] Add reference/weak/idle policies, aggregated outcomes, cancellation and batch progress.

See [slice 1 simulator notes](slice1-simulation.md). This is a partial implementation, not an accepted completed slice.

## Guided ideation and requirements (first-class product workflow)

- [x] Specify template entry points, active user interview, ambiguity/tension detection, explicit decisions, persistence and review gates.
- [ ] Add an ideation design store and revisioned vision/rules/decision/issue contracts.
- [ ] Build an interview loop with guided alternatives, defer/revise/accept, save and resume.
- [ ] Add explicit contradiction and tension review with design-to-test traceability.
- [ ] Produce user-approved implementation briefs and use simulation feedback to reopen design questions.

See [guided ideation specification](guided-ideation.md). Not yet implemented. This can progress as a separate slice after initial simulator QA.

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

Research and integration audit are complete. A C# simulation prototype, CLI, self-test harness, and Windows launch scripts are committed to dev, but have not been compiled or run here. No provider connector, budget enforcement, GUI, or Godot renderer is implemented yet.
