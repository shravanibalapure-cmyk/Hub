# Module 06: Hardening and Release (M6)

**Status:** Pending | **Depends on:** Module 05 | **Tracker:** [TASK.md](../TASK.md)

## Objective
Safe to run in production from a clean checkout.

## Requirements
- Playwright e2e of the main flow; Docker on a single VM with SQLite on a persistent volume; automated backups with tested restore; HTTPS, CORS, login rate limiting, security headers; no sensitive data in logs; README.

## Backend tasks
- [ ] Production config and secrets handling; rate limiting on login; security headers; CORS
- [ ] Backup job (SQLite online backup) + restore procedure
- [ ] Log review

## Frontend tasks
- [ ] Playwright e2e: login, declare, assign, update, resolve, postmortem, close
- [ ] Production build served by container

## Database changes
- None expected.

## Testing criteria
E2E passes; backup restores successfully (tested once, documented); clean checkout deploys from README.
