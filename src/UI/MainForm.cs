using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;
using ValineOS.Setup.UI.Pages;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm : Form
    {
        private readonly Theme T;
        private readonly SetupState State;
        private readonly SystemProbe Probe;
        private readonly bool DevMode;
        private readonly bool Smoke;
        private readonly bool Resume;
        private readonly List<PageBase> _pages = new List<PageBase>();
        private TableLayoutPanel _root;
        private Panel _content;
        private ThemedButton _back;
        private ThemedButton _next;
        private ThemedButton _en;
        private ThemedButton _ru;
        private Label _status;
        private Label _stepLabel;
        private ThemedProgressBar _stepBar;
        private ReviewPage _review;
        private WelcomePage _welcome;
        private int _current;
        private bool _allowClose;
        private KioskController _kiosk;

        public MainForm(Theme theme, SetupState state, SystemProbe probe, bool devMode, bool smoke, bool resume)
        {
            T = theme;
            State = state;
            Probe = probe;
            DevMode = devMode;
            Smoke = smoke;
            Resume = resume;

            Text = L.T("app.name");
            Icon = Assets.AppIcon();
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = theme.Background;
            DoubleBuffered = true;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int w = Math.Min(980, wa.Width - 48);
            int h = Math.Min(700, wa.Height - 48);
            if (w < 760) w = Math.Min(wa.Width - 16, 760);
            if (h < 560) h = Math.Min(wa.Height - 16, 560);
            Size = new Size(w, h);
            Location = new Point(wa.Left + (wa.Width - w) / 2, wa.Top + (wa.Height - h) / 2);

            BuildAll();
        }
    }
}
