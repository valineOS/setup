using System;
using System.Diagnostics;
using Microsoft.Win32;

namespace ValineOS.Setup.Services
{
    public static class ShellRestore
    {
        public static void Restore()
        {
            try
            {
                string shell = SystemProbe.RegString(RegistryHive.LocalMachine,
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", "Shell");
                if (shell.IndexOf("valineOS.Setup.exe", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Cmd.Run("reg.exe", "add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" /v Shell /t REG_SZ /d explorer.exe /f", 15000);
                }
                Cmd.Run("reg.exe", "delete \"HKCU\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" /v Shell /f", 15000);
                Process.Start("explorer.exe");
            }
            catch { }
        }
    }
}
