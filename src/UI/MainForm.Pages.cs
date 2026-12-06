using System;
using System.Windows.Forms;
using ValineOS.Setup.Services;
using ValineOS.Setup.UI.Pages;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private void CreatePages()
        {
            _welcome = new WelcomePage(T, State, Probe);
            AppearancePage appearance = new AppearancePage(T, State, Probe);
            CompactOsPage compact = new CompactOsPage(T, State, Probe);
            HibernationPage hibernate = new HibernationPage(T, State, Probe);
            SvchostPage svchost = new SvchostPage(T, State, Probe);
            PowerPage power = new PowerPage(T, State, Probe);
            AppsPage apps = new AppsPage(T, State, Probe);
            _review = new ReviewPage(T, State, Probe);

            AddPage(_welcome);
            AddPage(appearance);
            appearance.DarkModeChanged += delegate { L.SetLanguage(State.Language); BuildAll(); };
            AddPage(compact);
            AddPage(hibernate);
            AddPage(svchost);
            AddPage(power);
            AddPage(apps);
            AddPage(_review);

            _review.BusyChanged += delegate { SetBusy(_review.IsBusy); };
            _review.PrimaryStateChanged += delegate { UpdateNext(); };
            _review.FinishRequested += delegate { FinishSetup(); };
            _review.RestartRequested += delegate { RestartPc(); };
        }

        private void AddPage(PageBase page)
        {
            page.Visible = false;
            page.Dock = DockStyle.Fill;
            _content.Controls.Add(page);
            _pages.Add(page);
        }
    }
}
