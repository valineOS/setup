param(
    [string]$Source = (Join-Path $PSScriptRoot '..\dist\valineOS.Setup.exe'),
    [string]$Target = 'C:\valineOS'
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path $Source)) { throw "Build first: dist\valineOS.Setup.exe not found" }
New-Item -ItemType Directory -Force -Path $Target | Out-Null
Copy-Item -LiteralPath $Source -Destination (Join-Path $Target 'valineOS.Setup.exe') -Force
$start = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs'
New-Item -ItemType Directory -Force -Path $start | Out-Null
$ws = New-Object -ComObject WScript.Shell
$lnk = $ws.CreateShortcut((Join-Path $start 'valineOS Setup.lnk'))
$lnk.TargetPath = Join-Path $Target 'valineOS.Setup.exe'
$lnk.WorkingDirectory = $Target
$lnk.Description = 'valineOS Setup'
$lnk.Save()
Write-Host "Installed to $Target"
