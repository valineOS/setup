using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI
{
    public abstract class PageBase : UserControl
    {
        protected readonly Theme T;
        protected readonly SetupState State;
        protected readonly SystemProbe Probe;
        protected TableLayoutPanel Stack;
        private Panel _scroll;
        private readonly List<Label> _wrap = new List<Label>();

        public event EventHandler StateChanged;

        protected PageBase(Theme theme, SetupState state, SystemProbe probe)
        {
            T = theme;
            State = state;
            Probe = probe;
            Dock = DockStyle.Fill;
            BackColor = theme.Background;
            DoubleBuffered = true;
        }

        public abstract string NavTitle { get; }
        public abstract string NavSubtitle { get; }

        public virtual void OnActivated() { }

        protected void Initialize(string title, string subtitle)
        {
            _scroll = new Panel();
            _scroll.Dock = DockStyle.Fill;
            _scroll.AutoScroll = true;
            _scroll.BackColor = T.Background;
            _scroll.Padding = new Padding(T.PagePadding, T.PagePadding, T.PagePadding, T.PagePadding);

            Stack = new TableLayoutPanel();
            Stack.Dock = DockStyle.Top;
            Stack.AutoSize = true;
            Stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Stack.ColumnCount = 1;
            Stack.RowCount = 0;
            Stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            Stack.Margin = new Padding(0);
            Stack.Padding = new Padding(0);
            Stack.BackColor = T.Background;

            Label h = MakeLabel(title, T.FontH1, T.Text);
            h.Margin = new Padding(0, 0, 0, 4);
            Add(h);
            Label s = MakeLabel(subtitle, T.FontBody, T.Muted);
            s.Margin = new Padding(0, 0, 0, 22);
            Add(s);

            _scroll.Controls.Add(Stack);
            Controls.Add(_scroll);
            _scroll.Resize += delegate { LayoutStack(); };
            LayoutStack();
        }

        private void LayoutStack()
        {
            int width = _scroll.ClientSize.Width - _scroll.Padding.Horizontal;
            if (width < 100) width = 100;
            Stack.Width = width;
            for (int i = 0; i < Stack.Controls.Count; i++)
            {
                Control c = Stack.Controls[i];
                if (c is Label) c.MaximumSize = new Size(width - 4, 0);
                if (c.Dock == DockStyle.Top) c.Width = width;
            }
            for (int i = 0; i < _wrap.Count; i++) _wrap[i].MaximumSize = new Size(width - 4, 0);
        }

        protected void Add(Control c)
        {
            c.Margin = new Padding(0, 0, 0, 12);
            if (!(c is Label) && c.Dock == DockStyle.None) c.Dock = DockStyle.Top;
            if (c is Label) c.MaximumSize = new Size(Math.Max(100, Stack.Width - 4), 0);
            Stack.RowCount++;
            Stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Stack.Controls.Add(c, 0, Stack.RowCount - 1);
        }

        protected void AddSpacer(int height)
        {
            Panel p = new Panel();
            p.Height = height;
            p.BackColor = T.Background;
            p.Margin = new Padding(0);
            Add(p);
        }

        protected Label MakeLabel(string text, Font font, Color color)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = T.Background;
            l.MaximumSize = new Size(Math.Max(100, Stack.Width - 4), 0);
            _wrap.Add(l);
            return l;
        }

        protected Label MakeCardLabel(string text, Font font, Color color, Color background)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = background;
            return l;
        }

        protected Card MakeCard()
        {
            Card c = new Card(T);
            c.AutoSize = true;
            c.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            c.Dock = DockStyle.Top;
            return c;
        }

        protected TableLayoutPanel MakeRow(params Control[] controls)
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.AutoSize = true;
            row.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            row.Dock = DockStyle.Top;
            row.BackColor = T.Surface;
            row.Margin = new Padding(0);
            row.ColumnCount = controls.Length;
            row.RowCount = 1;
            for (int i = 0; i < controls.Length; i++)
            {
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / controls.Length));
                controls[i].Margin = new Padding(i == 0 ? 0 : 8, 0, 0, 0);
                row.Controls.Add(controls[i], i, 0);
            }
            return row;
        }

        protected void ScrollToBottom()
        {
            if (_scroll == null) return;
            try { _scroll.AutoScrollPosition = new Point(0, _scroll.VerticalScroll.Maximum); } catch { }
        }

        protected void Changed()
        {
            State.Save();
            if (StateChanged != null) StateChanged(this, EventArgs.Empty);
        }

        protected static string OnOff(bool value)
        {
            return value ? L.T("common.on") : L.T("common.off");
        }
    }
}
