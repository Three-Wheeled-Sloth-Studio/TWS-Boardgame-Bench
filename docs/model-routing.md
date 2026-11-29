# Model routing and budget policy

Status: policy design, not yet implemented. Goal: maintain task quality with minimal separately billed API use.

## Provider tiers

- **Subscription Codex CLI**: official interactive ChatGPT login and supported CLI invocation; allowance-limited, not a general free API. Respect CLI quota/availability and provider configuration. Never read/copy OAuth secrets or use private endpoints.
- **Local**: Ollama and LM Studio via verified loopback endpoints, with live model discovery, context/capability checks, VRAM/RAM fit, measured quality and latency. Integrate TWS Model Library when available; fall back to local measured registry if it is unavailable.
- **Metered API**: explicit provider/API key and pricing configuration. Off by default. No implicit migration from subscription CLI to API-key auth.

Tier ordering is task-dependent, not a universal fixed hierarchy. Prefer the cheapest *qualified* available route, accounting for task complexity, observed success, context requirements, time constraints, local hardware pressure, and remaining subscription allowance.

## Decision sequence

1. Classify task: complexity, risk, required context length, tool support, structured output, urgency, data sensitivity, and minimum quality tier.
2. Enumerate only healthy and authorized provider configurations. Check Codex CLI identity/mode so subscription billing is verified; an API-key-authenticated Codex CLI is a metered provider.
3. Match task to model capability profiles and recent evaluation results. Prefer a proven local model for bounded work; prefer subscription Codex for complex changes where local quality is insufficient.
4. Allow one or more quality-gated retries/reviews within configured time and token budgets. Do not retry blindly.
5. If subscription is unavailable/exhausted, consider a qualified local model. If local output fails a quality gate, propose a metered API fallback only when explicit permission and remaining budgets allow.
6. On insufficient authorization or exhausted budget, pause with a clear explanation and manual options. No silent paid fallback.
7. Persist an auditable routing decision: task ID/type, candidate model IDs, chosen route, reason, quality gate outcome, tokens or measured usage, estimated and actual billed cost if available, retry count, and fallback cause. Never log credentials or sensitive prompts by default.

## Quality gates

- Coding: applicable test/build/lint results, diff review, task acceptance criteria; unit tests alone do not guarantee semantics.
- Structured game data: strict schema validation, allowed value and reference checks, legal-action tests, simulation smoke tests.
- Research/documentation: source provenance, consistency checks, and human review for impactful conclusions.
- Model profiling: standardized prompts with outcomes, latency, context fit, and resource footprint; do not infer capability from parameter count alone.
- Manual approval required for destructive edits, uncertain semantics, and high-cost tasks.

## Cost protection (required from first executable slice)

- Paid API route disabled until user enables it and defines a per-task spend cap and rolling period cap.
- Default paid API budget = 0; when a cap cannot be verified, fail closed.
- Preflight cost estimate plus reserved budget; include retries, tools, and anticipated output.
- Reconcile billed usage after each call; reserve conservative worst case if provider usage is unavailable.
- Concurrency-safe reservation and accounting; persist across restarts.
- At 80% rolling budget, warn; at 100%, block new paid requests. Never auto-raise caps.
- Per-provider and per-model permission lists, cancellation, run summaries, and clear indication of whether a request is subscription/local/metered.
- An API key being present is not permission to spend it.

## Discovery and integration

Detect Ollama and LM Studio installations, endpoints, model inventories, context limits, model fit for local GPU/CPU resources, and health. Use guided configuration when missing. Query TWS Model Library for capability profiles if available; gracefully degrade without it. Benchmarks are versioned by model digest, quantization, hardware, runtime, and task profile.

Never claim a subscription provides unlimited usage. Model fallback is based on observed qualifications and budget, not marketing claims.
