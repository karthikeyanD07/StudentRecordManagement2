[CmdletBinding()] param()
$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot
$api=$null;$web=$null
try{
  $api=Start-Process dotnet -ArgumentList 'run --project backend/StudentManagement.Api' -WorkingDirectory $root -PassThru
  Start-Sleep -Seconds 2
  $web=Start-Process npm -ArgumentList 'run dev' -WorkingDirectory (Join-Path $root 'frontend') -PassThru
  Write-Host "API PID $($api.Id); React PID $($web.Id). API https://localhost:7243; React http://localhost:5173"
  Write-Host 'Press Ctrl+C to stop both child processes.'
  while(-not $api.HasExited -and -not $web.HasExited){Start-Sleep -Seconds 1;$api.Refresh();$web.Refresh()}
  if($api.HasExited -and $api.ExitCode -ne 0){throw "API exited with code $($api.ExitCode)."}
  if($web.HasExited -and $web.ExitCode -ne 0){throw "React dev server exited with code $($web.ExitCode)."}
}finally{
  foreach($p in @($web,$api)){if($null -ne $p){$p.Refresh();if(-not $p.HasExited){Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue}}}
}
