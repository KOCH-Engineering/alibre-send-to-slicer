# Builds and installs the "KOCH Send to Slicer" add-on for Alibre Design (KOCH Engineering).
# Easiest: double-click install.cmd. Requires the .NET SDK.
#
# If Alibre Design is running, only the core is updated (no restart needed):
# then click Add-on > Slicer > Reload add-on in Alibre.

$ErrorActionPreference = 'Stop'

$AddOnId    = '{CD41C50A-D5D1-4801-B9A1-785DEF849D54}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\KochSendToSlicer'
$OldDir     = Join-Path $env:ProgramData 'Alibre AddOns\KochPrusaSlicer'   # before 0.6
$Source     = Join-Path $PSScriptRoot 'Source'
$LoaderOut  = Join-Path $Source 'Loader\bin\Release\net48'
$CoreOut    = Join-Path $Source 'Core\bin\Release\net48'

$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) { throw 'Run as administrator (the add-on is installed under ProgramData and registered under HKLM).' }

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK is missing. Install it from https://dotnet.microsoft.com/download and run this again.'
}

$alibreRunning = [bool](Get-Process -Name 'Alibre Design' -ErrorAction SilentlyContinue)
$loaderInstalled = Test-Path (Join-Path $InstallDir 'KochSendToSlicer.dll')
$quick = $alibreRunning -and $loaderInstalled

# --- core (never locked by Alibre) ---
Write-Host 'Building core...' -ForegroundColor Cyan
dotnet build (Join-Path $Source 'Core\KochSendToSlicer.Core.vbproj') -c Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed - see the output above.' }

if (-not $quick) {
    if ($alibreRunning) { throw 'First install: close Alibre Design and run this again.' }

    # Find the newest Alibre installation
    $alibre = Get-ChildItem (Join-Path $env:ProgramFiles 'Alibre Design*') -Directory |
        Where-Object { Test-Path (Join-Path $_.FullName 'Program\AlibreAddOn.dll') } |
        Sort-Object { [version](($_.Name -replace '^Alibre Design\s*','') -replace '[^0-9.]','') } -ErrorAction SilentlyContinue |
        Select-Object -Last 1
    if (-not $alibre) { throw 'No Alibre Design installation was found under Program Files.' }
    $progPath = (Join-Path $alibre.FullName 'Program') + '\'
    Write-Host "Building loader against $progPath" -ForegroundColor Cyan
    dotnet build (Join-Path $Source 'Loader\KochSendToSlicer.vbproj') -c Release ("-p:AlibreProgramPath=" + $progPath + '\')   # extra \ so the trailing \ does not escape the quote
    if ($LASTEXITCODE -ne 0) { throw 'Build failed - see the output above.' }
}

Write-Host "Copying to $InstallDir" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
Copy-Item (Join-Path $CoreOut 'KochSendToSlicer.Core.dll') $InstallDir -Force
Copy-Item (Join-Path $CoreOut 'linkedin.png') $InstallDir -Force

if ($quick) {
    Write-Host ''
    Write-Host 'Alibre Design is running: the core was updated.' -ForegroundColor Green
    Write-Host 'In Alibre click  Add-on > Slicer > Reload add-on  to use it.' -ForegroundColor Green
    exit 0
}

Copy-Item (Join-Path $LoaderOut 'KochSendToSlicer.dll') $InstallDir -Force
Copy-Item (Join-Path $LoaderOut 'KochSendToSlicer.adc') $InstallDir -Force
Copy-Item (Join-Path $LoaderOut 'KochSendToSlicer.ico') $InstallDir -Force
Copy-Item (Join-Path $LoaderOut 'KochSendToSlicer.ico') (Join-Path $InstallDir 'KochSendToSlicer-default.ico') -Force
# Ribbon icon: the chosen slicer's icon + the KOCH arrow (our own icon if no slicer is found).
# Users may rewrite this one file, so the add-on can follow a new choice in Settings.
try {
    Add-Type -Path (Join-Path $InstallDir 'KochSendToSlicer.Core.dll')
    $iconErr = [KochSendToSlicer.IconMaker]::Build((Join-Path $InstallDir 'KochSendToSlicer.ico'), '')
    if ($iconErr) { Write-Host "Using the add-on's own icon ($iconErr)" } else { Write-Host 'Icon made from your slicer' }
} catch { Write-Host "Using the add-on's own icon ($($_.Exception.Message))" }
& icacls (Join-Path $InstallDir 'KochSendToSlicer.ico') /grant '*S-1-5-32-545:M' | Out-Null

# The add-on before 0.6 lived in ...\Alibre AddOns\KochPrusaSlicer: remove it and its uninstall entry
# (Alibre finds the new one through the same add-on ID; the add-on moves your settings itself)
if (Test-Path $OldDir) { Remove-Item $OldDir -Recurse -Force; Write-Host "Removed $OldDir" }
Remove-Item 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\KochPrusaSlicer' -Recurse -Force -ErrorAction SilentlyContinue

Write-Host 'Registering the add-on with Alibre...' -ForegroundColor Cyan
$key = 'HKLM:\SOFTWARE\Alibre Design Add-Ons'
if (-not (Test-Path $key)) { New-Item -Path $key -Force | Out-Null }
New-ItemProperty -Path $key -Name $AddOnId -Value $InstallDir -PropertyType String -Force | Out-Null

Write-Host ''
Write-Host 'Done. Start Alibre Design and click  Add-on > Slicer > Send to slicer' -ForegroundColor Green
