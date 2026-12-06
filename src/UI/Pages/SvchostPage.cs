using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class SvchostPage : PageBase
    {
        public SvchostPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("svc.title"), L.T("svc.subtitle"));

            Card card = MakeCard();
            TableLayoutPanel stack = new TableLayoutPanel();
            stack.Dock = DockStyle.Top;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.ColumnCount = 1;
            stack.RowCount = 0;
            stack.BackColor = theme.Surface;
            stack.Margin = new Padding(0);

            Label cur = MakeCardLabel(L.F("svc.current", probe.SvchostCount, probe.SvchostThreshold), theme.FontSmall, theme.Muted, theme.Surface);
            cur.Margin = new Padding(0, 0, 0, 8);
            AddRow(stack, cur);

            ThemedToggle toggle = new ThemedToggle(theme, L.T("svc.enable"), L.T("svc.description"));
            toggle.Checked = state.SvchostGroup;
            toggle.CheckedChanged += delegate { state.SvchostGroup = toggle.Checked; Changed(); };
            AddRow(stack, toggle);

            card.Controls.Add(stack);
            Add(card);

            Card warn = MakeCard();
            Label w = MakeCardLabel(L.T("common.warning") + ": " + L.T("svc.warning"), theme.FontSmall, theme.Warning, theme.Surface);
            w.MaximumSize = new Size(660, 0);
            warn.Controls.Add(w);
            Add(warn);
        }

        public override string NavTitle { get { return L.T("nav.svchost"); } }
        public override string NavSubtitle { get { return L.T("nav.svchostSub"); } }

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
