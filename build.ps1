# Compiles the mod against the game's own files.
param([string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\Cities_Skylines')
$ErrorActionPreference = 'Stop'
$managed = Join-Path $Game 'Cities_Data\Managed'
$out = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force $out | Out-Null
$refs = 'mscorlib','System','System.Core','System.Xml','UnityEngine','ICities','ColossalManaged','Assembly-CSharp' | ForEach-Object { "/reference:$managed\$_.dll" }
$src = Get-ChildItem "$PSScriptRoot\src" -Filter *.cs | ForEach-Object { $_.FullName }
& "$env:WINDIR\Microsoft.NET\Framework64\v3.5\csc.exe" /nologo /noconfig /nostdlib+ /target:library /optimize+ /warn:4 "/out:$out\SeparateBrushSizes.dll" $refs $src
if ($LASTEXITCODE -ne 0) { exit 1 }
"Built $out\SeparateBrushSizes.dll"
