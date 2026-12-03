# Module 03: Team Coordination, Timeline and Updates (M3)

**Status:** Pending | **Depends on:** Module 02 | **Tracker:** [TASK.md](../TASK.md)

## Objective
The incident page (war room) is usable during a real incident: roles, handoff, append-only timeline, public updates.

## Requirements
- Per-incident roles Commander/CommsLead/Responder; exactly one Commander at all times; handoff is explicit.
- Timeline is append-only; every status, severity, role and handoff change writes a `TimelineEntry` automatically; manual notes allowed.
- `StatusUpdate` (public) separate from internal notes.
- Polling ~10s, paused when tab hidden. Must work on mobile.

## Backend tasks
- [ ] `IncidentParticipant`; assign/remove roles; invariants
- [ ] `POST /incidents/{id}/handoff`
- [ ] `TimelineEntry`; auto-writing in Application services; notes endpoint; no update/delete paths
- [ ] `StatusUpdate` entity + endpoints

## Frontend tasks
- [ ] Incident page: header (status, severity, Commander, elapsed), timeline feed + note composer, updates panel, participants panel, affected services
- [ ] Polling service; mobile layout

## Database changes
- `IncidentParticipants` (unique incident+user; unique Commander per incident), `TimelineEntries`, `StatusUpdates`; migration.

## Testing criteria
Timeline entry per change type, append-only enforcement, handoff invariants, permissions, polling service. Exit: two users in different browsers see each other's changes within the polling interval.
