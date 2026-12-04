[CmdletBinding()] param([string]$OutputPath=(Join-Path (Split-Path -Parent $PSScriptRoot) 'Assignment2_StudentManagement_Complete.zip'))
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=Split-Path -Parent $PSScriptRoot
$include=@('backend','frontend','tests','scripts','docs','.github','.config','postman','StudentManagement.sln','README.md','.gitignore','.env.example')
$excludeDirs=@('node_modules','bin','obj','.vs','.git','dist','coverage','TestResults')
$stage=Join-Path $env:TEMP ('Assignment2Package_'+[guid]::NewGuid().ToString('N'))
$verify=Join-Path $env:TEMP ('Assignment2Extract_'+[guid]::NewGuid().ToString('N'))
New-Item $stage -ItemType Directory|Out-Null
try{
 foreach($entry in $include){
  $source=Join-Path $root $entry
  if(-not(Test-Path -LiteralPath $source)){throw "Required package entry missing: $entry"}
  if((Get-Item -LiteralPath $source).PSIsContainer){
   Get-ChildItem -LiteralPath $source -File -Recurse -Force|Where-Object{
    $relative=$_.FullName.Substring($root.Length).TrimStart('\','/')
    $segments=$relative -split '[\\/]'
    ($segments|Where-Object{$_ -in $excludeDirs}).Count -eq 0 -and
    $_.Name -ne '.env' -and -not ($_.Name -like '.env.*' -and $_.Name -ne '.env.example') -and
    $_.Extension -notin @('.user','.suo','.log','.trx','.pfx','.p12','.key','.pem','.mdf','.ldf') -and $_.Name -notlike '*.backup' -and $_.Name -notlike '*.bak' -and $_.Name -notlike '*.diagnostic-backup' -and $_.Name -notlike '*.identity-fix-backup'
   }|ForEach-Object{
    $relative=$_.FullName.Substring($root.Length).TrimStart('\','/')
    $destination=Join-Path $stage $relative
    New-Item (Split-Path -Parent $destination) -ItemType Directory -Force|Out-Null
    Copy-Item -LiteralPath $_.FullName -Destination $destination -Force
   }
  }else{Copy-Item -LiteralPath $source -Destination (Join-Path $stage $entry) -Force}
 }
 $unsafe=Get-ChildItem $stage -File -Recurse|Where-Object{$_.Name -match '^\.env$|\.pfx$|\.p12$|\.key$|\.pem$' -or $_.FullName -match '[\\/](node_modules|bin|obj|\.vs|\.git|dist|coverage|TestResults)[\\/]'}
 if($unsafe){throw "Unsafe files found in package stage: $($unsafe.FullName -join ', ')"}
 $secretPatterns=@('-----BEGIN (RSA |EC |OPENSSH )?PRIVATE KEY-----','(?i)(api[_-]?key|client[_-]?secret)\s*[:=]\s*["''][A-Za-z0-9_\-]{24,}["'']','(?i)password\s*[:=]\s*(["''])(?!<)([^\s"'']{12,})\1')
 foreach($file in Get-ChildItem $stage -File -Recurse){$content=Get-Content -LiteralPath $file.FullName -Raw;if($content -and ($secretPatterns|Where-Object{$content -match $_})){throw "Potential embedded secret detected in $($file.FullName). Review and remove it before packaging."}}
 $outputParent=Split-Path -Parent $OutputPath
 if($outputParent -and -not(Test-Path $outputParent)){New-Item $outputParent -ItemType Directory -Force|Out-Null}
 $manifest=Get-ChildItem $stage -File -Recurse|Sort-Object FullName|ForEach-Object{ $relative=$_.FullName.Substring($stage.Length).TrimStart('\','/'); "$((Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant())  $relative" }
 $manifest|Set-Content (Join-Path $stage 'MANIFEST.sha256') -Encoding utf8
 if(Test-Path $OutputPath){Remove-Item $OutputPath -Force}
 [IO.Compression.ZipFile]::CreateFromDirectory($stage,$OutputPath,[IO.Compression.CompressionLevel]::Optimal,$false)
 Expand-Archive -LiteralPath $OutputPath -DestinationPath $verify -Force
 foreach($required in @('README.md','StudentManagement.sln','backend/StudentManagement.Api/StudentManagement.Api.csproj','frontend/package.json','tests/StudentManagement.E2ETests/StudentManagement.E2ETests.csproj','scripts/verify.ps1','MANIFEST.sha256')){
  if(-not(Test-Path (Join-Path $verify $required))){throw "Clean extraction is missing required entry: $required"}
 }
 $z=[IO.Compression.ZipFile]::OpenRead($OutputPath)
 try{$names=$z.Entries.FullName;if($names -match '(^|/)(node_modules|bin|obj|\.vs|\.git|dist|coverage|TestResults)/'){throw 'Archive contains generated/cache directories'};Write-Host "Package verified: $($z.Entries.Count) entries; $OutputPath"}finally{$z.Dispose()}
}finally{Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue;Remove-Item $verify -Recurse -Force -ErrorAction SilentlyContinue}
