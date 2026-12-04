# Release audit

**Artifact:** `Assignment2_StudentManagement_Complete.zip`  
**Package format:** one clean source ZIP with SHA-256 manifest.

## Included

- ASP.NET Core 10 Web API, Domain, Application and Infrastructure projects
- EF Core SQL Server Code First DbContext, initial migration, migration designer and model snapshot
- React SPA source, Axios client, role-aware Student/Teacher views and forms
- React production assets in API `wwwroot` for integrated hosting
- xUnit/Moq backend unit tests, EF model-persistence integration tests, Jest/RTL frontend tests, and Selenium C# xUnit E2E project with four workflow scenarios
- PowerShell setup, dev, build, test, migration, seed, reset, verify and packaging scripts
- Architecture, data model, API, security, test, traceability, assumptions, Assignment 1 reuse review, known-issues and runbook documentation
- GitHub Actions CI, Postman smoke collection, placeholder-only configuration, and SHA-256 manifest

## Excluded

No `.git`, `node_modules`, `bin`, `obj`, `.vs`, React `dist`, coverage/TestResults output, local database files, private key/certificate, real `.env`, stale audit snapshot, temporary migration backups, or nested ZIP is included. The frontend's committed `package-lock.json` is retained.

## Verification evidence

- Source project build completed on the user's Windows workstation; all seven .NET projects built.
- Backend tests: 13 unit tests and 2 integration tests passed.
- Frontend tests: 5 suites / 8 tests passed; Vite production build succeeded.
- `npm audit` reported 0 vulnerabilities.
- NuGet vulnerability audit reported no vulnerable packages across all seven solution projects.
- Initial EF migration was applied to `StudentManagement_Assignment2` LocalDB; model snapshot had no pending changes.
- Selenium E2E project compiled, but the four browser workflows were not executed.
- IIS Express launch and deep-link behavior were not executed/verified.
- This release ZIP is integrity-checked and clean-extracted by the packaging process.

## Release decision

The project source, tests, scripts, documentation and integrated frontend assets are packaged. Build, migration, backend/frontend test and dependency-audit evidence is recorded above. The release is **not represented as fully browser-verified**: IIS Express and Selenium E2E remain outstanding and are explicitly marked as not run.
