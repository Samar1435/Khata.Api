# Khata.Api

.NET 9 Clean Architecture API for the Khata personal & business ledger app.

## Stack

- ASP.NET Core Web API
- CQRS + MediatR
- **EF Core** code-first + PostgreSQL migrations
- JWT OTP auth
- Offline sync push/pull
- QuestPDF statements

## Projects

| Project | Role |
|---|---|
| `Khata.Api.WebApi` | HTTP endpoints |
| `Khata.Api.Application` | Commands, queries, services |
| `Khata.Api.Domain` | Entities, enums, rules |
| `Khata.Api.Infrastructure` | EF Core, JWT, PDF |
| `*.Unit.Tests` / `*.Repository.Tests` / `*.Integration.Tests` | Tests |

## Prerequisites

- .NET 9 SDK
- PostgreSQL 15+
- `dotnet tool install --global dotnet-ef --version 9.0.10`

## Configuration

`Khata.Api.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Postgres": "Host=localhost;Port=5432;Database=khata;Username=khata;Password=khata"
  }
}
```

## Run

```bash
dotnet restore Khata.Api.sln
dotnet run --project Khata.Api.WebApi
```

Migrations apply automatically on startup (`Database.Migrate()`).

Manual migrate:

```bash
dotnet ef database update \
  --project Khata.Api.Infrastructure \
  --startup-project Khata.Api.WebApi
```

## Build / test commands

```bash
dotnet build Khata.Api.sln
dotnet test Khata.Api.Application.Unit.Tests/Khata.Api.Application.Unit.Tests.csproj
dotnet test Khata.Api.Infrastructure.Repository.Tests/Khata.Api.Infrastructure.Repository.Tests.csproj
dotnet test Khata.Api.WebApi.Integration.Tests/Khata.Api.WebApi.Integration.Tests.csproj
```

## Companion app

Mobile: https://github.com/Samar1435/Khata.Mobile

## Docs

See `docs/` for architecture, multi-entity model, sync contract, and roadmap.
