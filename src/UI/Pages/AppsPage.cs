using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class AppsPage : PageBase
    {
        private readonly SearchBox _search;
        private readonly Label _selected;
        private readonly Label _noResults;
        private readonly Label _recommendedHeader;
        private readonly Label _allHeader;
        private readonly List<AppRow> _recommended = new List<AppRow>();
        private readonly List<AppRow> _others = new List<AppRow>();

        public AppsPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("apps.title"), L.T("apps.subtitle"));

            Card winget = MakeCard();
            Label ws = MakeCardLabel(probe.WingetPath.Length > 0 ? L.T("apps.wingetReady") : L.T("apps.wingetMissing"),
                theme.FontBody, probe.WingetPath.Length > 0 ? theme.Success : theme.Warning, theme.Surface);
            ws.MaximumSize = new Size(680, 0);
            winget.Controls.Add(ws);
            Add(winget);

            _search = new SearchBox(theme, L.T("apps.searchPlaceholder"));
            _search.TextChanged += delegate { Filter(); };
            Add(_search);

            TableLayoutPanel bar = new TableLayoutPanel();
            bar.Dock = DockStyle.Top;
            bar.AutoSize = true;
            bar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bar.ColumnCount = 3;
            bar.RowCount = 1;
            bar.BackColor = theme.Background;
            bar.Margin = new Padding(0, 0, 0, 8);
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82f));
            bar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _selected = MakeLabel("", theme.FontSmall, theme.Muted);
            _selected.Margin = new Padding(0, 0, 0, 0);
            _selected.Anchor = AnchorStyles.Left;
            ThemedButton all = new ThemedButton(theme, L.T("common.selectAll"), ButtonStyle.Subtle);
            all.Height = theme.IsWindows11 ? 30 : 26;
            all.Dock = DockStyle.Fill;
            all.Click += delegate { SetVisible(true); };
            ThemedButton clear = new ThemedButton(theme, L.T("common.clear"), ButtonStyle.Subtle);
            clear.Height = theme.IsWindows11 ? 30 : 26;
            clear.Dock = DockStyle.Fill;
            clear.Click += delegate { SetVisible(false); };
            bar.Controls.Add(_selected, 0, 0);
            bar.Controls.Add(all, 1, 0);
            bar.Controls.Add(clear, 2, 0);
            Add(bar);

            _recommendedHeader = MakeLabel(L.T("apps.recommended"), theme.FontH2, theme.Text);
            _recommendedHeader.Margin = new Padding(0, 4, 0, 6);
            Add(_recommendedHeader);

            Card recCard = MakeCard();
            recCard.Padding = new Padding(8);
            TableLayoutPanel recStack = new TableLayoutPanel();
            recStack.Dock = DockStyle.Top;
            recStack.AutoSize = true;
            recStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            recStack.ColumnCount = 1;
            recStack.RowCount = 0;
            recStack.BackColor = theme.Surface;
            recStack.Margin = new Padding(0);
            recCard.Controls.Add(recStack);
            Add(recCard);

            _allHeader = MakeLabel(L.T("apps.all"), theme.FontH2, theme.Text);
            _allHeader.Margin = new Padding(0, 10, 0, 6);
            Add(_allHeader);

            Card otherCard = MakeCard();
            otherCard.Padding = new Padding(8);
            TableLayoutPanel otherStack = new TableLayoutPanel();
            otherStack.Dock = DockStyle.Top;
            otherStack.AutoSize = true;
            otherStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            otherStack.ColumnCount = 1;
            otherStack.RowCount = 0;
            otherStack.BackColor = theme.Surface;
            otherStack.Margin = new Padding(0);
            otherCard.Controls.Add(otherStack);
            Add(otherCard);

            _noResults = MakeLabel(L.T("apps.noResults"), theme.FontSmall, theme.Muted);
            _noResults.Visible = false;
            Add(_noResults);

            for (int i = 0; i < AppCatalog.Items.Count; i++)
            {
                AppItem item = AppCatalog.Items[i];
                AppRow row = new AppRow(theme, item);
                row.Checked = state.SelectedApps.Contains(item.Id);
                row.CheckedChanged += delegate
                {
                    AppRow r = (AppRow)row;
                    if (r.Checked) state.SelectedApps.Add(r.Item.Id);
                    else state.SelectedApps.Remove(r.Item.Id);
                    UpdateSelected();
                    Changed();
                };
                row.Margin = new Padding(0);
                row.Dock = DockStyle.Top;
                TableLayoutPanel target = item.Recommended ? recStack : otherStack;
                target.RowCount++;
                target.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                target.Controls.Add(row, 0, target.RowCount - 1);
                if (item.Recommended) _recommended.Add(row); else _others.Add(row);
            }

            UpdateSelected();
            Filter();
        }

        public override string NavTitle { get { return L.T("nav.apps"); } }
        public override string NavSubtitle { get { return L.T("nav.appsSub"); } }

        private void UpdateSelected()
        {
            _selected.Text = L.F("apps.selected", State.SelectedApps.Count);
        }

        private void SetVisible(bool select)
        {
            for (int i = 0; i < _recommended.Count; i++)
                if (_recommended[i].Visible) _recommended[i].Checked = select;
            for (int i = 0; i < _others.Count; i++)
                if (_others[i].Visible) _others[i].Checked = select;
            UpdateSelected();
            Changed();
        }

        private void Filter()
        {
            string q = _search.Text.Trim().ToLowerInvariant();
            bool anyRec = false;
            bool anyOther = false;
            for (int i = 0; i < _recommended.Count; i++)
            {
                bool show = Matches(_recommended[i].Item, q);
                _recommended[i].Visible = show;
                if (show) anyRec = true;
            }
            for (int i = 0; i < _others.Count; i++)
            {
                bool show = Matches(_others[i].Item, q);
                _others[i].Visible = show;
                if (show) anyOther = true;
            }
            _recommendedHeader.Visible = anyRec;
            _allHeader.Visible = anyOther;
            _noResults.Visible = !anyRec && !anyOther;
        }

        private static bool Matches(AppItem item, string q)
        {
            if (q.Length == 0) return true;
            return item.Name.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0 ||
                   item.Description.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0 ||
                   item.Id.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0;
        }
    }
}
