[CmdletBinding()] param()
$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
  dotnet tool restore
  if($LASTEXITCODE -ne 0){throw 'dotnet tool restore failed'}
  dotnet ef database update --project "$root/backend/StudentManagement.Infrastructure" --startup-project "$root/backend/StudentManagement.Api"
  if($LASTEXITCODE -ne 0){throw 'Migration failed'}
} finally {Pop-Location}
