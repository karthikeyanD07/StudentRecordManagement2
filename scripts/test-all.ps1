[CmdletBinding()] param()
$ErrorActionPreference='Stop';& "$PSScriptRoot/test-backend.ps1";& "$PSScriptRoot/test-frontend.ps1";if($env:E2E_BASE_URL){& "$PSScriptRoot/test-e2e.ps1"}else{Write-Warning 'E2E NOT RUN: set E2E_BASE_URL and test account variables.'}
