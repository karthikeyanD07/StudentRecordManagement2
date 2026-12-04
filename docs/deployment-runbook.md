# Local Windows deployment runbook

1. Install .NET 10 SDK, Visual Studio Community web workload, SQL Server/LocalDB, Node 20+, npm, Git, PowerShell, Chrome.
2. Extract the ZIP to a writable path. Open PowerShell in any directory and invoke scripts by full path or change to repository root.
3. Configure API user-secrets using README commands. Create/verify the SQL Server instance and trust the HTTPS dev certificate.
4. Run `scripts/setup.ps1`, then `scripts/db-migrate.ps1`.
5. Start the API and create the first Teacher with the one-time bootstrap endpoint. Remove the bootstrap key after successful creation.
6. Sign in as Teacher, issue an invitation, and register additional Teachers at `/register/teacher`.
7. Register Student accounts at `/register`; registration creates a linked record automatically.
8. Run `scripts/build.ps1`; the React production bundle is copied to API `wwwroot`.
9. Open `StudentManagement.sln` in Visual Studio Community and launch the IIS Express profile. Verify login, Teacher/Student routes, API calls, deep-link refresh, and logout.
10. Run backend/frontend suites. Provision dedicated test accounts and run Selenium E2E against the integrated IIS Express URL.
11. Run `scripts/verify.ps1`, inspect `verification-summary.json`, scan for secrets, then run `scripts/package.ps1` if producing a subsequent release.

Do not run the destructive database reset script outside a disposable local/dev/test database.
