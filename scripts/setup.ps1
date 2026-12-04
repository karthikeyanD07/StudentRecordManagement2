[CmdletBinding()] param()
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
function Require($name){if(-not(Get-Command $name -ErrorAction SilentlyContinue)){throw "Missing prerequisite: $name. Install it and reopen PowerShell."}}
Require dotnet;Require node;Require npm
$dotnet=dotnet --version;$node=node --version;$npm=npm --version
Write-Host ".NET $dotnet | Node $node | npm $npm"
if([version]$node.TrimStart('v') -lt [version]'20.0'){throw 'Node.js 20 or newer is required.'}
Push-Location $root
try {
  dotnet restore StudentManagement.sln
  if($LASTEXITCODE -ne 0){throw 'dotnet restore failed.'}
  dotnet tool restore
  if($LASTEXITCODE -ne 0){throw 'dotnet tool restore failed.'}
  Push-Location (Join-Path $root 'frontend')
  try {npm install;if($LASTEXITCODE -ne 0){throw 'npm install failed.'}}
  finally {Pop-Location}
} finally {Pop-Location}
Write-Host 'Dependencies restored. Configure user-secrets before running the API.'
