[CmdletBinding()] param([string]$BaseUrl='https://localhost:7243')
$ErrorActionPreference='Stop'
$bootstrap=$env:SEED_BOOTSTRAP_KEY
$teacherPassword=$env:SEED_TEACHER_PASSWORD
$studentPassword=$env:SEED_STUDENT_PASSWORD
if(-not $teacherPassword -or -not $studentPassword){throw 'Set SEED_TEACHER_PASSWORD and SEED_STUDENT_PASSWORD. No default credentials are embedded.'}
$teacherEmail=if($env:SEED_TEACHER_EMAIL){$env:SEED_TEACHER_EMAIL}else{'teacher@example.test'}
$teacher=@{name='Synthetic Demo Teacher';dateOfBirth='1985-01-01';designation='Teacher';email=$teacherEmail;password=$teacherPassword}|ConvertTo-Json
$teacherReady=$false
if($bootstrap){
  try{Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/bootstrap/first-teacher" -Headers @{'X-Bootstrap-Key'=$bootstrap} -ContentType 'application/json' -Body $teacher|Out-Null;$teacherReady=$true;Write-Host 'Created synthetic Teacher account.'}
  catch{
    $status=0;if($_.Exception.Response){$status=[int]$_.Exception.Response.StatusCode}
    if($status -eq 409){$teacherReady=$true;Write-Host 'Teacher bootstrap already completed.'}
    elseif($status -eq 404){Write-Host 'Bootstrap endpoint is disabled; verifying the existing Teacher account by login.'}
    else{throw}
  }
}
if(-not $teacherReady){
  try{Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/auth/login" -ContentType 'application/json' -Body (@{email=$teacherEmail;password=$teacherPassword}|ConvertTo-Json)|Out-Null;$teacherReady=$true;Write-Host 'Existing synthetic Teacher account verified.'}
  catch{throw 'Could not verify the existing Teacher account. Provision the first Teacher with a valid bootstrap key or set matching test credentials.'}
}
$studentEmail=if($env:SEED_STUDENT_EMAIL){$env:SEED_STUDENT_EMAIL}else{'student@example.test'}
$student=@{name='Synthetic Demo Student';dateOfBirth='2003-01-01';designation='Student';email=$studentEmail;password=$studentPassword}|ConvertTo-Json
try{Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/auth/register/student" -ContentType 'application/json' -Body $student|Out-Null;Write-Host 'Created synthetic Student account and linked record.'}
catch{$status=0;if($_.Exception.Response){$status=[int]$_.Exception.Response.StatusCode};if($status -eq 409){Write-Host 'Synthetic Student already exists; skipped.'}else{throw}}
