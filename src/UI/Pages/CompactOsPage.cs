using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class CompactOsPage : PageBase
    {
        public CompactOsPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("compact.title"), L.T("compact.subtitle"));

            Card card = MakeCard();
            TableLayoutPanel stack = new TableLayoutPanel();
            stack.Dock = DockStyle.Top;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.ColumnCount = 1;
            stack.RowCount = 0;
            stack.BackColor = theme.Surface;
            stack.Margin = new Padding(0);

            string current = probe.CompactOsEnabled.HasValue
                ? (probe.CompactOsEnabled.Value ? L.T("common.enabled") : L.T("common.disabled"))
                : L.T("common.unknown");
            Label cur = MakeCardLabel(L.F("compact.current", current), theme.FontSmall, theme.Muted, theme.Surface);
            cur.Margin = new Padding(0, 0, 0, 8);
            AddRow(stack, cur);

            ThemedToggle toggle = new ThemedToggle(theme, L.T("compact.enable"), L.T("compact.description"));
            toggle.Checked = state.CompactOs;
            toggle.CheckedChanged += delegate { state.CompactOs = toggle.Checked; Changed(); };
            AddRow(stack, toggle);

            card.Controls.Add(stack);
            Add(card);

            Card warn = MakeCard();
            Label w = MakeCardLabel(L.T("common.warning") + ": " + L.T("compact.warning"), theme.FontSmall, theme.Warning, theme.Surface);
            warn.Controls.Add(w);
            Add(warn);
        }

        public override string NavTitle { get { return L.T("nav.compact"); } }
        public override string NavSubtitle { get { return L.T("nav.compactSub"); } }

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
