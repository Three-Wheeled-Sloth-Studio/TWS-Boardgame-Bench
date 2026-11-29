# Integration and source audit - 2026-11-29

Status: code/documentation inspection completed; no upstream code copied, no local executions or Windows hardware tests.

## Executive decisions

1. **Build an independent TWS simulator** with a pure .NET/C# rules assembly callable by headless test runner and a future Godot 4 renderer. This is an architectural recommendation pending a small .NET/Godot integration spike, not a benchmark.
2. **Borrow OpenGame patterns, not its engine**: schemas for bounded agent operations, workspace ownership, deterministic smoke tests, headless playtesting, and isolated generated drafts.
3. **Use TWS Model Library as a model *inventory* source**, not as a proven task-quality registry. Its implemented API cannot yet answer which model is best for a coding task. Boardgame Bench must create its own task benchmark store and later federate scores via an agreed extension.
4. **Keep the paid model gateway separate** from simulation, with explicit authorization, provider-specific identity verification and persistent budget reservations.

## OpenGame code inspection

Repository: https://github.com/nexu-io/opengame (main, 2026-11-29).

| Examined source | Observed behavior | Decision |
| --- | --- | --- |
| `shared/game-tools.ts` | MCP tool schemas for create/read/write/validate/simulate/playtest; explicit bounded inputs and read/write annotations | Adapt tool-design principles; define strategy domain tools independently |
| `game-projects.ts` | Shared local game workspace for HTTP and MCP, guarded game-relative paths, symlink checks, atomic JSON save, browser game entry parsing | Adapt workspace isolation, safe paths and atomic-write ideas; no direct import |
| `docs/opengame-setup.md` | Local stdio MCP requires a running checkout; shares MOTION_DATA_DIR with Studio; headless Chrome and FFmpeg for certain tests; auto-update option | Keep our MCP optional and local, never auto-update by default |
| `package.json` | Node 22.18+, large TS/React/Three/Hyperframes stack with Puppeteer and media-export dependencies | Avoid pulling that dependency graph into simulation core |
| `LICENSE` | Apache-2.0 | Conceptual reuse is straightforward; third-party and asset licensing still need file-level checks if copying code |

### Simulation limits

`openmotion_game_simulate` accepts 1-4 players, `idle`/`reference` or bounded tick-script routes, up to 10,000 ticks, running a deterministic `logic.js` without a browser. It can return summarized timeline snapshots. `openmotion_game_validate` exercises a 50-tick smoke test. `openmotion_game_playtest` launches an isolated headless Chromium interaction.

These are real tool-schema claims, **not evidence of balance quality**. They suit real-time/arcade-like tick loops; our turn resolution requires phases, simultaneous committed orders, legal-action checks, event sourcing, and seeded random streams. Separate game test harness and UI adapter. We should not claim the OpenGame engine supports those requirements today.

### Licensing and operational risks

OpenGame is Apache-2.0, but dependencies and bundled game media can carry their own licenses. Do not vendor any code/assets until NOTICE, dependency, and source-specific attribution checks. Its large repository and dynamic asset downloads create unnecessary installation and maintenance cost for our narrower scope. No installation, execution or security audit has been performed.

## TWS Model Library

Repository: https://github.com/Three-Wheeled-Sloth-Studio/TWS-Model-Library/tree/dev

Inspected `docs/API-CONTRACT.md`, `docs/HANDOFF-2026-11-29.md`, `docs/ARCHITECTURE.md`, `tws_model_library/server.py` and `inventory.py`.

### Implemented, not aspirational

- Python 3.11+ SQLite inventory, registered roots, read-only scans, basic GGUF/safetensors header checks, file identity and SHA-256-based duplicate candidates.
- Loopback-only GET API at `127.0.0.1:8767` by default: `/api/v1/health`, `/roots`, `/artifacts`, `/model-sets`, `/duplicates`, `/source-claims`, `/revision-observations`, and jobs.
- Optional read-only stdio MCP. Root changes/scans are CLI-driven; no HTTP mutation contract.
- Model-set completeness means presence of expected shards, not model loadability or task quality.
- Cross-platform Windows and real MCP client integration remain unverified per its handoff.
- Known configuration issue: CLI and MCP may use different default SQLite paths; explicit configuration is required until the shared-path fix lands.

### Boardgame Bench adapter

1. Probe loopback health with short timeout and verify service identity.
2. Read artifact/model-set inventory, recording provenance and physical model identity; treat unverified metadata conservatively.
3. Independently query Ollama and LM Studio runtime inventories and health; map runtime model names/digests to library artifacts only when identity evidence exists. Do not equate similar names with same weights.
4. Maintain local `task_evaluations` keyed by runtime, model revision/digest, quantization, hardware, task benchmark version, and measured metrics. Never invent scores for models not tested.
5. Expose a capabilities extension to Model Library via a future separately approved contract, not undocumented writes to its SQLite database.
6. If Model Library is unavailable, run with direct local runtime discovery and warn that provenance is incomplete.

**Important:** Model Library does not currently provide 'best model for task' decisions. That is new work. Boardgame Bench should own its development-task evaluation protocol and contribute results through a reviewed shared contract in a later slice.

## Other TWS game infrastructure

Parchment Worlds dev README describes a modular worldbuilding/project host with a portable `.pworld` concept and separate World Forge integration. Its `refs/architecture/hosted-deferred-stunt-persistence-v1.md` explicitly distinguishes native Character Forge validation/document ownership from Parchment project identity/revisions/storage. Follow the same boundary here: Boardgame Bench owns simulation revisions and rules; Parchment integration may provide linked setting and asset references later, not authoritative turn resolution.

Do not couple first slice to Parchment's current browser IndexedDB storage or Character Forge's RPG-specific rules. No shared playable board-game runtime was verified in this audit.

Asset Forge/World Forge are future asset/reference consumers, not prerequisites for deterministic simulation. Avoid modifying those repos in this slice.

## Proposed first executable vertical slice

- `src/BoardgameBench.Core/`: pure .NET library, typed `GameState`, `Scenario`, `CommittedOrder`, legal action validator, `ResolveTurn`, explicit PRNG seed/stream, event and stable checksum.
- `src/BoardgameBench.Cli/`: headless `validate`, `run`, `batch`, `replay` commands; JSON and summary output, error codes, cancellation.
- `tests/BoardgameBench.Core.Tests/`: same-seed and replay determinism, illegal order rejection, invariant and serialization tests.
- `samples/programmed-air-combat/`: two-player, two-plane minimal sample with simultaneous committed orders, bounded movement and deterministic firing.
- `scripts/launch-bench.bat`: discover installed .NET, guide installation if absent, then launch CLI (later GUI).
- No LLM connector or API call in first simulation slice. Routing/budget engine remains independent and is implemented in the next parallel-capable module only after its ledger tests.

## Open questions for implementation spike

- Choose .NET target against user-installed Godot version and SDK compatibility. Avoid hardcoding until verified.
- Define ruleset extensibility without making a sprawling universal board-game abstraction.
- Choose stable canonical JSON and RNG algorithm with versioning; .NET default `Random` should not be the long-lived replay contract.
- Decide how much of game definitions are data versus custom C# rulesets after first reference case.

## Validation performed

Repository files and public tool schemas read through GitHub connector. No source modification in external repositories. No runtime compilation, unit tests, interactive OpenGame validation, local model benchmarking, or Windows application QA performed. This document is a source audit and technical recommendation, not an implementation acceptance.
