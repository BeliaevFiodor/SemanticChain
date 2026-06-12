# Data Solution (Postgres, In-Memory First)

## Goals
- Keep execution core persistence-agnostic.
- Add dedicated data layer in a separate solution.
- Support current single-user/single-project mode with forward compatibility.

## Projects
- `data/src/SemanticChain.Data.Model` - entity model.
- `data/src/SemanticChain.Data.Abstractions` - repository contracts.
- `data/src/SemanticChain.Data.Postgres` - EF Core DbContext, mappings, repository implementations, DI registration.
- `data/src/SemanticChain.Data.Migrations` - design-time factory and migration host project.
- `solutions/Data.slnx` - focused data workflow solution.

## Core Domain Shape
- Catalog: prompt templates + immutable prompt versions + tags.
- Agents: definitions + immutable config versions + prompt-version binding.
- Pipelines: definitions + immutable versions + steps + transitions.
- Execution: run + run steps + candidates + gate decisions + metrics + artifacts.
- Governance: audit log + secret references.
- Experiments: experiment + variants + run links.

## Idempotency and Reproducibility
- `run` keeps `idempotency_key`, `caller_scope`, `config_hash`, `correlation_id`.
- Unique idempotency scope: `(project_id, caller_scope, idempotency_key)` when key is not null.
- Version tables use unique `(definition_id, version)` constraints.

## Runtime Behavior
- Management API uses `AddSemanticChainDataPostgres(connectionString)`.
- If connection string is not provided, DB provider falls back to EF InMemory for MVP runtime.
- If connection string is set, Npgsql provider is used.

## Migration Workflow
Use scripts from `scripts/db`:

```powershell
./scripts/db/add-initial-migration.ps1
./scripts/db/apply-migrations.ps1
./scripts/db/generate-idempotent-sql.ps1
```

Set connection string with env var:

```powershell
$env:CONNECTIONSTRINGS__POSTGRES = "Host=localhost;Port=5432;Database=semantic_chain;Username=postgres;Password=postgres"
```

## Deferred for Next Iteration
- First concrete migration file generation and schema validation on live PostgreSQL instance.
- Multi-project-per-user business rules beyond schema readiness.
- Artifact offloading to object storage for large payloads.
