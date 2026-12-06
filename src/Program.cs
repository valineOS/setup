using System;
using System.Threading;
using System.Windows.Forms;
using ValineOS.Setup.Services;
using ValineOS.Setup.UI;

namespace ValineOS.Setup
{
    internal static partial class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool dev = Has(args, "--dev") || Has(args, "--smoke");
            bool smoke = Has(args, "--smoke");
            bool resume = Has(args, "--resume");
            bool probeOnly = Has(args, "--probe");
            string lang = Value(args, "--lang");

            SetDpi();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { Crash(e.Exception); };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e) { Crash(e.ExceptionObject as Exception); };

            bool created;
            using (Mutex mutex = new Mutex(true, "Global\\valineOS.Setup", out created))
            {
                if (!created) { MessageBox.Show("valineOS Setup is already running.", "valineOS Setup"); return; }
                if (!IsAdmin() && !dev)
                {
                    L.SetLanguage(string.IsNullOrEmpty(lang) ? "en" : lang);
                    MessageBox.Show(L.T("admin.required"), L.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetupState state = SetupState.Load();
                if (!string.IsNullOrEmpty(lang)) state.Language = lang;
                L.SetLanguage(state.Language);
                SystemProbe probe = SystemProbe.Run();
                state.ApplyProbeDefaults(probe, !state.Loaded);

                if (probeOnly) { WriteProbe(probe); return; }

                Theme theme = Theme.Create(probe.IsWindows11, state.DarkMode);
                Application.Run(new MainForm(theme, state, probe, dev, smoke, resume));
            }
        }
    }
}
