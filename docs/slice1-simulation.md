# Slice 1: Deterministic reference simulator

Status: source implemented on `dev`; **not compiled or executed in the hosted Linux runner** because the .NET SDK is unavailable. Windows and Godot integration remain untested.

## Design

- Pure `net8.0` C# core with no engine, LLM, network, or paid API dependency.
- Two opposing aircraft on an integer grid. Headings 0=east, 1=north, 2=west, 3=south; turn -1..1 and throttle 0..2.
- Each living aircraft submits exactly one validated order before a turn resolves. All movement comes from the same initial snapshot.
- Opposing aircraft within Manhattan range 2 exchange simultaneous damage with a seeded hash roll (65% hit threshold). This is a test mechanic, not real flight physics.
- Explicit rules version, deterministic FNV-1a hit roll over UTF-8 input, SHA-256 canonicalized state checksum, JSON snapshots and event history.
- The caller's order enumeration does not affect resolution. No hidden system RNG or wall-clock dependency.

## CLI

From project root with .NET SDK 8+ installed:

```
dotnet run --project src/BoardgameBench.Cli -- run 12345 8
dotnet run --project src/BoardgameBench.Cli -- batch 100 8 12345
dotnet run --project src/BoardgameBench.Cli -- replay 12345 8
dotnet run --project tests/BoardgameBench.SelfTest
```

Windows double-click entry points: `scripts/launch-bench.bat` and `scripts/verify-bench.bat`. The default launch prints help when invoked without arguments; pass `run`, `batch`, or `replay` arguments when launching from a terminal. All commands are read-only and print JSON/results to stdout. No generated files or model calls.

## QA

Self-test source covers input ordering, repeatability, illegal/missing/duplicate orders, immutable initial snapshots, JSON serialization checksum, and 500 seeds with 12 rounds of state invariants. It must be run on a .NET-equipped machine before marking the slice build-clean.

Known gaps: simplistic tactics and damage; no external scenario parser; no independent replay recording/loading; checksum uses a versioned but JSON-based canonical form; no CLI progress/cancellation on batch yet; no renderer; no GUI; no Godot adapter; no model router. These are not hidden behind a "ready" status.

## Next safe steps

1. Run `scripts/verify-bench.bat` on the Windows development machine and resolve compiler/runtime issues if any.
2. Introduce validated, versioned scenario and order-log files with replay from persisted orders, not just regenerated sample policy.
3. Add reference/weak/idle tactical policies, batch aggregation, deterministic seed partitioning, cancellation/progress, and comparison reports.
4. Validate .NET/Godot compatibility before connecting rendering; keep the core standalone.
5. Only then implement discovery and the budget-safe model router as an independent component.
