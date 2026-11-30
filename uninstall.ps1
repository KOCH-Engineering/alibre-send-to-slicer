# Removes the KOCH Send to Slicer add-on (KOCH Engineering).
# Your settings (%APPDATA%\KOCH Engineering\KochSendToSlicer) are kept.
$ErrorActionPreference = 'Stop'
$AddOnId    = '{CD41C50A-D5D1-4801-B9A1-785DEF849D54}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\KochSendToSlicer'

if (Get-Process -Name 'Alibre Design' -ErrorAction SilentlyContinue) { throw 'Close Alibre Design first.' }

$key = 'HKLM:\SOFTWARE\Alibre Design Add-Ons'
if (Get-ItemProperty -Path $key -Name $AddOnId -ErrorAction SilentlyContinue) {
    Remove-ItemProperty -Path $key -Name $AddOnId
    Write-Host "Unregistered $AddOnId"
}
foreach ($d in @($InstallDir, (Join-Path $env:ProgramData 'Alibre AddOns\KochPrusaSlicer'))) {   # also the name before 0.6
    if (Test-Path $d) { Remove-Item -Recurse -Force $d; Write-Host "Removed $d" }
}

Write-Host 'Done. Settings in %APPDATA%\KOCH Engineering\KochSendToSlicer were kept.'
