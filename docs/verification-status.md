# Verification Status and Environment Audit

**Audit date:** 2026-12-04  
**Target environment:** User's Windows 10 Pro workstation (results below were reported and verified during the project workflow).

## Environment observed

| Tool / service | Observed result |
|---|---|
| OS | Windows 10 Pro x64 |
| .NET SDK | 10.0.404 |
| ASP.NET Core runtime | 10.0.15 |
| Node.js / npm | v24.19.0 / 11.17.0 |
| Git | 2.56.0.windows.4 |
| SQL Server LocalDB | `MSSQLLocalDB`, version 15.0.4382.1 |
| Database | `StudentManagement_Assignment2` created and migrated |

## Verification results

| Check | Result | Evidence |
|---|---|---|
| Setup / dependency restore | Passed | `scripts/setup.ps1` completed; .NET restore and npm install succeeded |
| EF Core model/migration consistency | Passed | `dotnet ef migrations has-pending-model-changes` reported no model changes |
| SQL Server LocalDB migration | Passed | `202612040001_InitialCreate` applied; migration history and application tables verified |
| Backend build | Passed | `scripts/build.ps1` completed; all seven .NET projects built |
| Backend unit tests | Passed | 13 passed, 0 failed |
| Backend integration tests | Passed | 2 passed, 0 failed |
| Frontend production build | Passed | Vite transformed 107 modules; production assets copied into API `wwwroot` |
| Frontend tests | Passed | 5 suites passed; 8 tests passed |
| Frontend dependency audit | Passed | `npm audit`: 0 vulnerabilities |
| NuGet vulnerability audit | Passed | All seven solution projects reported no vulnerable packages, including transitive dependencies |
| ZIP integrity / clean extraction | To be confirmed for this release artifact | See release audit |
| IIS Express launch and browser deep-link check | Not run | Requires Visual Studio / IIS Express on Windows |
| Selenium E2E workflows | Not run | E2E project compiled, but four browser scenarios were not executed |

## Important interpretation

The build, migration, unit/integration tests, frontend build/tests, and dependency audits above were completed on the target Windows workstation during the workflow. The Selenium project compiled, but its four E2E scenarios were **not executed**. IIS Express-specific hosting and browser deep-link behavior were also **not verified**. Do not treat those remaining checks as passed.

The package is a reproducible source-and-assets delivery. A recipient should configure local secrets, run migrations against their own development database, and execute the IIS Express/Selenium checks in their environment.
