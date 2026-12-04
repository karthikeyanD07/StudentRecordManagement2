# Test plan and execution status

## Backend unit tests
`tests/StudentManagement.UnitTests`: date-of-birth boundary, email normalization, year range boundaries, password length boundaries, and Moq clock isolation.

## Backend integration tests
`tests/StudentManagement.IntegrationTests`: EF Core persistence of one-to-one StudentRecord linkage and relational model metadata for unique indexes. This test project uses EF InMemory for isolated model behavior; it does not replace a full SQL Server relational integration suite.

## Frontend tests
`frontend/src/pages/Student.test.jsx`, `Login.test.jsx`, and `frontend/src/services/api.test.js`: record rendering, safe login error handling, and centralized client timeout.

## Selenium E2E
`tests/StudentManagement.E2ETests`: four scenario areas—student registration/login/own record, Teacher invitation/CRUD workspace, Student read-only view, and logout. Requires the integrated app, Chrome/Selenium Manager, and all seven dedicated environment variables documented in `scripts/test-e2e.ps1`. Missing prerequisites are not passed tests.

## Commands
```powershell
.\\scripts\\test-backend.ps1
.\\scripts\\test-frontend.ps1
.\\scripts\\test-e2e.ps1
```

No test result is represented as passed unless the command was executed. See `verification-status.md` for exact results and remaining checks.
