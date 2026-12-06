using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace ValineOS.Setup.Services
{
    public static class WingetService
    {
        private const string BootstrapScript = @"
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$release = Invoke-RestMethod -Uri 'https://api.github.com/repos/microsoft/winget-cli/releases/latest' -Headers @{ 'User-Agent' = 'valineOS-setup' }
$assets = $release.assets
$tmp = Join-Path $env:TEMP ('valineos-winget-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force -Path $tmp | Out-Null
function Get-Asset([string]$pattern) {
    $asset = $assets | Where-Object { $_.name -match $pattern } | Select-Object -First 1
    if (-not $asset) { throw ('WinGet asset not found: ' + $pattern) }
    $path = Join-Path $tmp $asset.name
    Write-Host ('Downloading ' + $asset.name)
    Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $path -UseBasicParsing
    return $path
}
try {
    $vc = Get-Asset 'VCLibs.*x64.*\.appx$'
    $xaml = Get-Asset 'UI\.Xaml.*x64.*\.appx$'
    $bundle = Get-Asset 'DesktopAppInstaller.*\.msixbundle$'
    Write-Host 'Installing VCLibs...'
    Add-AppxPackage -Path $vc -ForceUpdateFromAnyVersion
    Write-Host 'Installing UI.Xaml...'
    Add-AppxPackage -Path $xaml -ForceUpdateFromAnyVersion
    Write-Host 'Installing WinGet...'
    Add-AppxPackage -Path $bundle -ForceUpdateFromAnyVersion
    Write-Host 'WinGet installed.'
}
finally {
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
}
";

        public static string Ensure(Action<string> log)
        {
            string existing = SystemProbe.FindWinget();
            if (!string.IsNullOrEmpty(existing)) return existing;

            string script = Path.Combine(Path.GetTempPath(), "valineos-winget-" + Guid.NewGuid().ToString("N") + ".ps1");
            try
            {
                if (log != null) log("WinGet not found. Downloading the official App Installer...");
                File.WriteAllText(script, BootstrapScript, new UTF8Encoding(false));
                using (Process p = Cmd.Start("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\"", log, log))
                {
                    p.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                if (log != null) log("WinGet bootstrap failed: " + ex.Message);
            }
            finally
            {
                try { if (File.Exists(script)) File.Delete(script); } catch { }
            }

            return SystemProbe.FindWinget();
        }

        public static int Install(string winget, AppItem app, Action<string> log, Action<Process> onStarted)
        {
            string verb = "install";
            CommandResult list = Cmd.Run(winget, "list --id \"" + app.Id + "\" --exact --accept-source-agreements", 60000);
            if (list.Ok && list.Output.IndexOf(app.Id, StringComparison.OrdinalIgnoreCase) >= 0) verb = "upgrade";
            string args = verb + " --id \"" + app.Id + "\" --exact --silent --source winget " +
                          "--accept-package-agreements --accept-source-agreements";
            if (log != null) log("winget " + args);
            try
            {
                using (Process p = Cmd.Start(winget, args, log, log))
                {
                    if (onStarted != null) onStarted(p);
                    p.WaitForExit();
                    return p.ExitCode;
                }
            }
            catch (Exception ex)
            {
                if (log != null) log("WinGet failed: " + ex.Message);
                return -1;
            }
        }
    }
}
