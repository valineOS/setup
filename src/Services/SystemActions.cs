using System;
using System.Collections.Generic;

namespace ValineOS.Setup.Services
{
    public static class SystemActions
    {
        public const string BalancedGuid = "381b4222-f694-41f0-9685-ff5bb260df2e";
        public const string HighGuid = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";

        public static string PlanGuid(string plan)
        {
            return string.Equals(plan, "high", StringComparison.OrdinalIgnoreCase) ? HighGuid : BalancedGuid;
        }

        public static bool ApplyDarkMode(bool enable, Action<string> log)
        {
            int value = enable ? 0 : 1;
            string key = "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize";
            bool ok = true;
            ok &= RunLogged("reg.exe", "add \"" + key + "\" /v AppsUseLightTheme /t REG_DWORD /d " + value + " /f", 30000, log);
            ok &= RunLogged("reg.exe", "add \"" + key + "\" /v SystemUsesLightTheme /t REG_DWORD /d " + value + " /f", 30000, log);
            RunLogged("rundll32.exe", "user32.dll,UpdatePerUserSystemParameters", 15000, log);
            return ok;
        }

        public static bool StopWindowsUpdate(Action<string> log)
        {
            RunLogged("sc.exe", "stop wuauserv", 30000, log);
            RunLogged("sc.exe", "config wuauserv start= demand", 30000, log);
            RunLogged("sc.exe", "stop UsoSvc", 30000, log);
            RunLogged("sc.exe", "config UsoSvc start= demand", 30000, log);
            return true;
        }

        public static bool SetCompactOs(bool enable, Action<string> log)
        {
            return RunLogged("compact.exe", enable ? "/CompactOS:always" : "/CompactOS:never", 0, log);
        }

        public static bool SetHibernate(bool enable, Action<string> log)
        {
            return RunLogged("powercfg.exe", enable ? "/hibernate on" : "/hibernate off", 30000, log);
        }

        public static bool SetFastStartup(bool enable, Action<string> log)
        {
            string args = "add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v HiberbootEnabled /t REG_DWORD /d " +
                          (enable ? "1" : "0") + " /f";
            return RunLogged("reg.exe", args, 30000, log);
        }

        public static bool SetSvchostGroup(bool enable, uint originalThreshold, Action<string> log)
        {
            uint value = enable ? 0xFFFFFFFF : (originalThreshold >= 0xFFFFFF00 ? 380000u : originalThreshold);
            string args = "add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\" /v SvcHostSplitThresholdInKB /t REG_DWORD /d " +
                          value.ToString() + " /f";
            return RunLogged("reg.exe", args, 30000, log);
        }

        public static bool ApplyPower(SetupState state, Action<string> log)
        {
            string scheme = PlanGuid(state.PowerPlan);
            bool ok = true;
            if (state.UsbSuspend)
                ok &= SetAcValue(scheme, "2a737441-1930-4402-8d77-b2bebba308a3", "48e6b7a6-50f5-4782-a5d4-53bb8f07e226", "0", log);
            if (state.PcieAspm)
                ok &= SetAcValue(scheme, "501a4d13-42af-4429-9fd1-a8218c268e20", "ee12f906-d277-404b-b6da-e5fa1a576df5", "0", log);
            if (state.CpuBoost)
                ok &= SetAcValue(scheme, "54533251-82be-4824-96c1-47b60b740d00", "be337238-0d82-4146-a960-4f3749d470c7", "2", log);
            if (state.ActiveCooling)
                ok &= SetAcValue(scheme, "54533251-82be-4824-96c1-47b60b740d00", "94d3a615-a899-4ac5-ae2b-e4d8f634367f", "1", log);
            if (state.DiskNoSleep)
                ok &= SetAcValue(scheme, "0012ee47-9041-4b5d-9b77-535fba8b1442", "6738e2c4-e8a5-4a42-b16a-e040e769756e", "0", log);
            if (state.SleepOff)
                ok &= RunLogged("powercfg.exe", "/change standby-timeout-ac 0", 30000, log);
            if (state.DisplayOff)
                ok &= RunLogged("powercfg.exe", "/change monitor-timeout-ac 0", 30000, log);
            ok &= RunLogged("powercfg.exe", "/setactive " + scheme, 30000, log);
            return ok;
        }

        private static bool SetAcValue(string scheme, string subgroup, string setting, string value, Action<string> log)
        {
            string args = "/setacvalueindex " + scheme + " " + subgroup + " " + setting + " " + value;
            return RunLogged("powercfg.exe", args, 30000, log);
        }

        public static bool RunLogged(string file, string args, int timeoutMs, Action<string> log)
        {
            if (log != null) log("> " + file + " " + args);
            CommandResult r = Cmd.Run(file, args, timeoutMs);
            if (!string.IsNullOrEmpty(r.Output)) LogLines(r.Output, log);
            if (!string.IsNullOrEmpty(r.Error)) LogLines(r.Error, log);
            if (!r.Ok && log != null) log("! exit code " + r.ExitCode + (r.TimedOut ? " (timed out)" : ""));
            return r.Ok;
        }

        public static void LogLines(string text, Action<string> log)
        {
            if (log == null || text == null) return;
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split(new char[] { '\n' });
            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Trim().Length > 0) log("  " + lines[i].TrimEnd());
        }
    }
}
