# Semantic-Chain Monorepo

This repository is organized as one monorepo with multiple solutions and runnable layers.

## Repository Layout

- `core/` - execution engine and tests.
- `services/management/Management.Api` - management service host.
- `services/orchestrator-host/Orchestrator.Host` - host over execution core.
- `data/` - data model, postgres persistence, and migrations.
- `web/app` - React UI (Vite + TypeScript).
- `solutions/` - focused solution files:
  - `Core.slnx`
  - `Backend.slnx`
  - `Data.slnx`
  - `All.slnx`

## Local Run

### 1) Core tests

```powershell
dotnet test solutions/Core.slnx
```

### 2) Backend services

Run in separate terminals:

```powershell
dotnet run --project services/management/Management.Api/Management.Api.csproj
```

```powershell
dotnet run --project services/orchestrator-host/Orchestrator.Host/Orchestrator.Host.csproj
```

Default local endpoints:

- Management API: `http://localhost:5102`
- Orchestrator Host: `http://localhost:5101`

### 3) Data solution and DB scripts

```powershell
dotnet build solutions/Data.slnx
```

```powershell
./scripts/db/add-initial-migration.ps1
./scripts/db/apply-migrations.ps1
./scripts/db/generate-idempotent-sql.ps1
```

By default `Management.Api` uses EF InMemory if `ConnectionStrings:Postgres` is not configured. To use PostgreSQL set:

```powershell
$env:CONNECTIONSTRINGS__POSTGRES = "Host=localhost;Port=5432;Database=semantic_chain;Username=postgres;Password=postgres"
```

### 4) React UI

From `web/app`:

```powershell
npm install
npm run dev
```

UI default URL: `http://localhost:5173`

## Notes

- This environment did not have `npm` available during scaffolding, so the React app was created manually in Vite-compatible format.
- Once Node.js/npm is installed locally, run the commands above and the UI should work normally.
  
## Product and Architecture Docs

- docs/ACCEPTANCE_CRITERIA.md
- docs/EXECUTION_POLICY.md
- docs/IDEMPOTENCY_AND_REPRODUCIBILITY.md
- docs/DB_V1_INMEMORY_FIRST.md
- docs/SECURITY_PRE_DEMO.md
- docs/DATA_SOLUTION.md