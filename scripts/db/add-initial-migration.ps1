param(
    [string]$MigrationName = "InitialDataSchema"
)

$ErrorActionPreference = "Stop"
Set-Location "$PSScriptRoot\..\.."

dotnet ef migrations add $MigrationName `
  --project data/src/SemanticChain.Data.Migrations/SemanticChain.Data.Migrations.csproj `
  --startup-project services/management/Management.Api/Management.Api.csproj `
  --output-dir Migrations
