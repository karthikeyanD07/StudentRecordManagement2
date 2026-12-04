[CmdletBinding()] param()
$ErrorActionPreference='Continue';$root=Split-Path -Parent $PSScriptRoot
$results=New-Object System.Collections.Generic.List[object]
function Run($name,[scriptblock]$action){
 try{& $action;$results.Add(@{check=$name;status='PASS'})}
 catch{$results.Add(@{check=$name;status='FAIL';detail=$_.Exception.Message});Write-Warning "$name failed: $($_.Exception.Message)"}
}
Run 'Toolchain' {foreach($x in 'dotnet','node','npm','git'){if(-not(Get-Command $x -ErrorAction SilentlyContinue)){throw "Missing $x"}}}
Run 'Backend and frontend build' {& "$root/scripts/build.ps1"}
Run 'Backend unit and integration tests' {& "$root/scripts/test-backend.ps1"}
Run 'Frontend tests' {& "$root/scripts/test-frontend.ps1"}
$e2eRequired=@('E2E_BASE_URL','E2E_TEACHER_EMAIL','E2E_TEACHER_PASSWORD','E2E_NEW_TEACHER_PASSWORD','E2E_STUDENT_EMAIL','E2E_STUDENT_PASSWORD','E2E_NEW_STUDENT_PASSWORD')
$e2eMissing=@($e2eRequired|Where-Object{[string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($_))})
if($e2eMissing.Count -eq 0){Run 'Selenium E2E' {& "$root/scripts/test-e2e.ps1"}}else{$results.Add(@{check='Selenium E2E';status='SKIPPED';detail="Missing dedicated test variables: $($e2eMissing -join ', ')"})}
$report=@{generatedAtUtc=[DateTime]::UtcNow.ToString('o');results=@($results.ToArray())}
$report|ConvertTo-Json -Depth 5|Set-Content "$root/verification-summary.json"
$report.results|Format-Table -AutoSize
if(@($report.results|Where-Object{$_.status -eq 'FAIL'}).Count -gt 0){exit 1}
