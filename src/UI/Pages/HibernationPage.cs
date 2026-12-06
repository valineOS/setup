using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class HibernationPage : PageBase
    {
        private readonly ThemedToggle _fast;

        public HibernationPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("hib.title"), L.T("hib.subtitle"));

            Card card = MakeCard();
            TableLayoutPanel stack = new TableLayoutPanel();
            stack.Dock = DockStyle.Top;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.ColumnCount = 1;
            stack.RowCount = 0;
            stack.BackColor = theme.Surface;
            stack.Margin = new Padding(0);

            Label cur = MakeCardLabel(
                L.F("hib.current", probe.HibernateEnabled ? L.T("common.enabled") : L.T("common.disabled"),
                    probe.FastStartupEnabled ? L.T("common.enabled") : L.T("common.disabled")),
                theme.FontSmall, theme.Muted, theme.Surface);
            cur.Margin = new Padding(0, 0, 0, 8);
            AddRow(stack, cur);

            ThemedToggle hib = new ThemedToggle(theme, L.T("hib.hibernate"), L.T("hib.hibernateDesc"));
            hib.Checked = state.Hibernate;
            hib.CheckedChanged += delegate
            {
                state.Hibernate = hib.Checked;
                if (!hib.Checked)
                {
                    _fast.Checked = false;
                    state.FastStartup = false;
                }
                _fast.Enabled = hib.Checked;
                Changed();
            };
            AddRow(stack, hib);

            _fast = new ThemedToggle(theme, L.T("hib.fast"), L.T("hib.fastDesc") + "  " + L.T("hib.fastNeedsHibernate"));
            _fast.Checked = state.FastStartup && state.Hibernate;
            _fast.Enabled = state.Hibernate;
            _fast.CheckedChanged += delegate { state.FastStartup = _fast.Checked; Changed(); };
            AddRow(stack, _fast);

            card.Controls.Add(stack);
            Add(card);

            Card warn = MakeCard();
            Label w = MakeCardLabel(L.T("common.warning") + ": " + L.T("hib.warning"), theme.FontSmall, theme.Warning, theme.Surface);
            w.MaximumSize = new Size(660, 0);
            warn.Controls.Add(w);
            Add(warn);
        }

        public override string NavTitle { get { return L.T("nav.hibernate"); } }
        public override string NavSubtitle { get { return L.T("nav.hibernateSub"); } }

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
