# Testing

## Commands

```bash
dotnet build Khata.Api.sln

dotnet test Khata.Api.Application.Unit.Tests/Khata.Api.Application.Unit.Tests.csproj
dotnet test Khata.Api.Infrastructure.Repository.Tests/Khata.Api.Infrastructure.Repository.Tests.csproj
dotnet test Khata.Api.WebApi.Integration.Tests/Khata.Api.WebApi.Integration.Tests.csproj
```

Repository tests use EF Core InMemory (no Postgres required).
Integration tests replace DbContext with InMemory via `KhataWebApplicationFactory`.

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project Khata.Api.Infrastructure \
  --startup-project Khata.Api.WebApi \
  --output-dir PersistentAdapters/PostgreSQL/Migrations

dotnet ef database update \
  --project Khata.Api.Infrastructure \
  --startup-project Khata.Api.WebApi
```
