# Dicol Lead .NET Backend

## Stack
- .NET 10 ASP.NET Core controller-based Web API
- SQL Server 2022+
- EF Core 10 database-first scaffolding
- Generic repository + unit of work
- JWT access tokens and rotating refresh sessions
- ASP.NET Core `PasswordHasher<TUser>` for PIN hashing

## Database-first workflow
1. Run `database/001_auth_schema.sql` in SQL Server Management Studio or Azure Data Studio.
2. Store the connection string outside source control:
   `dotnet user-secrets init --project src/DicolLead.Api`
   `dotnet user-secrets set "ConnectionStrings:DicolLead" "Server=localhost;Database=DicolLead;Trusted_Connection=True;TrustServerCertificate=True" --project src/DicolLead.Api`
3. Set a random JWT key of at least 32 bytes:
   `dotnet user-secrets set "Auth:SigningKey" "<random-secret>" --project src/DicolLead.Api`
4. Run `./scripts/scaffold-db.ps1 -ConnectionString "..."`. Review generated mappings before committing.
5. Run `dotnet restore`, `dotnet build`, then `dotnet run --project src/DicolLead.Api`.

## Important architecture note
EF Core `DbContext` already implements repository/unit-of-work semantics. This project includes a generic repository because requested, but business queries should remain in application services or dedicated query repositories rather than growing a large generic abstraction.

## OTP provider
`DevelopmentOtpSender` logs OTPs only in Development. Replace it with Azure Communication Services, Twilio Verify, or another production SMS provider before deployment. Never log production OTPs.

## Angular contract
The endpoints match the Angular Phase 1 implementation, including `/api/auth/pin/reset/resend`, credentialed refresh cookies, device listing, and device removal.
