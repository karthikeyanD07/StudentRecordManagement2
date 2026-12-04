[CmdletBinding()] param()
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
  dotnet restore StudentManagement.sln
  if($LASTEXITCODE -ne 0){throw 'dotnet restore failed'}
  dotnet build StudentManagement.sln -c Release --no-restore
  if($LASTEXITCODE -ne 0){throw 'Backend build failed'}
  Push-Location (Join-Path $root 'frontend')
  try {
    npm install
    if($LASTEXITCODE -ne 0){throw 'npm install failed'}
    npm run build
    if($LASTEXITCODE -ne 0){throw 'Frontend build failed'}
    $wwwroot=Join-Path $root 'backend/StudentManagement.Api/wwwroot'
    if(Test-Path $wwwroot){Remove-Item $wwwroot -Recurse -Force}
    New-Item $wwwroot -ItemType Directory -Force|Out-Null
    Copy-Item (Join-Path (Get-Location) 'dist/*') $wwwroot -Recurse -Force
    if(-not(Test-Path (Join-Path $wwwroot 'index.html'))){throw 'React production entry point was not copied to API wwwroot.'}
  } finally {Pop-Location}
} finally {Pop-Location}
