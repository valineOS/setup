using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace ValineOS.Setup.Services
{
    public static class RegistryBackup
    {
        public static string CreateBackup(Action<string> log)
        {
            string dir = Path.Combine(SetupState.DataDir, "backup", DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
            try
            {
                Directory.CreateDirectory(dir);
                List<string> values = new List<string>();
                values.Add("valineOS Setup backup");
                values.Add("Created: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                values.Add("");
                BackupDword(dir, "FastStartup", @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Session Manager\Power", "HiberbootEnabled", values);
                BackupDword(dir, "SvchostSplit", @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control", "SvcHostSplitThresholdInKB", values);
                BackupDword(dir, "Hibernate", @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled", values);

                string scheme = SystemProbe.RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Power\User\PowerSchemes", "ActivePowerScheme");
                if (!string.IsNullOrEmpty(scheme))
                {
                    string pow = Path.Combine(dir, "power-scheme.pow");
                    CommandResult r = Cmd.Run("powercfg.exe", "/export \"" + pow + "\" " + scheme, 30000);
                    values.Add("Power scheme: " + scheme + " -> power-scheme.pow");
                    if (!r.Ok) values.Add("Power scheme export failed: " + r.Error);
                }

                File.WriteAllLines(Path.Combine(dir, "values.txt"), values.ToArray(), Encoding.UTF8);
                if (log != null) log("Backup created: " + dir);
            }
            catch (Exception ex)
            {
                if (log != null) log("Backup failed: " + ex.Message);
            }
            return dir;
        }

        private static void BackupDword(string dir, string label, string keyPath, string name, List<string> values)
        {
            try
            {
                object value = null;
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (RegistryKey key = baseKey.OpenSubKey(keyPath, false))
                {
                    if (key != null) value = key.GetValue(name, null);
                }
                List<string> reg = new List<string>();
                reg.Add("Windows Registry Editor Version 5.00");
                reg.Add("");
                reg.Add("[" + keyPath + "]");
                if (value == null)
                {
                    reg.Add("\"" + name + "\"=-");
                    values.Add(label + ": (value did not exist)");
                }
                else
                {
                    int dword = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                    reg.Add("\"" + name + "\"=dword:" + ((uint)dword).ToString("X8"));
                    values.Add(label + ": " + name + " = " + dword);
                }
                File.WriteAllLines(Path.Combine(dir, label + ".reg"), reg.ToArray(), Encoding.Unicode);
            }
            catch (Exception ex)
            {
                values.Add(label + ": backup error " + ex.Message);
            }
        }
    }
}
