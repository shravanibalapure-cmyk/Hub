# Hub Task Tracker

Source of truth for progress. Derived from [plan.md](plan.md) and [CLAUDE.md](CLAUDE.md). Each module maps 1:1 to a milestone and has a detail file in [modules/](modules/).

**Status values:** Pending | Completed | Completed
A module is Completed only when its exit criteria are met and its tests pass.

## Overview

| # | Module | Milestone | Depends on | Status |
|---|---|---|---|---|
| 00 | [Foundation](modules/module-00-foundation.md) | M0 | none | Completed |
| 01 | [Auth and Users](modules/module-01-auth-users.md) | M1 | 00 | Completed |
| 02 | [Services and Incident Core](modules/module-02-incident-management.md) | M2 | 01 | Pending |
| 03 | [Team Coordination, Timeline and Updates](modules/module-03-team-coordination.md) | M3 | 02 | Pending |
| 04 | [Follow-through: Actions and Postmortem](modules/module-04-follow-through.md) | M4 | 03 | Pending |
| 05 | [Insight and Polish](modules/module-05-insight-polish.md) | M5 | 04 | Pending |
| 06 | [Hardening and Release](modules/module-06-hardening.md) | M6 | 05 | Pending |

Implementation order is strictly 00 -> 06. Working agreement: one module at a time; do not start the next without the previous passing its tests.

---

## Module 00: Foundation (Completed)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 00.1 | Create solution, 4 src projects, 3 test projects | none | Completed |
| 00.2 | Project references per dependency direction | 00.1 | Completed |
| 00.3 | `HubDbContext`, SQLite, WAL mode, first empty migration | 00.2 | Completed |
| 00.4 | Global ProblemDetails handler, Serilog, `/health` | 00.2 | Completed |
| 00.5 | Swagger/OpenAPI in development only | 00.4 | Completed |
| 00.6 | Angular `hub-web` with routing, Tailwind, layout shell | none | Completed |
| 00.7 | Dev proxy Angular -> API; placeholder page calling `/health` | 00.4, 00.6 | Completed |
| 00.8 | CI pipeline: restore, build, test, lint (API and web) | 00.1, 00.6 | Completed |
| 00.9 | Fill "Commands" section of CLAUDE.md | all above | Completed |

## Module 01: Auth and Users (Completed)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 01.1 | `User` on Identity, `GlobalRole`, `IsActive` | 00 | Completed |
| 01.2 | Seed first admin from configuration | 01.1 | Completed |
| 01.3 | `/auth/login`, `/auth/refresh`, `/auth/me` | 01.1 | Completed |
| 01.4 | JWT bearer + role authorization policies | 01.3 | Completed |
| 01.5 | `/users` GET/POST/PATCH (admin); deactivation blocks login | 01.4 | Completed |
| 01.6 | Angular login, auth service, token storage, interceptors, guards | 01.3 | Completed |
| 01.7 | Admin users page | 01.5, 01.6 | Completed |
| 01.8 | Tests (login, inactive user, policies, guards) | all above | Completed |

## Module 02: Services and Incident Core (Pending)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 02.1 | `Service` entity, CRUD, soft-deactivate; services page | 01 | Pending |
| 02.2 | `Incident`, `IncidentService`; concurrency-safe `Number` | 02.1 | Pending |
| 02.3 | Workflow transition table in Domain + unit tests | 00 | Pending |
| 02.4 | Incident endpoints: create, list (filter/search/page), get, patch | 02.2 | Pending |
| 02.5 | Status, severity, reopen endpoints; resolution summary rule | 02.3, 02.4 | Pending |
| 02.6 | Optimistic concurrency `Version` + `409` | 02.4 | Pending |
| 02.7 | Creator becomes initial Commander | 02.4 | Pending |
| 02.8 | Angular: declare form, list + filters, basic detail, badges | 02.5 | Pending |
| 02.9 | Tests (all transitions, conflict, paging, number uniqueness) | all above | Pending |

## Module 03: Team Coordination, Timeline and Updates (Pending)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 03.1 | `IncidentParticipant`; role assignment; exactly one Commander | 02 | Pending |
| 03.2 | Handoff endpoint | 03.1 | Pending |
| 03.3 | `TimelineEntry` (append-only), auto entries, manual notes | 03.1 | Pending |
| 03.4 | `StatusUpdate` entity + endpoints | 03.1 | Pending |
| 03.5 | Angular incident page (header, timeline, updates, participants, services) | 03.2-03.4 | Pending |
| 03.6 | ~10s polling, pause when tab hidden | 03.5 | Pending |
| 03.7 | Mobile layout | 03.5 | Pending |
| 03.8 | Tests (timeline per change, append-only, handoff, permissions, polling) | all above | Pending |

## Module 04: Follow-through: Actions and Postmortem (Pending)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 04.1 | `ActionItem` entity + endpoints (incident and `/actions?assignee=me`) | 03 | Pending |
| 04.2 | Deactivated user's items become unassigned | 04.1 | Pending |
| 04.3 | `Postmortem` entity: draft, edit, publish | 03 | Pending |
| 04.4 | Close rule (SEV1/SEV2 need published postmortem); read-only after close | 04.3 | Pending |
| 04.5 | Angular: actions panel, My actions, postmortem editor/view | 04.1, 04.3 | Pending |
| 04.6 | Tests (close matrix, assignment, publish, read-only) | all above | Pending |

## Module 05: Insight and Polish (Pending)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 05.1 | `GET /dashboard` + dashboard page | 04 | Pending |
| 05.2 | History search/filters; index verification | 04 | Pending |
| 05.3 | `GET /metrics/summary` (MTTR etc.) + metrics page | 04 | Pending |
| 05.4 | Read-only `/status` page | 04 | Pending |
| 05.5 | Accessibility and mobile pass | 05.1-05.4 | Pending |
| 05.6 | Tests + 5,000-incident performance check | all above | Pending |

## Module 06: Hardening and Release (Pending)

| ID | Task | Depends on | Status |
|---|---|---|---|
| 06.1 | Playwright e2e main flow | 05 | Pending |
| 06.2 | Dockerfile(s), compose, persistent SQLite volume | 05 | Pending |
| 06.3 | Backup job + tested restore procedure | 06.2 | Pending |
| 06.4 | Prod config/secrets, HTTPS, CORS, login rate limit, security headers | 05 | Pending |
| 06.5 | Log review for sensitive data | 06.4 | Pending |
| 06.6 | README (setup, run, deploy, backup, migrations) | all above | Pending |

---

## Open decisions (defaults assumed, see CLAUDE.md)
Auth Identity+JWT; polling; block close for SEV1/SEV2; Docker on single VM; Jest + Playwright.
