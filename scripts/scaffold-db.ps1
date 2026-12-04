param([Parameter(Mandatory=$true)][string]$ConnectionString)
$ErrorActionPreference='Stop'
dotnet tool install --global dotnet-ef --version 10.0.0 2>$null
if ($LASTEXITCODE -ne 0) { dotnet tool update --global dotnet-ef --version 10.0.0 }
dotnet ef dbcontext scaffold $ConnectionString Microsoft.EntityFrameworkCore.SqlServer `
 --project src/DicolLead.Infrastructure `
 --startup-project src/DicolLead.Api `
 --context DicolLeadDbContext `
 --context-dir Persistence `
 --output-dir Persistence/Models `
 --namespace DicolLead.Infrastructure.Persistence.Models `
 --context-namespace DicolLead.Infrastructure.Persistence `
 --no-onconfiguring --use-database-names --force
