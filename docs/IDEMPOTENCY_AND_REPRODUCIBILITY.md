# Idempotency and Reproducibility

## Idempotency
Request must accept:
- idempotency_key (required for external clients)
- correlation_id (optional)

Rules:
- Same idempotency_key + same caller scope + within TTL => return existing run
- Same idempotency_key + different payload hash => reject with conflict

## Reproducibility Snapshot
Store immutable run snapshot with:
- profile version
- pipeline version
- pipeline settings
- agent configs
- prompt versions
- runtime options
- DNA payload
- input task/context
- config_hash (SHA-256 over normalized payload)

## Hash Rules
- Canonical serialization
- Stable ordering of dictionaries/collections
- Exclude volatile fields (timestamps, generated ids)