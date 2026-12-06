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
            bool resume = Has(args, "--resume") || Has(args, "--ready");
            bool probeOnly = Has(args, "--probe");
            bool prepare = Has(args, "--prepare") || (args.Length == 0);
            string lang = Value(args, "--lang");
            if (prepare && !dev && !smoke && !probeOnly)
            {
                PrepareSelf();
                return;
            }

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
                    try
                    {
                        System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo();
                        psi.FileName = Application.ExecutablePath;
                        psi.Arguments = string.Join(" ", args);
                        psi.Verb = "runas";
                        psi.UseShellExecute = true;
                        System.Diagnostics.Process.Start(psi);
                    }
                    catch { }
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
