# Module 00: Foundation (M0)

**Status:** Completed | **Depends on:** none | **Tracker:** [TASK.md](../TASK.md)

## Objective
An empty but fully wired app that builds, tests and runs in CI.

## Requirements
- Solution layout and dependency direction exactly as in CLAUDE.md (Api -> Application -> Domain; Infrastructure -> Application/Domain).
- API base path `/api/v1`; errors as ProblemDetails; Serilog logging; `/health` endpoint.
- SQLite via EF Core with WAL mode; code-first migrations.
- Swagger only in Development.
- Angular standalone app with routing, Tailwind, layout shell, dev proxy to API.
- CI: restore, build, test, lint for API and web.

## Backend tasks
- [x] 00.1 Solution + `Hub.Api`, `Hub.Application`, `Hub.Domain`, `Hub.Infrastructure`; test projects `Hub.Domain.Tests`, `Hub.Application.Tests`, `Hub.Api.Tests`
- [x] 00.2 Project references
- [x] 00.3 `HubDbContext`, SQLite connection string from configuration, WAL pragma on connection open, first empty migration
- [x] 00.4 Global exception handler (ProblemDetails), Serilog, `/health` (checks DB)
- [x] 00.5 Swagger/OpenAPI in Development only

## Frontend tasks
- [x] 00.6 Scaffold `hub-web` (standalone, routing, lazy routes), Tailwind, base layout shell
- [x] 00.7 `proxy.conf.json` to API; placeholder home page calling `/health` through a typed API client

## Database changes
- Empty initial migration; SQLite file path from config (`ConnectionStrings:Hub`); WAL enabled.

## CI / docs
- [x] 00.8 `.github/workflows/ci.yml`
- [x] 00.9 Fill CLAUDE.md "Commands"

## Testing criteria / exit
- `dotnet build` and `dotnet test` pass; `/health` integration test (real temp-file SQLite) passes; unhandled exception returns ProblemDetails; WAL mode verified by test.
- `ng build` and web unit tests pass; lint passes.
- Running API + web shows placeholder page calling `/health`.
