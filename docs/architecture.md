# Architecture

## Repositories

| Repo | Stack |
|---|---|
| [Khata.Api](https://github.com/Samar1435/Khata.Api) | .NET 9 Clean Architecture + EF Core + PostgreSQL |
| [Khata.Mobile](https://github.com/Samar1435/Khata.Mobile) | Expo React Native + NativeWind + SQLite |

## API layers

| Layer | Project | Responsibility |
|---|---|---|
| WebApi | `Khata.Api.WebApi` | Controllers, auth middleware, OpenAPI |
| Application | `Khata.Api.Application` | Commands/Queries, services, ports, validators, MediatR pipeline |
| Domain | `Khata.Api.Domain` | Entities, enums, guards, exceptions |
| Infrastructure | `Khata.Api.Infrastructure` | EF Core DbContext, repositories, JWT, PDF |

## Persistence

- **EF Core** code-first with PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- Migrations in `Khata.Api.Infrastructure/PersistentAdapters/PostgreSQL/Migrations`
- `Database.Migrate()` on startup for relational providers; `EnsureCreated()` for in-memory tests
- Sync uses LWW by `UpdatedAtUtc` + monotonic `SyncVersion`

## Domain tables

users, otp_challenges, refresh_tokens, entities, parties, ledger_entries, products, sellers, stock_movements, sync_counters

## Mobile

- Entity switcher (personal + businesses)
- Local SQLite + pending_sync queue
- Sync push/pull against `/api/v1/sync`
