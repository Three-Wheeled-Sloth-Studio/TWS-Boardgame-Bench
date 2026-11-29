# Boardgame Bench agent instructions

Apply the Three-Wheeled Sloth Studio development standards.

- Active development on `dev` only; `main` is stable. No feature branches. Promote only after explicit approval and QA.
- Read `docs/architecture.md`, `docs/guided-ideation.md`, `docs/model-routing.md`, and `docs/roadmap.md` before implementing related functionality.
- Treat guided ideation as first-class: interview the user, surface ambiguity and design tensions, preserve revisions, and never convert assistant proposals into accepted rules without explicit user approval.
- Preserve deterministic game rules independent of rendering, agent tooling, and inference providers.
- Make game state serializable, versioned, seeded, replayable, and validatable. No unvalidated LLM output may modify authoritative game state.
- LLMs serve development workflows. Do not add in-game generative-LLM dependencies without explicit scope approval. Small local classifiers are an optional exception.
- Local-first and subscription-aware. Paid API use must be explicitly authorized and budget bounded. Never silently switch billing modes.
- Detect available model services and their capabilities rather than relying on a hard-coded model list. Never extract subscription OAuth tokens or use private API endpoints.
- Keep external assets and original data non-destructive. Use clear status, errors, and recoverable actions.
- Compact icon-first UI, guided discovery/configuration, whole-set actions, cancellation, progress, and retries.
- Prefer Windows batch launchers and installation discovery over drive-specific paths.
- Add tests for routing, budgets, deterministic simulation, failure isolation, and state integrity before declaring a slice ready.
- Record QA status and remaining manual tests in documentation.
