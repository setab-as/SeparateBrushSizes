# Copies the built mod into the game's Mods folder. Close the game first.
$ErrorActionPreference = 'Stop'
if (Get-Process -Name Cities -ErrorAction SilentlyContinue) {
    Write-Host 'Cities: Skylines is running. Save, quit the game, then run this again.' -ForegroundColor Yellow
    exit 1
}
$dll = Join-Path $PSScriptRoot 'bin\SeparateBrushSizes.dll'
if (-not (Test-Path $dll)) { Write-Host 'Run build.ps1 first.' -ForegroundColor Yellow; exit 1 }
$target = Join-Path $env:LOCALAPPDATA 'Colossal Order\Cities_Skylines\Addons\Mods\SeparateBrushSizes'
New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item $dll $target -Force
Write-Host "Installed to $target" -ForegroundColor Green
Write-Host 'Start the game and turn on "Separate Brush Sizes" in Content Manager > Mods.'
