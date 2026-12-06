using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class WelcomePage : PageBase
    {
        private Label _netTitle;
        private Label _netDetail;
        private Label _updateStatus;
        private ThemedButton _check;
        private ThemedButton _install;
        private ThemedProgressBar _progress;
        private bool _checking;
        private bool _checked;
        private AppUpdateInfo _appUpdate;

        public WelcomePage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("welcome.title"), L.T("welcome.subtitle"));

            BannerPanel banner = new BannerPanel(theme);
            banner.Height = 222;
            banner.Margin = new Padding(0, 0, 0, 20);
            Add(banner);

            Card net = MakeCard();
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Top;
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.ColumnCount = 2;
            grid.RowCount = 4;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190f));
            for (int i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.BackColor = theme.Surface;
            grid.Margin = new Padding(0);

            _netTitle = MakeCardLabel(probe.EthernetConnected ? L.T("welcome.ethernetOn") : L.T("welcome.ethernetOff"),
                theme.FontH2, probe.EthernetConnected ? theme.Success : theme.Warning, theme.Surface);
            _netDetail = MakeCardLabel(probe.EthernetConnected
                    ? L.F("welcome.networkName", probe.EthernetName + "  ·  " + probe.EthernetIp)
                    : L.T("welcome.network"),
                theme.FontSmall, theme.Muted, theme.Surface);
            _netDetail.Margin = new Padding(0, 4, 0, 12);

            _check = new ThemedButton(theme, L.T("welcome.check"), ButtonStyle.Secondary);
            _check.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _check.Width = 178;
            _check.Click += delegate { CheckUpdates(); };

            _progress = new ThemedProgressBar(theme);
            _progress.Marquee = false;
            _progress.Visible = false;
            _progress.Margin = new Padding(0, 4, 0, 12);
            _progress.Dock = DockStyle.Top;

            _updateStatus = MakeCardLabel("", theme.FontBody, theme.Muted, theme.Surface);
            _updateStatus.Margin = new Padding(0, 4, 0, 8);

            _install = new ThemedButton(theme, L.T("welcome.installAppUpdate"), ButtonStyle.Primary);
            _install.Width = 290;
            _install.Enabled = false;
            _install.Anchor = AnchorStyles.Left;
            _install.Click += delegate { InstallAppUpdate(); };

            grid.Controls.Add(_netTitle, 0, 0);
            grid.Controls.Add(_check, 1, 0);
            grid.Controls.Add(_netDetail, 0, 1);
            grid.SetColumnSpan(_netDetail, 2);
            grid.Controls.Add(_progress, 0, 2);
            grid.SetColumnSpan(_progress, 2);
            grid.Controls.Add(_updateStatus, 0, 3);
            grid.Controls.Add(_install, 1, 3);
            net.Controls.Add(grid);
            Add(net);

            Card stopCard = MakeCard();
            ThemedToggle stop = new ThemedToggle(theme, L.T("welcome.updateStop"), L.T("welcome.updateStopDesc"));
            stop.Checked = state.WindowsUpdateStopped;
            stop.CheckedChanged += delegate { state.WindowsUpdateStopped = stop.Checked; Changed(); };
            stopCard.Controls.Add(stop);
            Add(stopCard);

            Card info = MakeCard();
            TableLayoutPanel infoStack = new TableLayoutPanel();
            infoStack.Dock = DockStyle.Top;
            infoStack.AutoSize = true;
            infoStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            infoStack.ColumnCount = 1;
            infoStack.RowCount = 0;
            infoStack.BackColor = theme.Surface;
            infoStack.Margin = new Padding(0);
            Label infoTitle = MakeCardLabel(L.T("welcome.infoTitle"), theme.FontH2, theme.Text, theme.Surface);
            infoTitle.Margin = new Padding(0, 0, 0, 10);
            AddRow(infoStack, infoTitle);
            AddRow(infoStack, MakeCardLabel("•  " + L.T("welcome.info1"), theme.FontBody, theme.Muted, theme.Surface));
            AddRow(infoStack, MakeCardLabel("•  " + L.T("welcome.info2"), theme.FontBody, theme.Muted, theme.Surface));
            AddRow(infoStack, MakeCardLabel("•  " + L.T("welcome.info3"), theme.FontBody, theme.Muted, theme.Surface));
            AddRow(infoStack, MakeCardLabel("•  " + L.T("welcome.info4"), theme.FontBody, theme.Muted, theme.Surface));
            info.Controls.Add(infoStack);
            Add(info);

            Label note = MakeLabel(L.T("welcome.autoNote"), theme.FontSmall, theme.Muted);
            note.Margin = new Padding(2, 0, 0, 12);
            Add(note);

        }

        public override string NavTitle { get { return L.T("nav.welcome"); } }
        public override string NavSubtitle { get { return L.T("nav.welcomeSub"); } }

        private static void AddRow(TableLayoutPanel panel, Control c)
        {
            c.Margin = new Padding(0, 0, 0, 5);
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(c, 0, panel.RowCount - 1);
        }

        public override void OnActivated()
        {
            if (!_checked && !_checking)
            {
                if (Probe.EthernetConnected) CheckUpdates();
                else _updateStatus.Text = L.T("welcome.ethernetOff");
            }
        }

        private void CheckUpdates()
        {
            if (_checking) return;
            _checking = true;
            _checked = true;
            _check.Enabled = false;
            _progress.Visible = true;
            _progress.Marquee = true;
            _updateStatus.ForeColor = T.Muted;
            _updateStatus.Text = L.T("welcome.checking");
            _install.Enabled = false;

            Task.Run(delegate
            {
                AppUpdateInfo r = AppUpdateService.Check();
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        _checking = false;
                        _check.Enabled = true;
                        _progress.Marquee = false;
                        _progress.Visible = false;
                        if (r.Error.Length > 0)
                        {
                            _updateStatus.ForeColor = T.Danger;
                            _updateStatus.Text = L.F("welcome.checkFailed", r.Error);
                            _install.Enabled = false;
                        }
                        else if (r.Available)
                        {
                            _updateStatus.ForeColor = T.Success;
                            _updateStatus.Text = L.F("welcome.appUpdateAvailable", r.Version);
                            _appUpdate = r;
                            _install.Enabled = true;
                        }
                        else
                        {
                            _updateStatus.ForeColor = T.Success;
                            _updateStatus.Text = L.T("welcome.appUpToDate");
                            _install.Enabled = false;
                        }
                        Changed();
                    }));
                }
                catch { }
            });
        }

        private void InstallAppUpdate()
        {
            if (_appUpdate == null || !_appUpdate.Available) return;
            _install.Enabled = false;
            _check.Enabled = false;
            _progress.Visible = true;
            _progress.Marquee = true;
            _updateStatus.ForeColor = T.Muted;
            _updateStatus.Text = L.T("welcome.downloading");
            Task.Run(delegate
            {
                try
                {
                    string file = AppUpdateService.Download(_appUpdate, null);
                    BeginInvoke(new MethodInvoker(delegate { AppUpdateService.InstallAndRestart(file, null); }));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        _checking = false;
                        _check.Enabled = true;
                        _progress.Marquee = false;
                        _progress.Visible = false;
                        _updateStatus.ForeColor = T.Danger;
                        _updateStatus.Text = L.F("welcome.checkFailed", ex.Message);
                    }));
                }
            });
        }
    }
}
