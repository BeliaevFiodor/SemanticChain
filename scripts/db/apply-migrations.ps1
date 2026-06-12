param(
    [string]$ConnectionString = "Host=localhost;Port=5432;Database=semantic_chain;Username=postgres;Password=postgres"
)

$ErrorActionPreference = "Stop"
$env:CONNECTIONSTRINGS__POSTGRES = $ConnectionString

Set-Location "$PSScriptRoot\..\.."
dotnet ef database update `
  --project data/src/SemanticChain.Data.Migrations/SemanticChain.Data.Migrations.csproj `
  --startup-project services/management/Management.Api/Management.Api.csproj
