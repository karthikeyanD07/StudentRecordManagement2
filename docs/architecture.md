# Architecture

```mermaid
flowchart LR
 Browser[React SPA] -->|Axios + Bearer JWT| API[ASP.NET Core API]
 API --> App[Application contracts and rules]
 API --> Infra[EF Core Infrastructure]
 Infra --> SQL[(SQL Server)]
 API --> Static[React production assets]
```

The API is the trust boundary. React controls navigation and role-specific presentation but cannot authorize access. JWT validation verifies issuer, audience, signature, expiry, role and subject; a database lookup verifies account activity and persisted role, while a persisted `jti` revocation table enforces logout.

## Layers

- Domain: UserAccount, StudentRecord, TeacherInvitation, RevokedSession.
- Application: request/response contracts and deterministic, framework-independent validation rules.
- Infrastructure: EF Core SQL Server DbContext, constraints, indexes and migrations.
- API: controllers currently coordinate EF Core persistence and transaction boundaries directly, alongside JWT, authorization, rate limiting, ProblemDetails, health and static hosting. A separate repository/service layer was not added; this is a documented maintainability trade-off for the assignment scope.
- Frontend: React routes, single auth provider, centralized Axios bearer handling, role-specific views.

## Data lifecycle

Student registration creates an account with the server-assigned Student role and a one-to-one StudentRecord. The student number is generated and initial department/program values are `Undeclared`; teachers can edit. Teacher registration is only accepted with a valid invitation. Teacher invitations are random, hashed, expiring, single-use, revocable, and consumed in a serializable transaction. Record deletion does not cascade to the account; the account remains active but has no record.

## Hosting

Vite serves React in development and proxies `/api` and `/health` to the ASP.NET API. The release build copies Vite assets into API `wwwroot`; ASP.NET Core serves static files and the SPA fallback. An explicit `/api/{**path}` fallback returns 404 so unknown API routes cannot be swallowed by the SPA. IIS Express profile is included.


SPA routing is a final fallback for non-file, non-API paths only. Unknown `/api/*` requests return 404 rather than receiving the React `index.html`; this keeps API and client-side route handling separate. The API serves the built React assets from `wwwroot` in integrated mode.
