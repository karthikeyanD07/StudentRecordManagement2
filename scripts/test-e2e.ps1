[CmdletBinding()] param()
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$required=@('E2E_BASE_URL','E2E_TEACHER_EMAIL','E2E_TEACHER_PASSWORD','E2E_NEW_TEACHER_PASSWORD','E2E_STUDENT_EMAIL','E2E_STUDENT_PASSWORD','E2E_NEW_STUDENT_PASSWORD')
$missing=@($required|Where-Object{[string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($_))})
if($missing.Count -gt 0){throw "Set the dedicated test environment variables before running Selenium: $($missing -join ', '). Do not use production accounts."}
dotnet test "$root/tests/StudentManagement.E2ETests/StudentManagement.E2ETests.csproj" -c Release
if($LASTEXITCODE -ne 0){throw 'E2E tests failed'}
