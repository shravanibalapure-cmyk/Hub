# Module 05: Insight and Polish (M5)

**Status:** Pending | **Depends on:** Module 04 | **Tracker:** [TASK.md](../TASK.md)

## Objective
Dashboard, history, metrics, stakeholder status view; accessibility and mobile polish.

## Requirements
- Dashboard: active incidents by severity, my open actions, prominent "Declare incident".
- History search/filters finalized; indexes verified against query plans.
- Metrics: MTTR (including reopened incidents), counts by severity/service, date range.
- Read-only `/status` page. Viewer role can read everything.
- Seeded ~5,000 incidents: each page under 1s.

## Backend tasks
- [ ] `GET /dashboard`, `GET /metrics/summary`, status-view endpoint
- [ ] Index review; seed tool for large dataset

## Frontend tasks
- [ ] Dashboard, metrics, status pages; finalized history filters
- [ ] Accessibility (keyboard, contrast, labels) and mobile pass

## Database changes
- Indexes only, as justified by query plans.

## Testing criteria
MTTR incl. reopened incidents, dashboard queries, Viewer access, performance check on seeded data.
