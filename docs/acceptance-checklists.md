# Six completion checklists

The following is a delivery checklist, not a claim that blocked verification has passed.

## A. Functional acceptance
- [x] Student registration endpoint and React form implemented.
- [x] Teacher invitation-based registration endpoint and React form implemented.
- [x] Login/logout endpoints; persisted token revocation implemented.
- [x] Student own linked-record endpoint and role-limited view implemented.
- [x] Teacher list/read/create/update/delete endpoints and workspace implemented.
- [x] Student CRUD denied by API role policy; student UI omits CRUD.
- [x] Loading, empty, error, and validation states implemented.
- [ ] Run all workflows on Windows/SQL Server and record evidence.

## B. Repository and ZIP construction
- [x] Backend/frontend/test projects, solution and migration included.
- [x] Scripts, README, architecture, API, security, test and traceability docs included.
- [x] Placeholder-only config; no committed credentials or real PII.
- [ ] Build output and npm lockfile generated on target environment.
- [x] ZIP entries inspected; clean extraction checked.
- [x] Exactly one final ZIP produced.

## C. Devil's advocate
- [x] Server assigns Student/Teacher role; request role is not trusted.
- [x] Student own-record query derives account ID from subject claim.
- [x] Teacher-only CRUD routes are protected server-side.
- [x] Invitation hashes, expiry, single-use consume, and issuer-only revoke implemented.
- [x] Immutable identity fields are not accepted in update DTO.
- [x] Delete leaves account intact; one-to-one link can be recreated by Teacher.
- [ ] Execute role escalation, IDOR, invitation replay, duplicate race and logout regression tests.
- [ ] Execute clean migration, seed twice, IIS Express fallback and reset guard checks.

## D. Developer experience
- [x] Setup, dev, build, backend/frontend/E2E/all test, DB, verify and package scripts included.
- [x] Scripts use repository-relative paths and fail-fast checks.
- [ ] Execute scripts in Windows PowerShell 5.1+ from arbitrary working directories.
- [ ] Confirm README commands after clean extraction.

## E. Testability and observability
- [x] Backend unit and integration projects included.
- [x] Frontend Jest/RTL tests included.
- [x] Selenium xUnit project includes four workflow scenarios and screenshot capture.
- [x] Safe exception middleware and health endpoint included.
- [ ] Run tests; report actual pass/fail/skip counts and inspect screenshots.

## F. Prompting and change control
- [x] Requirements and assumptions separated in traceability and assumptions register.
- [x] Assignment 1 reuse decisions documented.
- [x] Environment blockers disclosed.
- [ ] Re-run target environment verification before declaring release complete.
