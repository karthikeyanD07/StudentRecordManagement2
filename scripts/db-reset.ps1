[CmdletBinding(SupportsShouldProcess=$true)] param([switch]$ConfirmDevelopmentDatabase)
$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot;if(-not $ConfirmDevelopmentDatabase){throw 'Pass -ConfirmDevelopmentDatabase to continue.'}
$cs=$env:ConnectionStrings__DefaultConnection;if(-not $cs){throw 'Set ConnectionStrings__DefaultConnection.'}
if($cs -notmatch 'Database=([^;]+)'){throw 'Cannot identify database name; reset refused.'}
$name=$Matches[1];if($name -notmatch '(?i)(dev|test|local)'){throw "Refusing to reset database '$name'; name must contain dev, test, or local."}
if($PSCmdlet.ShouldProcess($name,'Drop and recreate database')){Push-Location $root;try{dotnet ef database drop --force --project "$PSScriptRoot/../backend/StudentManagement.Infrastructure" --startup-project "$PSScriptRoot/../backend/StudentManagement.Api";if($LASTEXITCODE -ne 0){throw 'Database drop failed'};& "$PSScriptRoot/db-migrate.ps1"}finally{Pop-Location}}
