# Khata.Api

.NET 9 Clean Architecture API for the Khata personal & business ledger app.

## Stack

- ASP.NET Core Web API
- CQRS + MediatR + FluentValidation pipeline
- **EF Core** code-first + PostgreSQL migrations
- JWT OTP auth
- Offline sync push/pull
- QuestPDF statements

## Run

```bash
dotnet restore Khata.Api.sln
dotnet run --project Khata.Api.WebApi
```

Connection string: `ConnectionStrings:Postgres` in `appsettings.json`.

## Build / test

```bash
dotnet build Khata.Api.sln
dotnet test Khata.Api.Application.Unit.Tests/Khata.Api.Application.Unit.Tests.csproj
dotnet test Khata.Api.Infrastructure.Repository.Tests/Khata.Api.Infrastructure.Repository.Tests.csproj
dotnet test Khata.Api.WebApi.Integration.Tests/Khata.Api.WebApi.Integration.Tests.csproj
```

## Key endpoints

- `POST /api/v1/auth/send-otp|verify-otp|refresh`
- `GET|POST /api/v1/entities`
- `GET|POST /api/v1/entities/{id}/parties`
- `GET|POST /api/v1/entities/{id}/parties/{partyId}/entries`
- `GET|POST /api/v1/entities/{id}/products`
- `GET|POST /api/v1/entities/{id}/products/{productId}/stock-movements`
- `GET|POST /api/v1/entities/{id}/sellers`
- `POST /api/v1/sync/push` · `GET /api/v1/sync/pull`
- `POST /api/v1/pdf/party-statement`

Companion app: https://github.com/Samar1435/Khata.Mobile
