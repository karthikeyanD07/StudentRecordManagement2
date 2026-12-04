[CmdletBinding()] param()
$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot
dotnet test "$root/tests/StudentManagement.UnitTests/StudentManagement.UnitTests.csproj" -c Release;if($LASTEXITCODE -ne 0){throw 'Unit tests failed'}
dotnet test "$root/tests/StudentManagement.IntegrationTests/StudentManagement.IntegrationTests.csproj" -c Release;if($LASTEXITCODE -ne 0){throw 'Integration tests failed'}
