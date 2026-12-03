# Module 01: Auth and Users (M1)

**Status:** Completed | **Depends on:** Module 00 | **Tracker:** [TASK.md](../TASK.md)

## Objective
A secure shell with roles: sign in, manage users, enforce global roles.

## Requirements
- ASP.NET Core Identity + JWT (default decision). Global roles Admin/Member/Viewer. Users are deactivated, never deleted.
- First admin seeded from configuration/user-secrets, never hard-coded.
- Deactivated users cannot log in. Secrets never in repo.

## Backend tasks
- [x] `User` (Identity), `GlobalRole`, `IsActive` (Domain/Infrastructure)
- [x] Admin seeding from config
- [x] `POST /auth/login`, `POST /auth/refresh`, `GET /auth/me`
- [x] JWT bearer setup; policies per role
- [x] `GET/POST/PATCH /users` (admin only, paginated); deactivation

## Frontend tasks
- [x] Login page, auth service (signals), token storage, auth interceptor, error interceptor (401 handling), route guards
- [x] Admin users page: list, create, change role, deactivate

## Database changes
- Identity tables; `User.GlobalRole` (string), `IsActive`; unique email index; migration.

## Testing criteria
Login success/failure, inactive user rejected, policy enforcement per role (API integration), guard behavior (frontend). Exit: admin signs in, creates a user, user is limited by role.
