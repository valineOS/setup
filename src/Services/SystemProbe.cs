using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ValineOS.Setup.Services
{
    public sealed class SystemProbe
    {
        public bool IsWindows11;
        public string WindowsVersion = "";
        public string WindowsDisplayVersion = "";
        public string Edition = "";
        public int Build;
        public ulong RamKB;
        public bool IsAdmin;
        public bool EthernetConnected;
        public string EthernetName = "";
        public string EthernetIp = "";
        public bool HibernateEnabled;
        public bool FastStartupEnabled;
        public bool DarkMode;
        public bool? CompactOsEnabled;
        public int SvchostCount;
        public uint SvchostThreshold = 380000;
        public string ActivePowerPlanGuid = "";
        public string ActivePowerPlanName = "";
        public string WingetPath = "";
        public long FreeSystemBytes;

        public static SystemProbe Run()
        {
            SystemProbe p = new SystemProbe();
            try
            {
                Version v = Environment.OSVersion.Version;
                p.Build = v.Build;
                p.IsWindows11 = v.Build >= 22000;
                p.WindowsVersion = v.Major + "." + v.Minor + "." + v.Build;
                p.WindowsDisplayVersion = RegString(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "DisplayVersion");
                p.Edition = RegString(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "EditionID");
                p.RamKB = GetRamKB();
                p.IsAdmin = IsAdministrator();
                p.HibernateEnabled = RegInt(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled") != 0;
                p.FastStartupEnabled = RegInt(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Session Manager\Power", "HiberbootEnabled") != 0;
                p.DarkMode = RegString(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme") == "0";
                p.CompactOsEnabled = QueryCompactOs();
                p.SvchostCount = System.Diagnostics.Process.GetProcessesByName("svchost").Length;
                p.SvchostThreshold = (uint)RegInt(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "SvcHostSplitThresholdInKB");
                if (p.SvchostThreshold == 0) p.SvchostThreshold = 380000;
                p.ActivePowerPlanGuid = RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Power\User\PowerSchemes", "ActivePowerScheme");
                if (string.IsNullOrEmpty(p.ActivePowerPlanGuid)) p.ActivePowerPlanGuid = QueryActivePlan();
                p.ActivePowerPlanName = PlanName(p.ActivePowerPlanGuid);
                p.WingetPath = FindWinget();
                p.FreeSystemBytes = GetFreeSystemBytes();
                ProbeEthernet(p);
            }
            catch { }
            return p;
        }

        public bool CompactOsIsOn { get { return CompactOsEnabled.HasValue && CompactOsEnabled.Value; } }

        public bool SvchostGrouped { get { return SvchostThreshold >= 0xFFFFFF00; } }

        private static void ProbeEthernet(SystemProbe p)
        {
            try
            {
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                for (int i = 0; i < nics.Length; i++)
                {
                    NetworkInterface ni = nics[i];
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType != NetworkInterfaceType.Ethernet &&
                        ni.NetworkInterfaceType != NetworkInterfaceType.GigabitEthernet &&
                        ni.NetworkInterfaceType != NetworkInterfaceType.FastEthernetT) continue;
                    string lower = ni.Name.ToLowerInvariant();
                    if (lower.Contains("vpn") || lower.Contains("virtual") || lower.Contains("hyper-v") ||
                        lower.Contains("vmware") || lower.Contains("virtualbox") || lower.Contains("radmin") ||
                        lower.Contains("tailscale") || lower.Contains("zerotier") || lower.Contains("wsl") ||
                        lower.Contains("tap-") || lower.Contains("tun") || lower.Contains("vethernet")) continue;
                    IPInterfaceProperties props = ni.GetIPProperties();
                    bool gateway = false;
                    for (int g = 0; g < props.GatewayAddresses.Count; g++)
                    {
                        IPAddress ga = props.GatewayAddresses[g].Address;
                        if (!ga.Equals(IPAddress.Any) && !ga.Equals(IPAddress.None)) { gateway = true; break; }
                    }
                    if (!gateway) continue;
                    string ip = "";
                    for (int j = 0; j < props.UnicastAddresses.Count; j++)
                    {
                        IPAddress a = props.UnicastAddresses[j].Address;
                        if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) { ip = a.ToString(); break; }
                    }
                    if (ip.Length == 0) continue;
                    p.EthernetConnected = true;
                    p.EthernetName = ni.Name;
                    p.EthernetIp = ip;
                    return;
                }
            }
            catch { }
        }

        private static bool? QueryCompactOs()
        {
            try
            {
                CommandResult r = Cmd.Run("compact.exe", "/CompactOS:query", 15000);
                string s = (r.Output + " " + r.Error).ToLowerInvariant();
                if (s.Contains("is enabled") || s.Contains("включ") || s.Contains("always")) return true;
                if (s.Contains("is disabled") || s.Contains("отключ") || s.Contains("never")) return false;
            }
            catch { }
            return null;
        }

        private static string QueryActivePlan()
        {
            try
            {
                CommandResult r = Cmd.Run("powercfg.exe", "/getactivescheme", 8000);
                Match m = Regex.Match(r.Output + " " + r.Error, "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}");
                if (m.Success) return m.Value;
            }
            catch { }
            return "";
        }

        public static string PlanName(string guid)
        {
            if (string.Equals(guid, "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", StringComparison.OrdinalIgnoreCase)) return L.T("power.high");
            if (string.Equals(guid, "381b4222-f694-41f0-9685-ff5bb260df2e", StringComparison.OrdinalIgnoreCase)) return L.T("power.balanced");
            if (string.Equals(guid, "e9a42b02-d5df-448d-aa00-03f14749eb61", StringComparison.OrdinalIgnoreCase)) return "Ultimate Performance";
            if (string.Equals(guid, "a1841308-3541-4fab-bc81-f71556f20b4a", StringComparison.OrdinalIgnoreCase)) return "Power saver";
            return string.IsNullOrEmpty(guid) ? L.T("common.unknown") : guid;
        }

        public static string FindWinget()
        {
            try
            {
                CommandResult r = Cmd.Run("where.exe", "winget.exe", 5000);
                if (r.Ok)
                {
                    string[] lines = r.Output.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    if (lines.Length > 0 && File.Exists(lines[0].Trim())) return lines[0].Trim();
                }
            }
            catch { }
            try
            {
                string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\winget.exe");
                if (File.Exists(local)) return local;
            }
            catch { }
            return "";
        }

        private static bool IsAdministrator()
        {
            try
            {
                WindowsIdentity id = WindowsIdentity.GetCurrent();
                WindowsPrincipal p = new WindowsPrincipal(id);
                return p.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        private static ulong GetRamKB()
        {
            try
            {
                MEMORYSTATUSEX m = new MEMORYSTATUSEX();
                m.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
                if (GlobalMemoryStatusEx(ref m)) return m.ullTotalPhys / 1024;
            }
            catch { }
            return 0;
        }

        private static long GetFreeSystemBytes()
        {
            try
            {
                string root = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows));
                if (string.IsNullOrEmpty(root)) root = "C:\\";
                DriveInfo d = new DriveInfo(root);
                return d.AvailableFreeSpace;
            }
            catch { return 0; }
        }

        public static string RegString(RegistryHive hive, string path, string name)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64))
                using (RegistryKey key = baseKey.OpenSubKey(path, false))
                {
                    if (key == null) return "";
                    object v = key.GetValue(name, "");
                    return v == null ? "" : v.ToString();
                }
            }
            catch { return ""; }
        }

        public static int RegInt(RegistryHive hive, string path, string name)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64))
                using (RegistryKey key = baseKey.OpenSubKey(path, false))
                {
                    if (key == null) return 0;
                    object v = key.GetValue(name, 0);
                    if (v == null) return 0;
                    return Convert.ToInt32(v, CultureInfo.InvariantCulture);
                }
            }
            catch { return 0; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
    }
}
