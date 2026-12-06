using System;
using System.IO;

namespace ValineOS.Setup.Services
{
    public static class Persistence
    {
        public const string TaskName = "valineOS Setup";

        public static bool Enable(Action<string> log)
        {
            string exe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "valineOS.Setup.exe");
            if (!File.Exists(exe)) exe = System.Windows.Forms.Application.ExecutablePath;
            string args = "/Create /SC ONLOGON /RL HIGHEST /TN \"" + TaskName + "\" /TR \"\\\"" + exe + "\\\" --resume\" /F";
            return SystemActions.RunLogged("schtasks.exe", args, 30000, log);
        }

        public static bool Disable(Action<string> log)
        {
            string args = "/Delete /TN \"" + TaskName + "\" /F";
            CommandResult r = Cmd.Run("schtasks.exe", args, 30000);
            if (r.Ok)
            {
                if (log != null) log("Removed logon task \"" + TaskName + "\".");
            }
            else if (log != null)
            {
                string text = r.All;
                if (text.IndexOf("cannot find", StringComparison.OrdinalIgnoreCase) < 0 &&
                    text.IndexOf("не удается найти", StringComparison.OrdinalIgnoreCase) < 0)
                    log("Could not remove logon task: " + text);
            }
            return r.Ok;
        }

        public static bool Exists()
        {
            CommandResult r = Cmd.Run("schtasks.exe", "/Query /TN \"" + TaskName + "\"", 15000);
            return r.Ok;
        }
    }
}
