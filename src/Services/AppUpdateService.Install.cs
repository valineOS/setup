using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace ValineOS.Setup.Services
{
    public static partial class AppUpdateService
    {
        public static string Download(AppUpdateInfo info, Action<string> log)
        {
            string dir = Path.Combine(SetupState.DataDir, "update");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "valineOS.Setup.exe");
            if (log != null) log("Downloading " + info.Version + "...");
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
            using (System.Net.WebClient wc = new System.Net.WebClient())
            {
                wc.Headers["User-Agent"] = "valineOS-setup";
                wc.DownloadFile(info.Url, file);
            }
            if (log != null) log("Downloaded to " + file);
            return file;
        }

        public static void InstallAndRestart(string downloaded, Action<string> log)
        {
            string exe = System.Windows.Forms.Application.ExecutablePath;
            string cmd = Path.Combine(Path.GetTempPath(), "valineos-update.cmd");
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("timeout /t 2 /nobreak >nul");
            sb.AppendLine("copy /y \"" + downloaded + "\" \"" + exe + "\" >nul");
            sb.AppendLine("start \"\" \"" + exe + "\"");
            sb.AppendLine("del \"%~f0\"");
            File.WriteAllText(cmd, sb.ToString(), Encoding.Default);
            if (log != null) log("Restarting with the new build...");
            Process.Start(new ProcessStartInfo("cmd.exe", "/c \"" + cmd + "\"") { UseShellExecute = false, CreateNoWindow = true });
            System.Windows.Forms.Application.Exit();
        }
    }
}
