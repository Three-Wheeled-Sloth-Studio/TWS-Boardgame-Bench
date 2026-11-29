# Guided ideation and game-design interview

Status: accepted product requirement, design specification only. Not implemented.

## Goal

The workbench must help a creator turn a vision into an internally consistent, testable game design through an **active collaborative interview**, not merely turn one prompt into a code scaffold. Templates are starting points and suggestions, never hidden constraints or silently accepted rules.

This is a first-class workflow alongside simulation and implementation. It must work for board games, tabletop strategy games, tactical simulations, and later digital games.

## Entry points

- **Describe a game**: free-form user vision, existing notes, examples, desired experiences, design influences, constraints, and optional artifacts.
- **Start from a template**: e.g. programmed simultaneous-orders combat, hex tactics, worker placement, deck/hand management, area control, asymmetric factions, logistics and economic simulation, campaign progression, solo/cooperative scenarios.
- **Import an existing design**: accept a rules document or current project and interview the author about gaps and ambiguities without overwriting it.
- **Explore alternatives**: begin with a rough mechanic or central tension, compare candidate designs, and preserve experiments as branches of design proposals (not Git branches).

The template catalog should capture scope, target experience, design variables, known pitfalls, example turn, testable invariants, and extension points. Avoid implying that every game must use a grid, fixed phases, or combat.

## Guided interview loop

1. **Reflect the vision**: summarize player fantasy, genre, target audience, desired complexity, intended session length and medium; label inferred assumptions.
2. **Map design dimensions**: player count, victory/loss conditions, agency, turn structure, action economy, information visibility, randomness, resources, spatial model, conflict, progression, pacing, social dynamics, accessibility and implementation constraints.
3. **Prioritize uncertainty**: identify the highest-impact unknowns or contradictions and ask one focused question at a time (or a small coherent group when the user prefers). Provide 2-4 concrete alternatives with tradeoffs and a free-form option.
4. **Challenge constructively**: surface tensions between goals, e.g. deep simulation vs short turns, hidden information vs perfect planning, simultaneous orders vs easy reversibility, asymmetry vs balance. State why they matter and propose resolution strategies. Do not quietly decide for the author.
5. **Capture decision**: record the answer, rationale, alternatives rejected/deferred, source, confidence, affected rules, and whether the choice is locked, provisional or unresolved.
6. **Update design**: maintain readable rules, machine-checkable constraints, diagrams/examples where useful, and a traceability map from design intent -> mechanics -> tests.
7. **Play out examples**: generate example turns and edge cases, then present uncovered ambiguities. Simulate only after sufficient rules are defined. Do not pretend a narrative example is deterministic evidence.
8. **Review a checkpoint**: show what is decided, unknown, conflicting, and ready for prototype. User approves a design revision before it is promoted to an implementation brief.
9. **Repeat** when simulation, playtesting, or implementation evidence uncovers a problem. Explicitly re-open implicated design decisions, preserving prior versions.

## Interview policy

- Ask questions with practical consequences; avoid endless interrogation.
- Recognize creative intent and protect non-negotiable design pillars.
- Offer an **I don't know yet / explore options** path and a **defer** option.
- Distinguish *contradiction* (cannot both hold) from *tension* (tradeoff) and *unspecified* (missing rule). Show the exact affected rules and an illustrative counterexample.
- Ask before making material choices; permit sensible temporary assumptions for disposable prototypes when the user approves.
- User can override, revise, skip, pause and resume at any stage. Never treat a model-generated rule as authored fact.
- Budget and model routing policy applies to interviews. Preserve a no-cloud/local-only mode, record model provenance for generated suggestions without leaking private vision documents.
- The assistant must never imply it can guarantee fun, balance, novelty or market fit from the interview alone.

## Design artifacts and traceability

Each game project should maintain versioned design records:

- `vision.md`: central experience, design pillars, target audience, boundaries.
- `decisions.json`: IDs, question, chosen answer, rationale, alternatives, status, source/user approval, timestamps, dependencies.
- `rules.md`: human-readable complete rules, terminology glossary, turn examples.
- `rules.schema.json` or typed domain representation: validated elements where feasible, without forcing all rules into a lossy generic schema.
- `issues.json`: ambiguity, contradiction, tension, open question, severity, evidence, resolution, affected decision/rule IDs.
- `playtest-plan.md`: hypotheses, cases, observation metrics, pass/fail or review thresholds.
- `design-handoff.md`: approved requirements, assumptions, unresolved risks, prototype scope, acceptance criteria.

These names are proposed, not yet code-level schemas. Each revision should have a stable ID and a human-readable summary. Keep proposals/drafts separate from approved state. All generated changes require explicit acceptance; accepted decisions never disappear silently.

## UX

Compact project dashboard: **Vision**, **Interview**, **Rules**, **Open Questions**, **Prototype**, **Playtests**. Interview area should show the current question, its impact, alternatives/tradeoffs, and an always-visible summary of design decisions. Provide quick actions: Accept, Revise, Defer, Explore, Back, Resume. State when the model is working and why. Support import, review-all, and batch resolution of independent low-risk issues, but never auto-accept major tradeoffs.

A creator must be able to leave mid-interview and resume the exact context without starting over.

## Integration boundaries

- The ideation assistant proposes; **the user owns design authority**.
- The strategy core remains authoritative for executable rules and deterministic simulation.
- An approved design revision may generate an implementation proposal, test suite and scenario fixtures. It does not directly mutate a game project without review.
- Use TWS Model Library for model inventory when available; evaluate actual interview/design quality with task-specific benchmarks in the future.
- A Godot scene, rendering framework, or LLM is not required to edit game requirements.

## Acceptance tests for the eventual feature

1. Starting from a vision prompt identifies missing win conditions and turn sequencing and requests clarification.
2. A stated desire for simultaneous hidden orders plus free reaction to each opponent's move produces a clearly labeled tension and meaningful options.
3. Selecting one option updates both the human-readable rule and decision record; rejecting it leaves authoritative rules unchanged.
4. A user can defer, leave, resume and see all unresolved questions in priority order.
5. An imported rules document is preserved, with proposed changes shown separately.
6. When a rule changes, linked acceptance tests and design decisions are flagged for review.
7. Model outage, quota exhaustion, or budget denial leaves saved interview work intact and explains the interruption without silently switching to paid API.
8. The system can export a concise implementation handoff with clear locked/provisional/unknown decisions.
9. Different templates can use different turn structures and map models without forcing an inappropriate common rule.
10. Multiple plausible solutions to a design tension are presented with drawbacks, and no choice is marked approved absent user action.

## Release staging

- **Design v0**: templates, persisted vision/decisions/issues, manual guided interview with explicit acceptance.
- **Design v1**: contradiction/tension detection, example-turn generation, revision traceability and implementation handoff.
- **Design v2**: simulation/playtest feedback closes the loop and identifies which assumptions need re-interview.

Do not block finishing the existing headless simulator on the full design-studio scope. This feature is foundational to the eventual product workflow, but should be sliced separately.
