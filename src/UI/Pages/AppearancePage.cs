using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class AppearancePage : PageBase
    {
        public event EventHandler DarkModeChanged;

        public AppearancePage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("appearance.title"), L.T("appearance.subtitle"));

            Card card = MakeCard();
            TableLayoutPanel stack = new TableLayoutPanel();
            stack.Dock = DockStyle.Top;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.ColumnCount = 1;
            stack.RowCount = 0;
            stack.BackColor = theme.Surface;
            stack.Margin = new Padding(0);

            Label cur = MakeCardLabel(L.F("appearance.current", probe.DarkMode ? L.T("common.on") : L.T("common.off")),
                theme.FontSmall, theme.Muted, theme.Surface);
            cur.Margin = new Padding(0, 0, 0, 8);
            AddRow(stack, cur);

            ThemedToggle dark = new ThemedToggle(theme, L.T("appearance.dark"), L.T("appearance.darkDesc"));
            dark.Checked = state.DarkMode;
            dark.CheckedChanged += delegate { state.DarkMode = dark.Checked; Changed(); if (DarkModeChanged != null) DarkModeChanged(this, EventArgs.Empty); };
            AddRow(stack, dark);

            card.Controls.Add(stack);
            Add(card);

            Label note = MakeLabel(L.T("appearance.note"), theme.FontSmall, theme.Muted);
            Add(note);
        }

        public override string NavTitle { get { return L.T("nav.appearance"); } }
        public override string NavSubtitle { get { return L.T("nav.appearanceSub"); } }

        private static void AddRow(TableLayoutPanel panel, Control c)
        {
            c.Margin = new Padding(0, 0, 0, 6);
            if (c is ThemedToggle) c.Dock = DockStyle.Top;
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(c, 0, panel.RowCount - 1);
        }
    }
}
