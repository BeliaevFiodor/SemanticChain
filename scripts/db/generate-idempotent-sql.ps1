param(
    [string]$OutputPath = "data/sql/deploy-idempotent.sql"
)

$ErrorActionPreference = "Stop"
Set-Location "$PSScriptRoot\..\.."

$directory = Split-Path $OutputPath -Parent
if (-not (Test-Path $directory)) {
    New-Item -Path $directory -ItemType Directory | Out-Null
}

dotnet ef migrations script `
  --idempotent `
  --project data/src/SemanticChain.Data.Migrations/SemanticChain.Data.Migrations.csproj `
  --startup-project services/management/Management.Api/Management.Api.csproj `
  --output $OutputPath
