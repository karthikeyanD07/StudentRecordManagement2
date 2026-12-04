# Student Management System — Assignment 2

A Windows-first student management web application built to the Assignment 2 Master Requirements & Implementation Specification. The final integrated application is an ASP.NET Core Web API serving a React SPA, backed by EF Core Code First and SQL Server.

## Technology baseline

- .NET 10 / ASP.NET Core 10; EF Core 10 SQL Server provider
- React 18, Vite, React Router, Axios
- JWT bearer authentication, ASP.NET Core adaptive password hashing with a 12-128 character password policy requiring upper/lowercase, a digit and a symbol
- xUnit + Moq backend tests; Jest + React Testing Library frontend tests
- Selenium WebDriver + C# xUnit browser tests
- Visual Studio Community / IIS Express launch profile
- PowerShell 5.1+ scripts; GitHub Actions CI

## Prerequisites

Windows 10/11 x64; .NET 10 SDK; Visual Studio 2022 Community with ASP.NET and web development workload; SQL Server 2022 (Express/Developer) or LocalDB; Node.js 20+ and npm; Git; PowerShell 5.1+; Chrome or Edge for E2E.

Check versions:
```powershell
dotnet --info
node --version
npm --version
git --version
```

## Configure secrets (never commit these)

From repository root:
```powershell
dotnet user-secrets set "Jwt:SigningKey" "<at-least-32-random-UTF8-bytes>" --project backend/StudentManagement.Api
dotnet user-secrets set "Jwt:Issuer" "StudentManagement.Local" --project backend/StudentManagement.Api
dotnet user-secrets set "Jwt:Audience" "StudentManagement.React" --project backend/StudentManagement.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=StudentManagement_Assignment2;Trusted_Connection=True;TrustServerCertificate=True" --project backend/StudentManagement.Api
dotnet user-secrets set "Bootstrap:Key" "<one-time-random-bootstrap-secret>" --project backend/StudentManagement.Api
```
Use at least 32 random UTF-8 bytes for both signing and bootstrap keys, your actual SQL Server instance, and a different random key for each purpose. Do not paste secrets into source files or commit user-secrets.

## Setup, database, and first Teacher

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\scripts\setup.ps1
.\scripts\db-migrate.ps1
```

The first Teacher is provisioned through a one-time bootstrap endpoint because invitations must only be issued by an authenticated Teacher. Set a test-only password in the current PowerShell session, start the API, then call the endpoint with the bootstrap key stored in user-secrets:

```powershell
$env:BOOTSTRAP_TEACHER_PASSWORD = "<test-only-password>"
$body = @{
  name = "Demo Teacher"
  dateOfBirth = "1985-01-01"
  designation = "Teacher"
  email = "teacher@example.test"
  password = $env:BOOTSTRAP_TEACHER_PASSWORD
} | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "https://localhost:7243/api/bootstrap/first-teacher" -Headers @{"X-Bootstrap-Key"="<your-bootstrap-key>"} -ContentType "application/json" -Body $body
```
The endpoint is not usable unless `Bootstrap:Key` is configured. It returns 404 for a wrong key and permanently refuses once a Teacher exists. After the first Teacher is created, remove the bootstrap key:
```powershell
dotnet user-secrets remove "Bootstrap:Key" --project backend/StudentManagement.Api
```
The bootstrap endpoint is intended only for local initial provisioning. Keep the key private and never enable it in a publicly exposed environment.

Optional synthetic demo seed (API must already be running). Set `SEED_BOOTSTRAP_KEY` only if the first Teacher still needs provisioning; after the bootstrap key is removed, the script verifies the existing Teacher by login instead:
```powershell
$env:SEED_BOOTSTRAP_KEY = "<same-one-time-bootstrap-key>"
$env:SEED_TEACHER_PASSWORD = "<test-only-password>"
$env:SEED_STUDENT_PASSWORD = "<test-only-password>"
.\scripts\db-seed.ps1
```
The script creates fixed synthetic demo identities and safely skips duplicate accounts. The Teacher password must match the existing synthetic Teacher when bootstrap is disabled. Remove the bootstrap key after initial provisioning as shown above.

The first Teacher can issue invitations from the Teacher workspace. Invitation codes are shown once, stored only as SHA-256 hashes, expire after 48 hours, and can be used once. Teacher registration requires a valid invitation and is available at `/register/teacher`.

## Run

Development (API and React dev server):
```powershell
.\scripts\dev.ps1
```
API: `https://localhost:7243`; React: `http://localhost:5173`. Vite proxies `/api` and `/health` to the API.

Integrated production build (React assets copied to API `wwwroot`):
```powershell
.\scripts\build.ps1
dotnet run --project backend/StudentManagement.Api
```
For Visual Studio, open `StudentManagement.sln`, select the `IIS Express` profile for `StudentManagement.Api`, configure user-secrets, and run. Build React first with `.\scripts\build.ps1`. Confirm the HTTPS development certificate with `dotnet dev-certs https --trust`.

## Database / EF Core commands

```powershell
dotnet tool restore
dotnet ef migrations list --project backend/StudentManagement.Infrastructure --startup-project backend/StudentManagement.Api
dotnet ef migrations add <MigrationName> --project backend/StudentManagement.Infrastructure --startup-project backend/StudentManagement.Api
dotnet ef database update --project backend/StudentManagement.Infrastructure --startup-project backend/StudentManagement.Api
dotnet ef migrations remove --project backend/StudentManagement.Infrastructure --startup-project backend/StudentManagement.Api
```
The tracked initial migration is the schema source of truth. Do not use hand-maintained SQL scripts to evolve the schema. `db-reset.ps1` is destructive and requires an explicit development/test confirmation flag and a database-name guard.

## Tests and verification

```powershell
.\scripts\test-backend.ps1
.\scripts\test-frontend.ps1
$env:E2E_BASE_URL="https://localhost:7243"
$env:E2E_TEACHER_EMAIL="teacher@example.test"
$env:E2E_TEACHER_PASSWORD="<test-only-password>"
$env:E2E_NEW_TEACHER_PASSWORD="<test-only-password>"
$env:E2E_NEW_STUDENT_PASSWORD="<test-only-password>"
$env:E2E_STUDENT_EMAIL="student@example.test"
$env:E2E_STUDENT_PASSWORD="<test-only-password>"
.\scripts\test-e2e.ps1
.\scripts\test-all.ps1
.\scripts\verify.ps1
```
E2E tests require a running integrated app, Chrome, a provisioned Teacher and Student, and test credentials. Missing prerequisites are blockers, not passing tests. E2E tests create unique Student registrations; use a disposable test database.

## API summary

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register/student` | Anonymous |
| POST | `/api/auth/register/teacher` | Anonymous + valid invitation |
| POST | `/api/auth/login` | Anonymous |
| POST | `/api/auth/logout` | Authenticated |
| GET | `/api/auth/me` | Authenticated |
| POST | `/api/bootstrap/first-teacher` | One-time bootstrap key |
| GET | `/api/students/eligible-accounts` | Teacher |
| GET | `/api/students/me` | Student |
| GET | `/api/students?page=1&pageSize=20` | Teacher |
| GET | `/api/students/{id}` | Teacher |
| POST | `/api/students` | Teacher |
| PUT | `/api/students/{id}` | Teacher |
| DELETE | `/api/students/{id}` | Teacher |
| GET | `/api/teacher-invitations` | Teacher (issuer's invitations) |
| POST | `/api/teacher-invitations` | Teacher |
| DELETE | `/api/teacher-invitations/{id}` | Teacher |
| GET | `/health` | Public |

All protected API requests use `Authorization: Bearer <token>`. Student ownership is derived from the validated `sub` claim; client-supplied account IDs never grant access. Teacher listing is paginated and capped at 50 records per page.

## Security and lifecycle

- Passwords are hashed with ASP.NET Core `PasswordHasher<TUser>`; no plaintext password is persisted.
- JWTs validate issuer, audience, signature, expiry, and role. Access tokens expire after 20 minutes.
- Logout persists the token `jti` in `RevokedSessions`; the authentication event rejects revoked tokens.
- Teacher invitations use cryptographically random codes; only SHA-256 hashes are stored. Registration consumes invitations inside a serializable transaction.
- Roles are assigned server-side. Student endpoints query by the authenticated account ID; Teacher CRUD is protected at the API.
- The frontend stores bearer tokens in `sessionStorage` (not persistent localStorage). This is a documented trade-off to satisfy the assignment's Authorization-header requirement. Apply a strict CSP and avoid unsafe HTML injection.
- Login/register rate limits, safe ProblemDetails responses, HTTPS redirection, security headers, and unique database indexes are configured.
- Deleting a StudentRecord leaves the UserAccount active; the student can authenticate but receives 404 for `/api/students/me`. This preserves account history and avoids cascading identity deletion.

## Data assumptions

The source specification does not prescribe StudentRecord fields. This implementation uses StudentNumber, Department, Program, and YearOfStudy as explicit design assumptions. Student registration creates and links a minimal record (generated unique student number, `Undeclared` department/program, year 1); Teachers can update it. These defaults are design assumptions, not source-mandated academic values. No grades, attendance, fees, or course features are included.

## Troubleshooting

- SQL connection failure: verify the actual SQL Server instance and `ConnectionStrings:DefaultConnection`; ensure SQL Server is running and the database user can create/update the database.
- JWT startup error: set `Jwt:SigningKey` to at least 32 UTF-8 bytes through user-secrets/environment.
- HTTPS errors: run `dotnet dev-certs https --trust`.
- React 401: sign in again; 401 clears session state. 403 indicates an authenticated role lacks permission.
- npm lock mismatch: run `npm install` from `frontend`, review the lockfile change, then commit both manifest and lock.
- E2E driver failure: update Chrome and let Selenium Manager resolve a compatible driver; run with `E2E_HEADLESS=1` for headless execution.

## Assignment 1 reuse statement

The supplied Assignment 1 ZIP was inspected. It uses AngularJS, direct SQL repository code and a different application baseline. Its validation ideas, student-record concepts, security patterns, operational notes and synthetic test-data approach informed this design. Its AngularJS UI and SQL-only persistence were not reused because they conflict with Assignment 2's React and EF Core Code First requirements.

## Release status

This repository is source-complete as packaged, but this build environment did not provide .NET SDK, SQL Server, PowerShell, Visual Studio/IIS Express, or a ChromeDriver-compatible browser stack. Consequently no .NET compilation, EF migration application, SQL Server integration run, Windows PowerShell run, IIS Express run, or Selenium E2E pass is claimed here. Run the exact commands above on the target Windows machine and record the real results. Frontend dependency/build/test status is recorded separately in `docs/verification-status.md`.
