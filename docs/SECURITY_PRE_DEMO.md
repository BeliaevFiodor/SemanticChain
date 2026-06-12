# Security Checklist (Pre-Demo)

## Must Have
- Remove all hardcoded secrets
- Use environment variables or secret store
- Encrypt sensitive values at rest
- TLS for service-to-service and UI-to-API paths
- Basic audit entries for config changes and run triggers

## Secrets
- API keys never logged
- Mask secrets in diagnostics
- Rotate test keys before demo

## Logging
- No prompt raw dumps with sensitive user data by default
- Use correlation_id for traceability

## Access (MVP)
- Single-user mode allowed
- Keep role/claims model deferred but planned