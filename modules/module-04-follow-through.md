# Module 04: Follow-through: Actions and Postmortem (M4)

**Status:** Pending | **Depends on:** Module 03 | **Tracker:** [TASK.md](../TASK.md)

## Objective
Complete the lifecycle including learning: action items, postmortems, close rules.

## Requirements
- Action items per incident plus cross-incident `/actions?assignee=me`; deactivated user's items become unassigned.
- Postmortem 1:1 with Incident: draft, edit, publish. Edit: Commander, CommsLead, Admin.
- Close rule: SEV1/SEV2 require published postmortem (default decision). Closed incidents read-only except action items.

## Backend tasks
- [ ] `ActionItem` entity + endpoints (paginated)
- [ ] Unassign on user deactivation
- [ ] `Postmortem` entity + draft/edit/publish endpoints
- [ ] Close rule and read-only enforcement in Application services

## Frontend tasks
- [ ] Action items panel; "My actions" page; postmortem editor and published view

## Database changes
- `ActionItems`, `Postmortems` (unique IncidentId); migration.

## Testing criteria
Close-rule matrix by severity, assignment/unassignment, publish flow, read-only after close. Exit: SEV1 cannot close until postmortem published; actions trackable after close.
