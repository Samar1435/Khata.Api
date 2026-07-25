# Architecture

## Repositories

| Repo | Path | Stack |
|---|---|---|
| [Khata.Api](https://github.com/Samar1435/Khata.Api) | API | .NET 9 Clean Architecture + EF Core + PostgreSQL |
| [Khata.Mobile](https://github.com/Samar1435/Khata.Mobile) | Mobile | Expo React Native + NativeWind |

## API layers

| Layer | Project | Responsibility |
|---|---|---|
| WebApi | `Khata.Api.WebApi` | Controllers, auth middleware, OpenAPI |
| Application | `Khata.Api.Application` | Commands/Queries, services, ports, validators |
| Domain | `Khata.Api.Domain` | Entities, enums, guards, exceptions |
| Infrastructure | `Khata.Api.Infrastructure` | EF Core DbContext, repositories, JWT, PDF |

## Persistence

- **EF Core** code-first with PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- Migrations live in `Khata.Api.Infrastructure/PersistentAdapters/PostgreSQL/Migrations`
- `Database.Migrate()` runs on API startup
- Sync uses LWW by `UpdatedAtUtc` + monotonic `SyncVersion`

## Mobile

Expo TypeScript app with:

- Entity switcher (personal + businesses)
- Local pending change queue (SQLite)
- Sync push/pull against `/api/v1/sync`

## Data flow

Mobile writes locally → marks `pending_sync` → on connectivity pushes batch → server LWW by `updated_at` / `sync_version` → pull delta applies to local DB.
