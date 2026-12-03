# Hub Implementation Plan

Companion to [CLAUDE.md](CLAUDE.md). Work one milestone at a time. A milestone is done only when its exit criteria are met and tests pass. Tick boxes as work completes.

**Assumed defaults (change if the open decisions in CLAUDE.md are resolved differently):** Identity + JWT, polling, block close of SEV1/SEV2 without a published postmortem, Docker on a single VM, Jest + Playwright.

---

## Domain reference

**Status transitions (server-enforced)**

| From | Allowed to |
|---|---|
| Declared | Investigating |
| Investigating | Identified, Mitigating, Resolved |
| Identified | Investigating, Mitigating, Resolved |
| Mitigating | Monitoring, Investigating, Resolved |
| Monitoring | Resolved, Investigating |
| Resolved | Closed, Investigating (reopen) |
| Closed | none |

Close rule: SEV1/SEV2 need a published postmortem. Resolve requires a resolution summary.

**Permissions**

| Action | Who |
|---|---|
| Declare incident | Admin, Member |
| Change status/severity, assign roles, handoff, reopen | Incident's Commander, or Admin |
| Post notes, updates, create actions | Any participant (Admin/Member) |
| Edit postmortem | Commander, CommsLead, Admin |
| Manage users and services | Admin |
| Read everything | All authenticated users, including Viewer |

---

## M0: Foundation

**Goal:** an empty but fully wired app that builds, tests and runs in CI.

- [ ] Create solution and projects (`Hub.Api`, `Hub.Application`, `Hub.Domain`, `Hub.Infrastructure`) and test projects
- [ ] Set project references per the dependency direction in CLAUDE.md
- [ ] `HubDbContext`, SQLite connection, WAL mode, first (empty) migration
- [ ] Global exception handler returning ProblemDetails; Serilog; `/health` endpoint
- [ ] Swagger/OpenAPI in development only
- [ ] Scaffold Angular app (`hub-web`) with routing, Tailwind configured, base layout shell
- [ ] Dev proxy from Angular to API
- [ ] CI pipeline: restore, build, test, lint (API and web)
- [ ] Fill the "Commands" section of CLAUDE.md

**Exit criteria:** `dotnet test` and web tests pass in CI; running API and web together shows a placeholder page calling `/health`.

---

## M1: Auth and users

**Goal:** a secure shell with roles.

- [ ] `User` entity on ASP.NET Core Identity; `GlobalRole` (Admin/Member/Viewer), `IsActive`
- [ ] Seeded first admin from configuration (never hard-coded in the repo)
- [ ] `POST /auth/login`, `POST /auth/refresh`, `GET /auth/me`
- [ ] JWT bearer setup, authorization policies for each role
- [ ] `GET/POST/PATCH /users` (admin only); deactivation blocks login
- [ ] Angular: login page, auth service, token storage, auth interceptor, route guards, 401 handling
- [ ] Admin users page (list, create, change role, deactivate)

**Tests:** login success/failure, inactive user rejected, policy enforcement per role, guard behavior.

**Exit criteria:** an admin can sign in, create a user, and that user is limited by role.

---

## M2: Services and incident core

**Goal:** declare and track incidents through the lifecycle.

- [ ] `Service` entity + CRUD endpoints (soft-deactivate); services page
- [ ] `Incident`, `IncidentService` entities; unique `Number` generation (INC-0001...) that is safe under concurrency
- [ ] Workflow rules in the Domain (the transition table above) with unit tests
- [ ] `POST /incidents`, `GET /incidents` (filters, search, paging), `GET /incidents/{id}`, `PATCH /incidents/{id}`
- [ ] `POST /incidents/{id}/status`, `/severity`, `/reopen`; resolution summary required on resolve
- [ ] Optimistic concurrency (`Version`) with `409` handling
- [ ] Creator becomes initial Commander by default
- [ ] Angular: declare form, incidents list with filters, basic incident detail with status/severity controls, severity and status badges

**Tests:** every legal and illegal transition, concurrency conflict, filtering and paging, number uniqueness.

**Exit criteria:** an incident can be declared, moved through every status to Resolved, and reopened, with illegal moves rejected.

---

## M3: Collaboration (the war room)

**Goal:** the incident page is usable during a real incident.

- [ ] `IncidentParticipant` entity; assign/remove roles; exactly one Commander enforced
- [ ] `POST /incidents/{id}/handoff`
- [ ] `TimelineEntry` entity; automatic entries for status, severity, role and handoff changes; manual notes
- [ ] `StatusUpdate` entity and endpoints (public updates, separate from notes)
- [ ] Angular incident page: header (status, severity, Commander, elapsed time), timeline feed with note composer, stakeholder updates panel, participants panel, affected services
- [ ] Polling (~10s) with sensible pause when the tab is hidden
- [ ] Mobile layout for the incident page

**Tests:** timeline entry created for each change type, append-only enforcement, handoff invariants, permission checks, polling service.

**Exit criteria:** two users in different browsers can run an incident together and see each other's changes within the polling interval.

---

## M4: Follow-through

**Goal:** the full lifecycle, including learning.

- [ ] `ActionItem` entity and endpoints; incident-level and cross-incident (`/actions?assignee=me`)
- [ ] Deactivated user's items become unassigned
- [ ] `Postmortem` entity: draft, edit, publish
- [ ] Close rule: SEV1/SEV2 need a published postmortem; Closed incidents are read-only except action items
- [ ] Angular: action items panel and "My actions" page, postmortem editor and published view

**Tests:** close-rule matrix by severity, action assignment/unassignment, publish flow, read-only after close.

**Exit criteria:** a SEV1 incident cannot be closed until its postmortem is published; action items remain trackable after close.

---

## M5: Insight and polish

**Goal:** the MVP feels complete.

- [ ] `GET /dashboard`: active incidents (by severity) and my open actions
- [ ] Dashboard page with a prominent "Declare incident" button
- [ ] History search and filters finalized; indexes verified against the query plan
- [ ] `GET /metrics/summary` (MTTR, counts by severity and service, date range); metrics page
- [ ] Read-only `/status` page for stakeholders
- [ ] Accessibility pass (keyboard, contrast, labels) and mobile pass

**Tests:** MTTR calculation including reopened incidents, dashboard queries, access for Viewer role.

**Exit criteria:** dashboard, history, metrics and status view work with a seeded dataset (about 5,000 incidents) in under 1s per page.

---

## M6: Hardening and release

**Goal:** safe to run in production.

- [ ] Playwright e2e: login, declare, assign, update, resolve, postmortem, close
- [ ] Dockerfile(s) and compose; SQLite file on a persistent volume
- [ ] Automated SQLite backup job and a documented restore procedure (tested once)
- [ ] Production config and secrets handling; HTTPS, CORS, rate limiting on login, security headers
- [ ] Review log output for sensitive data
- [ ] README: setup, run, deploy, backup/restore, adding a migration

**Exit criteria:** a clean checkout can be deployed from the docs, and a backup restores successfully.

---

## Definition of done (every milestone)
- Code follows CLAUDE.md conventions; no unrelated refactors
- New behavior has tests; all tests pass locally and in CI
- Migrations included and apply cleanly on a fresh database
- CLAUDE.md and this plan updated (commands, decisions, ticked boxes)
- Short summary of what changed and what was verified

## Risks and mitigations

| Risk | Mitigation |
|---|---|
| SQLite write contention | WAL mode, short transactions; revisit only if real contention appears |
| Incident number collisions | Generate inside a transaction with a unique index and retry |
| Scope creep (integrations, real-time) | Keep the "out of MVP" list in CLAUDE.md; add only by explicit decision |
| Workflow rules scattered | Single transition table in the Domain, covered by unit tests |
| Tool unavailable during an incident | No external runtime dependencies; local data; `/health` monitored |
| Data loss | Scheduled backups with a tested restore (M6) |

## Next step
Confirm or change the six open decisions in CLAUDE.md, then start **M0**.
