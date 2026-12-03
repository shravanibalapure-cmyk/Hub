# Hub: Production Incident Management Platform

Hub helps a small engineering team coordinate during production incidents: assign roles, track status, post updates, keep a timeline, track action items and write postmortems.

**Status:** Planning approved in principle; no code yet. Open decisions are listed at the bottom. Do not implement beyond the current milestone without approval.

## Tech stack
- **Backend:** ASP.NET Core Web API on .NET 10 (controllers, ProblemDetails, Serilog)
- **Database:** SQLite + EF Core (code-first migrations, WAL mode)
- **Frontend:** Angular (standalone components, signals, lazy routes, reactive forms)
- **Styling:** Tailwind CSS
- **Auth (default):** ASP.NET Core Identity + JWT

## Architecture
Modular monolith: one API, one SPA. No microservices, CQRS or message bus.

```
Hub/
├─ src/
│  ├─ Hub.Api/             Controllers, auth, middleware, DI
│  ├─ Hub.Application/     Use-case services, DTOs, validators, workflow rules
│  ├─ Hub.Domain/          Entities, enums, domain rules (no dependencies)
│  ├─ Hub.Infrastructure/  DbContext, EF configurations, migrations, seeding
│  └─ hub-web/             Angular app + Tailwind
└─ tests/
   ├─ Hub.Domain.Tests/
   ├─ Hub.Application.Tests/
   ├─ Hub.Api.Tests/       WebApplicationFactory + real SQLite
   └─ (frontend specs + Playwright e2e live in hub-web)
```

Dependency direction: Api → Application → Domain; Infrastructure → Application/Domain. Domain depends on nothing.

## Domain model
Entities: `User`, `Service`, `Incident`, `IncidentService` (join), `IncidentParticipant`, `TimelineEntry`, `StatusUpdate`, `ActionItem`, `Postmortem` (1:1 with Incident).

- **Severity:** SEV1–SEV4
- **Status workflow:** Declared → Investigating → Identified → Mitigating → Monitoring → Resolved → Closed. Reopen goes back to Investigating. Invalid jumps are rejected server-side.
- **Participant roles (per incident):** Commander, CommsLead, Responder. Global roles: Admin, Member, Viewer.
- Incident has a human-friendly `Number` (INC-0042) and a concurrency `Version`.

## Conventions and rules
- **Business logic lives in Application services and the Domain**, never in controllers or scattered EF queries. The status workflow rules live in one place.
- **Timeline is append-only.** Every status, severity and role change writes a `TimelineEntry` automatically. Never update or delete entries.
- **Public updates (`StatusUpdate`) are separate from internal notes.**
- **Always UTC** in storage and the API; the UI converts to local time.
- **Optimistic concurrency** on Incident; return `409` on conflict.
- **Soft-delete/deactivate** Services and Users; never hard-delete anything referenced by incidents.
- An incident must always have exactly one Commander (handoff is an explicit action).
- Store enums as strings. Use DTOs at the API boundary; never expose entities.
- Errors use ProblemDetails. API base path is `/api/v1`. List endpoints are paginated.
- Keep it simple. Do not add libraries, abstractions or layers without a concrete need.
- Secrets never go in the repo (use user-secrets or environment variables).
- SQLite: keep transactions short; WAL mode on; regular file backups.

## Frontend conventions
- Standalone components, signals for state, lazy-loaded routes.
- One typed API client layer; one HTTP interceptor each for auth and errors.
- Shared UI components (button, badge, card, table, modal) built with Tailwind. Severity and status badge colors are defined once.
- The incident detail page (`/incidents/:id`) is the most important screen and must work on mobile.
- MVP uses polling (~10s) on the incident page, not SignalR.

## Testing
- **Unit (xUnit):** workflow transitions, severity rules, handoff invariants, MTTR calculation.
- **Application:** services against SQLite in-memory; assert timeline entries and permissions.
- **API integration:** `WebApplicationFactory` with a temp-file SQLite DB; auth, validation, `409`.
- **Frontend:** unit tests for services, guards and key components; a few Playwright e2e tests for the main flow.
- Every bug fix gets a regression test. No test shares a database. CI runs build, tests and lint on every PR.

## Milestones
- M0 Foundation: solution, EF/SQLite, Angular + Tailwind scaffold, CI, logging, error handling
- M1 Auth and users
- M2 Services and incident core (declare, list, detail, status/severity)
- M3 Collaboration (participants, handoff, timeline, stakeholder updates, polling)
- M4 Follow-through (action items, postmortem, close rules)
- M5 Insight and polish (dashboard, filters, metrics, status view, mobile/a11y)
- M6 Hardening (e2e, backups, config, Docker, docs)

## MVP scope
**In:** local auth and roles, service catalog, incident lifecycle, roles and handoff, timeline, stakeholder updates, action items, postmortem, dashboard, history, basic metrics.
**Out (later):** paging and on-call, Slack/Teams/email integrations, alert ingestion, real-time push, public customer status page, SSO, attachments, runbooks/templates.

## Working agreement
- Propose first, implement after approval. Work one milestone at a time.
- Each milestone ends with passing tests and a shippable state.
- Summarize what changed and what was verified when a milestone finishes.

## Open decisions (update when resolved)
1. Auth: local Identity + JWT (default, implemented in M1) vs. SSO/Entra ID
2. Real-time: polling (default) vs. live push
3. Postmortem enforcement for SEV1/SEV2: block close (default) vs. advisory
4. Hosting target: Docker on a single VM (default) vs. Azure App Service
5. Frontend test tooling: Jest + Playwright (default) vs. team standard
6. Any "out of MVP" item that is actually essential

## Commands
Run from the repo root unless noted.

```powershell
dotnet build Hub.sln                     # build API + tests
dotnet test Hub.sln                      # all .NET tests
dotnet run --project src/Hub.Api         # API on http://localhost:5205 (/health, /openapi/v1.json in Development)
dotnet ef migrations add <Name> --project src/Hub.Infrastructure --startup-project src/Hub.Api --output-dir Persistence/Migrations
cd src/hub-web; npm ci                   # install web deps
cd src/hub-web; npm start                # Angular dev server on :4200, proxies /health and /api to :5205
cd src/hub-web; npm run lint             # ESLint (angular-eslint)
cd src/hub-web; npx ng test --watch=false
cd src/hub-web; npx ng build
```

Migrations are applied automatically at API startup. CI: `.github/workflows/ci.yml`.

First admin and JWT key come from configuration, never the repo. For local dev (key is optional in Development; an ephemeral one is generated):

```powershell
dotnet user-secrets set "Seed:AdminEmail" "you@example.com" --project src/Hub.Api
dotnet user-secrets set "Seed:AdminPassword" "<10+ characters>" --project src/Hub.Api
dotnet user-secrets set "Jwt:SigningKey" "<32+ random characters>" --project src/Hub.Api   # required outside Development
```
Outside Development use env vars `Seed__AdminEmail`, `Seed__AdminPassword`, `Jwt__SigningKey`.
