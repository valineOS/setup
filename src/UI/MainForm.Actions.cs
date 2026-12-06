using System;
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
            if (_kiosk != null) _kiosk.AllowClose = true;
            Close();
        }

        private void RestartPc()
        {
            _allowClose = true;
            State.Completed = true;
            State.Save();
            ShellRestore.Restore();
            if (_kiosk != null) _kiosk.AllowClose = true;
            try { Cmd.Run("shutdown.exe", "/r /t 10 /c \"valineOS Setup\"", 15000); } catch { }
            Close();
        }
    }
}
