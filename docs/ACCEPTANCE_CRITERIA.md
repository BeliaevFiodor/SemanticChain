# Acceptance Criteria (MVP v1)

## Scope
- Single user
- Single project
- In-memory persistence
- Local run of all layers

## AC-01: Single Run Engine
- Given a valid run request, pipeline executes and returns result.
- Output includes selected candidates and metrics.

## AC-02: Reproducibility
- Each run stores a deterministic config hash (SHA-256).
- Same config => same hash.
- Config changes => different hash.

## AC-03: Idempotency
- Repeated submit with same idempotency key does not create duplicate run.

## AC-04: Configurable Execution Guards
- Retry/restart/loop limits are configurable.
- Default for each guard is `1`.

## AC-05: Pipeline Fallback Behavior
- If no gate output exists, selected candidates fall back to last agent output.

## AC-06: Local End-to-End
- Core tests pass.
- Management API and Orchestrator Host run locally.
- UI can submit run request and show metrics.

## AC-07: Security Baseline Before Demo
- No plaintext secrets in code/config.
- Secret values encrypted or sourced from secret provider.