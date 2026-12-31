# Compiles and runs the logic tests. Does not need the game.
$ErrorActionPreference = 'Stop'
$out = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force $out | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v3.5\csc.exe"
& $csc /nologo /target:exe "/out:$out\Tests.exe" "$PSScriptRoot\src\BrushMemory.cs" "$PSScriptRoot\src\BrushSwitcher.cs" "$PSScriptRoot\src\DitchFlag.cs" "$PSScriptRoot\tests\Tests.cs"
if ($LASTEXITCODE -ne 0) { exit 1 }
& "$out\Tests.exe"
exit $LASTEXITCODE
