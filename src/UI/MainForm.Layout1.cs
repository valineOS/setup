using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private void BuildAll()
        {
            int keep = _current;
            bool first = _pages.Count == 0;
            SuspendLayout();
            if (_root != null)
            {
                Controls.Remove(_root);
                _root.Dispose();
            }
            _pages.Clear();
            _root = new TableLayoutPanel();
            _root.Dock = DockStyle.Fill;
            _root.ColumnCount = 1;
            _root.RowCount = 2;
            _root.BackColor = T.Background;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, T.HeaderHeight));
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            _root.Controls.Add(BuildHeader(), 0, 0);
            _root.Controls.Add(BuildBody(), 0, 1);
            Controls.Add(_root);
            ResumeLayout(true);
            Navigate(first && Resume ? _pages.Count - 1 : Math.Min(keep, _pages.Count - 1));
        }

        private Control BuildHeader()
        {
            TableLayoutPanel h = new TableLayoutPanel();
            h.Dock = DockStyle.Fill;
            h.ColumnCount = 3;
            h.RowCount = 1;
            h.BackColor = T.Background;
            h.Padding = new Padding(18, 0, 18, 0);
            h.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46f));
            h.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            h.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            h.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            h.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(T.Border)) e.Graphics.DrawLine(p, 0, h.Height - 1, h.Width, h.Height - 1);
            };
            h.Controls.Add(HeaderLogo(), 0, 0);
            h.Controls.Add(HeaderTitle(), 1, 0);
            h.Controls.Add(HeaderLang(), 2, 0);
            return h;
        }

        private Control HeaderLogo()
        {
            PictureBox logo = new PictureBox();
            logo.Size = new Size(30, 30);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Image = Assets.LogoDark;
            logo.Anchor = AnchorStyles.None;
            logo.Margin = new Padding(0);
            return logo;
        }

        private Control HeaderTitle()
        {
            TableLayoutPanel title = new TableLayoutPanel();
            title.Dock = DockStyle.Fill;
            title.ColumnCount = 1;
            title.RowCount = 2;
            title.BackColor = T.Background;
            title.Margin = new Padding(0);
            title.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            title.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label name = new Label();
            name.AutoSize = true;
            name.Text = L.T("app.name");
            name.Font = T.FontH2;
            name.ForeColor = T.Text;
            name.BackColor = T.Background;
            name.Margin = new Padding(0, 0, 0, 0);
            Label sub = new Label();
            sub.AutoSize = true;
            sub.Text = "Windows " + (Probe.IsWindows11 ? "11" : "10") + "  ·  " + Probe.Edition + "  ·  " + Probe.Build;
            sub.Font = T.FontSmall;
            sub.ForeColor = T.Muted;
            sub.BackColor = T.Background;
            sub.Margin = new Padding(0, 2, 0, 0);
            title.Controls.Add(name, 0, 0);
            title.Controls.Add(sub, 0, 1);
            return title;
        }

        private Control HeaderLang()
        {
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.AutoSize = true;
            flow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = false;
            flow.Anchor = AnchorStyles.Right;
            flow.BackColor = T.Background;
            flow.Margin = new Padding(0);
            _en = new ThemedButton(T, "EN", ButtonStyle.Subtle);
            _ru = new ThemedButton(T, "RU", ButtonStyle.Subtle);
            _en.Width = 46; _ru.Width = 46;
            _en.Height = 28; _ru.Height = 28;
            _en.Selected = !L.IsRussian;
            _ru.Selected = L.IsRussian;
            _en.Margin = new Padding(0, 0, 4, 0);
            _ru.Margin = new Padding(0, 0, 0, 0);
            _en.Click += delegate { SetLanguage("en"); };
            _ru.Click += delegate { SetLanguage("ru"); };
            flow.Controls.Add(_en);
            flow.Controls.Add(_ru);
            return flow;
        }
    }
}
