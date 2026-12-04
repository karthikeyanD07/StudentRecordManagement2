[CmdletBinding()] param()
$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot
Push-Location "$root/frontend";try{npm install;if($LASTEXITCODE -ne 0){throw 'npm install failed'};npm test;if($LASTEXITCODE -ne 0){throw 'Frontend tests failed'}}finally{Pop-Location}
