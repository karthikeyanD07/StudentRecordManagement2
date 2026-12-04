# Requirement traceability matrix

| ID | Source type | Requirement | Implementation | Verification | Status |
|---|---|---|---|---|---|
| SRC-ENV-01 | Original | Visual Studio Community | Solution and IIS Express profile | Windows launch verification | Blocked |
| SRC-ENV-02 | Original | ASP.NET Core Web API | backend/StudentManagement.Api | dotnet build; API smoke | Blocked |
| SRC-ENV-03 | Original | EF Core Code First + SQL Server | Infrastructure/AppDbContext + migration | dotnet ef database update on clean SQL Server | Blocked |
| SRC-ENV-04 | Original | React SPA | frontend/src | npm run build; Jest | Blocked |
| SRC-SCM-01 | Original | Git/GitHub | /.gitignore; .github/workflows/ci.yml | git status; CI | Source included |
| SRC-DATA-01 | Original | Models, relationships, constraints, seed | Domain; AppDbContext; migration; scripts/db-seed.ps1 | migration + seed twice | Blocked |
| SRC-DATA-02 | Original | Connection strings in appsettings; secrets external | appsettings.json; user-secrets docs | secret scan | Implemented |
| SRC-DATA-03 | Original | Migration commands | scripts/db-migrate.ps1; README | dotnet ef commands | Blocked |
| SRC-TEST-01 | Original | xUnit + Moq >=5 tests | tests/StudentManagement.UnitTests | scripts/test-backend.ps1 | Not run |
| SRC-TEST-02 | Original | Jest + RTL >=2 tests | frontend/src/**/*.test.jsx | scripts/test-frontend.ps1 | Not run |
| SRC-TEST-03 | Original | Selenium WebDriver C# xUnit project | tests/StudentManagement.E2ETests | scripts/test-e2e.ps1 | Not run |
| SRC-TEST-04 | Original | Four E2E workflow areas | WorkflowTests.cs E2E01-04 | scripts/test-e2e.ps1 | Not run |
| SRC-AUTH-01 | Original | JWT bearer token | AuthController; Program.cs | login + protected endpoints | Not run |
| SRC-AUTH-02 | Original | Hashed passwords | PasswordHasher<UserAccount> | registration/login tests | Not run |
| SRC-ROLE-01 | Original | Student own read-only; Teacher CRUD | StudentsController; ProtectedRoute | direct API role tests; E2E03 | Not run |
| SRC-REG-01 | Original | Name/DOB/Designation/Email/Password | Contracts.cs; Register.jsx; TeacherRegister.jsx | frontend + API validation tests | Not run |
| SRC-CRUD-01 | Original | Teacher full CRUD | StudentsController; Teacher.jsx | E2E02 | Not run |
| SRC-CRUD-02 | Original | Both roles read subject to ownership | StudentsController | E2E01/E2E03 | Not run |
| SRC-FE-01 | Original | Central Axios bearer header | frontend/src/services/api.js | api.test.js | Not run |
| DEC-01 | Confirmed | Student record linked to Student account | UserAccount/StudentRecord one-to-one | EF model metadata test | Not run |
| DEC-02 | Confirmed | Student sees own record only | StudentsController.Mine | E2E03 direct API attempt | Not run |
| DEC-03 | Confirmed | Teacher registration invitation-only | AuthController; InvitationsController; TeacherRegister.jsx | E2E02 | Not run |
| DEC-04 | Confirmed | React served by ASP.NET Core | build.ps1; wwwroot; SPA fallback | IIS Express deep-link test | Blocked |
| DEC-05 | Confirmed | Standard assignment scope only | README and API scope | scope review | Implemented |
| FR-AUTH-001 | Functional | Student registration + linked record | AuthController.RegisterStudent | E2E01 | Not run |
| FR-AUTH-002 | Functional | Invitation-only Teacher registration | AuthController.RegisterTeacher | E2E02 | Not run |
| FR-AUTH-003 | Functional | Login/JWT/generic failure | AuthController.Login | Login tests | Not run |
| FR-AUTH-004 | Functional | Logout invalidates session | AuthController.Logout; RevokedSessions | E2E04 old-token check | Not run |
| FR-AUTH-005 | Functional | Current user from validated claims + DB | AuthController.Me | API smoke | Not run |
| FR-STU-001 | Functional | Student own record | StudentsController.Mine | E2E01 | Not run |
| FR-STU-002 | Functional | Teacher bounded paginated list | StudentsController.List | API pagination test | Not run |
| FR-STU-003 | Functional | Teacher create/link record | StudentsController.Create + eligible accounts | E2E02 | Not run |
| FR-STU-004 | Functional | Teacher update allow-list | StudentsController.Update | E2E02 | Not run |
| FR-STU-005 | Functional | Teacher delete with lifecycle semantics | StudentsController.Delete | E2E02 | Not run |
| FR-UI-001 | Functional | Role-aware UI | ProtectedRoute; Student.jsx; Teacher.jsx | ProtectedRoute.test.jsx | Not run |
| FR-UI-002 | Functional | Validation/loading/success/error | React forms/pages | Jest/RTL | Not run |
| FR-UI-003 | Functional | Expired/revoked token handling | Axios interceptor; AuthContext | E2E04 | Not run |
| FR-UI-004 | Functional | Responsive/accessibility | labels, semantic controls, focus styles, CSS breakpoints | manual browser audit | Blocked |
| FR-INV-001 | Functional | Protected invitation issue | InvitationsController.Create | E2E02 | Not run |
| FR-INV-002 | Functional | Single-use, expiry, revoke, hash | TeacherInvitation; registration transaction | invitation security regression | Not run |
| FR-OPS-001 | Functional | Minimal health endpoint | Program.cs /health | HTTP smoke | Not run |
| FR-OPS-002 | Functional | ProblemDetails safe error contract | SafeExceptionMiddleware; ApiController validation | API error smoke | Not run |

## Security controls

| ID | Control | Implementation | Verification | Status |
|---|---|---|---|
| SEC-001 | Adaptive password hashing | ASP.NET Core PasswordHasher | Registration/login regression | Not run |
| SEC-002 | JWT issuer/audience/signature/lifetime | Program.cs token validation | JWT integration tests | Not run |
| SEC-003 | Stable subject and server-issued role | AuthController claims; DB role check | Role tampering regression | Not run |
| SEC-004 | Server-side role and ownership enforcement | StudentsController authorization + subject query | Direct API role tests | Not run |
| SEC-005 | Cross-student access denied | `/api/students/me` derives sub; other ID route Teacher-only | E2E03 | Not run |
| SEC-006 | Cryptographic one-time invitation | Random 256-bit token, SHA-256 hash, expiry, revocation, serializable consume | Invitation replay/expiry tests | Not run |
| SEC-007 | Login throttling | Per-IP fixed-window policies | HTTP rate-limit smoke | Not run |
| SEC-008 | CORS allow-list | No cross-origin API; Vite dev proxy and integrated same-origin hosting | Browser network test | Not run |
| SEC-009 | HTTPS | HTTPS redirection and IIS Express SSL profile | Windows launch | Blocked |
| SEC-010 | Secrets outside source | User-secrets/environment templates | Secret scan | Implemented |
| SEC-011 | Token storage decision | sessionStorage bearer token documented | Security review | Implemented |
| SEC-012 | Logout revocation | Persisted jti checked during JWT validation | E2E04 old-token check | Not run |
| SEC-013 | Data protection | Safe DTOs, sanitized errors, no sensitive request-body logging | Security regression | Not run |
| SEC-014 | Dependencies | Exact direct package versions; review on restore | npm/dotnet audit | Not run |

## Acceptance gates

| Gate | Required evidence | Status |
|---|---|---|
| GATE-01 | All mandatory requirements mapped above; target-environment evidence still required | Blocked |
| GATE-02 | Student/Teacher workflows end-to-end | Not run |
| GATE-03 | Hashing, JWT, roles, invitations and logout verified | Not run |
| GATE-04 | Clean SQL Server migration, constraints and seed idempotency | Blocked |
| GATE-05 | At least 5 backend xUnit/Moq tests executed | Not run |
| GATE-06 | At least 2 frontend RTL tests executed | Not run |
| GATE-07 | Four Selenium E2E areas executed against integrated app | Blocked |
| GATE-08 | React + API IIS Express integrated hosting and SPA deep links | Blocked |
| GATE-09 | PowerShell scripts and README commands run from arbitrary directory | Blocked |
| GATE-10 | ZIP inspected and clean-extracted; runtime setup/build/test path | Partial: archive clean-extraction only |