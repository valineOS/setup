using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using ValineOS.Setup.Services;

namespace ValineOS.Setup
{
    internal static partial class Program
    {
        private static void PrepareSelf()
        {
            try
            {
                string src = Application.ExecutablePath;
                string dstDir = @"C:\valineOS";
                string dst = Path.Combine(dstDir, "valineOS.Setup.exe");
                Directory.CreateDirectory(dstDir);
                if (!string.Equals(Path.GetFullPath(src), Path.GetFullPath(dst), StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(src, dst, true);
                }

                try
                {
                    string regPath = Path.Combine(dstDir, "winlogon-backup.reg");
                    Cmd.Run("reg.exe", "export \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" \"" + regPath + "\" /y", 30000);
                }
                catch { }

                Cmd.Run("reg.exe", "add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" /v Shell /t REG_SZ /d \"" + dst + " --ready\" /f", 15000);
                Cmd.Run("reg.exe", "delete \"HKCU\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" /v Shell /f", 15000);

                string restore = Path.Combine(dstDir, "restore-shell.cmd");
                File.WriteAllText(restore,
                    "@echo off\r\nreg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon\" /v Shell /t REG_SZ /d explorer.exe /f\r\nstart explorer.exe\r\n",
                    Encoding.Default);

                Cmd.Run("taskkill.exe", "/f /im explorer.exe", 10000);
                Cmd.Run("shutdown.exe", "/r /t 5 /c \"valineOS Setup preparing\"", 15000);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Prepare failed: " + ex.Message, "valineOS Setup",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
