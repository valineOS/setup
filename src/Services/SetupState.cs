using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ValineOS.Setup.Services
{
    public sealed class SetupState
    {
        public string Language = "en";
        public bool WindowsUpdateStopped = true;
        public bool DarkMode;
        public bool CompactOs;
        public bool Hibernate;
        public bool FastStartup;
        public bool SvchostGroup;
        public string PowerPlan = "balanced";
        public bool UsbSuspend;
        public bool PcieAspm;
        public bool CpuBoost;
        public bool ActiveCooling;
        public bool DiskNoSleep;
        public bool SleepOff;
        public bool DisplayOff;
        public bool AppsInitialized;
        public bool Completed;
        public HashSet<string> SelectedApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public bool Loaded;

        public static string FilePath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "valineOS");
                return Path.Combine(dir, "setup.ini");
            }
        }

        public static string DataDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "valineOS"); }
        }

        public static SetupState Load()
        {
            SetupState s = new SetupState();
            try
            {
                string path = FilePath;
                if (!File.Exists(path))
                {
                    s.Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru" ? "ru" : "en";
                    return s;
                }
                s.Loaded = true;
                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    switch (k)
                    {
                        case "lang": s.Language = v == "ru" ? "ru" : "en"; break;
                        case "windowsUpdateStopped": s.WindowsUpdateStopped = v != "0"; break;
                        case "darkMode": s.DarkMode = v == "1"; break;
                        case "compactOs": s.CompactOs = v == "1"; break;
                        case "hibernate": s.Hibernate = v == "1"; break;
                        case "fastStartup": s.FastStartup = v == "1"; break;
                        case "svchostGroup": s.SvchostGroup = v == "1"; break;
                        case "powerPlan": s.PowerPlan = v == "high" ? "high" : "balanced"; break;
                        case "usbSuspend": s.UsbSuspend = v == "1"; break;
                        case "pcieAspm": s.PcieAspm = v == "1"; break;
                        case "cpuBoost": s.CpuBoost = v == "1"; break;
                        case "activeCooling": s.ActiveCooling = v == "1"; break;
                        case "diskNoSleep": s.DiskNoSleep = v == "1"; break;
                        case "sleepOff": s.SleepOff = v == "1"; break;
                        case "displayOff": s.DisplayOff = v == "1"; break;
                        case "appsInitialized": s.AppsInitialized = v == "1"; break;
                        case "completed": s.Completed = v == "1"; break;
                        case "apps":
                            s.SelectedApps.Clear();
                            string[] ids = v.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int j = 0; j < ids.Length; j++) s.SelectedApps.Add(ids[j]);
                            break;
                    }
                }
            }
            catch { }
            return s;
        }

        public void ApplyProbeDefaults(SystemProbe probe, bool firstRun)
        {
            if (firstRun)
            {
                CompactOs = probe.CompactOsIsOn;
                DarkMode = probe.DarkMode;
                Hibernate = probe.HibernateEnabled;
                FastStartup = probe.FastStartupEnabled;
                SvchostGroup = probe.SvchostGrouped;
                PowerPlan = string.Equals(probe.ActivePowerPlanGuid, "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", StringComparison.OrdinalIgnoreCase) ? "high" : "balanced";
                if (!AppsInitialized)
                {
                    for (int i = 0; i < AppCatalog.Items.Count; i++)
                        if (AppCatalog.Items[i].Recommended) SelectedApps.Add(AppCatalog.Items[i].Id);
                    AppsInitialized = true;
                }
            }
        }

        public void Save()
        {
            try
            {
                string dir = DataDir;
                Directory.CreateDirectory(dir);
                List<string> lines = new List<string>();
                lines.Add("lang=" + Language);
                lines.Add("windowsUpdateStopped=" + B(WindowsUpdateStopped));
                lines.Add("darkMode=" + B(DarkMode));
                lines.Add("compactOs=" + B(CompactOs));
                lines.Add("hibernate=" + B(Hibernate));
                lines.Add("fastStartup=" + B(FastStartup));
                lines.Add("svchostGroup=" + B(SvchostGroup));
                lines.Add("powerPlan=" + PowerPlan);
                lines.Add("usbSuspend=" + B(UsbSuspend));
                lines.Add("pcieAspm=" + B(PcieAspm));
                lines.Add("cpuBoost=" + B(CpuBoost));
                lines.Add("activeCooling=" + B(ActiveCooling));
                lines.Add("diskNoSleep=" + B(DiskNoSleep));
                lines.Add("sleepOff=" + B(SleepOff));
                lines.Add("displayOff=" + B(DisplayOff));
                lines.Add("appsInitialized=" + B(AppsInitialized));
                lines.Add("completed=" + B(Completed));
                lines.Add("apps=" + JoinApps());
                File.WriteAllLines(FilePath, lines.ToArray());
            }
            catch { }
        }

        private static string B(bool value) { return value ? "1" : "0"; }

        private string JoinApps()
        {
            List<string> list = new List<string>(SelectedApps);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return string.Join("|", list.ToArray());
        }
    }
}
