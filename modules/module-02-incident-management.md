# Module 02: Services and Incident Core (M2)

**Status:** Pending | **Depends on:** Module 01 | **Tracker:** [TASK.md](../TASK.md)

## Objective
Declare and track incidents through the lifecycle.

## Requirements
- Status workflow table from plan.md enforced in Domain, single location; illegal moves rejected (400/409 ProblemDetails).
- Resolve requires resolution summary. Reopen -> Investigating.
- `Number` INC-0001 unique under concurrency (transaction + unique index + retry).
- Optimistic concurrency `Version`; `409` on conflict.
- Creator becomes initial Commander. Services soft-deactivated.
- Permissions per plan.md (declare: Admin/Member; change status/severity/reopen: Commander or Admin).

## Backend tasks
- [ ] `Service` entity + CRUD + deactivate
- [ ] `Incident`, `IncidentService`; number generation
- [ ] `IncidentWorkflow` in Domain (transition table)
- [ ] `POST/GET /incidents`, `GET/PATCH /incidents/{id}` with filters, search, paging
- [ ] `POST /incidents/{id}/status|severity|reopen`
- [ ] Concurrency handling

## Frontend tasks
- [ ] Services page; declare form; incidents list with filters; basic detail with status/severity controls; shared severity/status badges (colors defined once)

## Database changes
- Tables `Services`, `Incidents`, `IncidentServices`; unique index on `Number`; indexes on Status, Severity, DeclaredAt; enums as strings; concurrency token.

## Testing criteria
Every legal/illegal transition (unit), concurrency conflict, filtering/paging, number uniqueness. Exit: declare -> every status -> Resolved -> reopen, illegal moves rejected.
