using System;
using System.IO;
using System.Security.Principal;
using System.Text;
using ValineOS.Setup.Services;

namespace ValineOS.Setup
{
    internal static partial class Program
    {
        private static bool IsAdmin()
        {
            try
            {
                WindowsPrincipal p = new WindowsPrincipal(WindowsIdentity.GetCurrent());
                return p.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        private static void Crash(Exception ex)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "valineos-crash.txt");
                File.AppendAllText(path, DateTime.Now.ToString() + Environment.NewLine + (ex == null ? "unknown" : ex.ToString()) + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }

        private static void WriteProbe(SystemProbe p)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Windows 11: " + p.IsWindows11);
                sb.AppendLine("Version: " + p.WindowsVersion + " " + p.WindowsDisplayVersion);
                sb.AppendLine("Edition: " + p.Edition);
                sb.AppendLine("Admin: " + p.IsAdmin);
                sb.AppendLine("RAM KB: " + p.RamKB);
                sb.AppendLine("Ethernet: " + p.EthernetConnected + " " + p.EthernetName + " " + p.EthernetIp);
                sb.AppendLine("Hibernate: " + p.HibernateEnabled);
                sb.AppendLine("Fast Startup: " + p.FastStartupEnabled);
                sb.AppendLine("CompactOS: " + (p.CompactOsEnabled.HasValue ? p.CompactOsEnabled.Value.ToString() : "unknown"));
                sb.AppendLine("svchost: " + p.SvchostCount + " threshold=" + p.SvchostThreshold);
                sb.AppendLine("Power plan: " + p.ActivePowerPlanGuid);
                sb.AppendLine("WinGet: " + p.WingetPath);
                sb.AppendLine("Free GB: " + (p.FreeSystemBytes / 1024 / 1024 / 1024));
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "valineos-probe.txt"), sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }
}
