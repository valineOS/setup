param([switch]$Run, [switch]$Dev)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$dist = Join-Path $root 'dist'
$exe = Join-Path $dist 'valineOS.Setup.exe'

if (-not (Test-Path $csc)) { throw "csc.exe not found: $csc" }
New-Item -ItemType Directory -Force -Path $dist | Out-Null

$sources = Get-ChildItem (Join-Path $root 'src') -Recurse -Filter '*.cs' |
    Sort-Object FullName | ForEach-Object { $_.FullName }

$refs = @(
    'System.dll'
    'System.Core.dll'
    'System.Drawing.dll'
    'System.Windows.Forms.dll'
    'System.Web.Extensions.dll'
    'Microsoft.CSharp.dll'
    'System.Management.dll'
    'System.Xml.dll'
    'System.Runtime.Serialization.dll'
) | ForEach-Object { Join-Path $fw $_ }

$args = @(
    '/nologo'
    '/target:winexe'
    '/platform:anycpu'
    '/optimize+'
    '/codepage:65001'
    '/win32icon:' + (Join-Path $root 'assets\app.ico')
    '/win32manifest:' + (Join-Path $root ($(if ($Dev) { 'app.dev.manifest' } else { 'app.manifest' })))
    '/out:' + $exe
    '/resource:' + (Join-Path $root 'assets\icon.png') + ',valineOS.icon'
    '/resource:' + (Join-Path $root 'assets\logo_dark.png') + ',valineOS.logo_dark'
    '/resource:' + (Join-Path $root 'assets\logo_white.png') + ',valineOS.logo_white'
    '/resource:' + (Join-Path $root 'assets\valineOSBanner.png') + ',valineOS.banner'
    '/resource:' + (Join-Path $root 'assets\app.ico') + ',valineOS.app.ico'
) + ($refs | ForEach-Object { '/reference:' + $_ }) + $sources

& $csc $args
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }
Write-Host "Built: $exe"
if ($Run) { Start-Process -FilePath $exe -ArgumentList '--dev' }
