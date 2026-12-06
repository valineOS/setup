using System;
using System.Diagnostics;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private void SetLanguage(string lang)
        {
            if (_review != null && _review.IsBusy) return;
            L.SetLanguage(lang);
            Text = L.T("app.name");
            State.Language = lang;
            State.Save();
            BuildAll();
        }

        private void FinishSetup()
        {
            _allowClose = true;
            State.Completed = true;
            State.Save();
            try { Persistence.Disable(null); } catch { }
            ShellRestore.Restore();
            DeleteSelf();
            if (_kiosk != null) _kiosk.AllowClose = true;
            Close();
        }

        private void RestartPc()
        {
            _allowClose = true;
            State.Completed = true;
            State.Save();
            ShellRestore.Restore();
            DeleteSelf();
            if (_kiosk != null) _kiosk.AllowClose = true;
            try { Cmd.Run("shutdown.exe", "/r /t 10 /c \"valineOS Setup\"", 15000); } catch { }
            Close();
        }

        private void DeleteSelf()
        {
            try
            {
                string exe = Application.ExecutablePath;
                string cmd = "timeout /t 2 /nobreak >nul & del /f /q \"" + exe + "\" & rmdir /s /q \"C:\\valineOS\\downloads\" >nul 2>&1";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + cmd)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                });
            }
            catch { }
        }
    }
}
