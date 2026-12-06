using System;
using System.IO;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private void KioskExit(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(this, L.T("exit.text"), L.T("exit.title"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r == DialogResult.Yes)
            {
                _allowClose = true;
                try { Persistence.Disable(null); } catch { }
                ShellRestore.Restore();
                if (_kiosk != null) _kiosk.AllowClose = true;
                Close();
            }
            else if (_kiosk != null) _kiosk.ResetExitRequest();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Smoke)
            {
                System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                t.Interval = 1200;
                t.Tick += delegate
                {
                    t.Stop();
                    try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "valineos-smoke.txt"), "OK"); } catch { }
                    _allowClose = true;
                    Close();
                };
                t.Start();
            }
            if (!DevMode)
            {
                _kiosk = new KioskController(this, T.IsWindows11);
                _kiosk.ExitRequested += KioskExit;
                _kiosk.Attach();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowClose && !DevMode) { e.Cancel = true; return; }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { if (_kiosk != null) { _kiosk.Detach(); _kiosk.Dispose(); } } catch { }
            State.Save();
            base.OnFormClosed(e);
        }
    }
}
