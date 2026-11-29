# Architecture baseline

Status: accepted design direction; implementation pending (2026-11-29).

## Purpose

A development workbench for designing, simulating, testing, and balancing TWS board and turn-based strategy games. Not a new monolithic game engine and not an OpenGame fork.

## Boundaries

1. **Guided design studio**: template-assisted ideation, user interview loop, ambiguity and tradeoff review, explicit decision acceptance, versioned human-readable rules, design-to-test traceability. See [guided ideation](guided-ideation.md). This proposes game rules but does not execute or authoritatively apply them.
2. **Strategy core**: engine-neutral, deterministic state transitions. Defines game/ruleset schemas, turn phases, actions, legal-action validation, entities, maps, resources, events, seeds, and replay logs. No UI, LLM calls, or engine dependencies.
3. **Simulation lab**: headless batch runner, reference/weak/random strategies, seed sweeps, scenario matrices, outcome metrics, regression comparisons, and reports. Reproduce any anomalous run from seed, configuration, and revision.
4. **Adapters**: Godot 4/C# as preferred game presentation; possible web preview later. Renderer only consumes state and submits proposed actions. Never owns authoritative rules.
5. **Development agent bridge**: task-oriented MCP or CLI operations to create projects/scenarios, inspect and validate rules, run experiments, review findings, and propose changes. No autonomous acceptance of quality-changing edits.
6. **Model router**: discovery, capabilities, policy-driven selection, quality evaluation, quota/cost accounting, and manual override. See model-routing.md.
7. **TWS integrations**: future adapters to TWS Model Library (model capability/quality registry), Asset Forge, Asset Library, World Forge, and existing repo workflows. Preserve loose coupling and versioned contracts.

## Canonical simulation pipeline

Scenario + rules revision + seed + agent policy -> legal proposed actions -> authoritative deterministic transition -> event log + checksums + metrics -> optional renderer/report.

All inference-generated proposals require schema validation and legal action verification. A failed, unavailable, or slow inference provider cannot corrupt a simulation or silently substitute an incomplete result.

## Near-term scope

AI for game *development*: code tasks, research, test scaffolding, scenario proposals, and interpreting measured results. Shipped games use conventional AI and deterministic logic. Small, bounded local classifiers comparable to Jev/Laya are an allowed future exception, provided deterministic fallback and explicit model/version tracking exist.

## First reference case

Programmed aerial combat: orders committed before resolution, deterministic maneuver and engagement phases, repeatable tactical outcomes, and headless comparative doctrine tests. Keep board topology abstract enough for hex, square, and non-grid games.

## OpenGame research

Reference only: inspect agent MCP tools, template source structure, headless simulation, game validation, and Studio UX. Reuse compatible ideas or appropriately licensed components after a dependency/license audit. Avoid coupling our runtime to OpenGame's browser-oriented game templates.
