using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI
{
    public static class Draw2
    {
        public static GraphicsPath Rounded(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0 || r.Width <= 1 || r.Height <= 1)
            {
                path.AddRectangle(r);
                return path;
            }
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            Rectangle arc = new Rectangle(r.X, r.Y, d, d);
            path.AddArc(arc, 180, 90);
            arc.X = r.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = r.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = r.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, Color color, Rectangle r, int radius)
        {
            using (GraphicsPath p = Rounded(r, radius))
            using (SolidBrush b = new SolidBrush(color)) g.FillPath(b, p);
        }

        public static void DrawRounded(Graphics g, Color color, Rectangle r, int radius)
        {
            using (GraphicsPath p = Rounded(r, radius))
            using (Pen pen = new Pen(color)) g.DrawPath(pen, p);
        }

        public static Color Blend(Color a, Color b, double t)
        {
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
    }

    public enum ButtonStyle
    {
        Primary,
        Secondary,
        Subtle,
        Danger
    }

    public sealed class ThemedButton : Control
    {
        private readonly Theme _t;
        private ButtonStyle _style;
        private bool _selected;
        private bool _hover;
        private bool _down;

        public ThemedButton(Theme theme, string text, ButtonStyle style)
        {
            _t = theme;
            _style = style;
            Text = text;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Font = theme.FontButton;
            Height = theme.ButtonHeight;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        public ButtonStyle Style
        {
            get { return _style; }
            set { _style = value; Invalidate(); }
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = _t.IsWindows11 ? 6 : 2;
            Color fill = Color.Transparent;
            Color border = Color.Transparent;
            Color fg = _t.Text;

            if (!Enabled)
            {
                fill = _t.SurfaceAlt;
                border = _t.Border;
                fg = _t.Muted;
            }
            else if (_style == ButtonStyle.Primary)
            {
                fill = _down ? _t.AccentPressed : (_hover ? _t.AccentHover : _t.Accent);
                border = fill;
                fg = _t.AccentText;
            }
            else if (_style == ButtonStyle.Danger)
            {
                fill = _down ? Draw2.Blend(_t.Danger, Color.Black, 0.18) : (_hover ? Draw2.Blend(_t.Danger, Color.White, 0.12) : _t.Danger);
                border = fill;
                fg = Color.White;
            }
            else if (_style == ButtonStyle.Subtle)
            {
                fill = _down ? _t.AccentSoft : (_hover ? _t.NavHover : Color.Transparent);
                border = Color.Transparent;
                fg = _selected ? _t.Accent : _t.Text;
            }
            else
            {
                fill = _down ? _t.AccentSoft : (_hover ? _t.SurfaceAlt : _t.Surface);
                border = _selected ? _t.Accent : _t.BorderStrong;
                fg = _selected ? _t.Accent : _t.Text;
            }

            if (fill != Color.Transparent) Draw2.FillRounded(g, fill, r, radius);
            if (border != Color.Transparent) Draw2.DrawRounded(g, border, r, radius);

            Rectangle textRect = new Rectangle(8, 0, Width - 16, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (Focused && ShowFocusCues)
            {
                Rectangle fr = new Rectangle(3, 3, Width - 7, Height - 7);
                using (Pen p = new Pen(_t.IsWindows11 ? _t.Accent : _t.Text))
                {
                    p.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(p, fr);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Focus(); Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }
    }

    public sealed class ThemedToggle : Control
    {
        private readonly Theme _t;
        private bool _checked;
        private bool _hover;

        public event EventHandler CheckedChanged;

        public ThemedToggle(Theme theme, string title, string description)
        {
            _t = theme;
            Title = title;
            Description = description;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Font = theme.FontBody;
            Height = theme.IsWindows11 ? 64 : 58;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.CheckButton;
        }

        public string Title { get; set; }
        public string Description { get; set; }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = _t.IsWindows11 ? 8 : 2;
            if (_hover && Enabled) Draw2.FillRounded(g, _t.SurfaceAlt, new Rectangle(0, 0, Width - 1, Height - 1), radius);

            int switchW = _t.IsWindows11 ? 44 : 40;
            int switchH = _t.IsWindows11 ? 24 : 22;
            int sx = Width - switchW - 2;
            int sy = (Height - switchH) / 2;
            Color track = !Enabled ? _t.Border : (_checked ? _t.Accent : _t.BorderStrong);
            Draw2.FillRounded(g, track, new Rectangle(sx, sy, switchW, switchH), switchH / 2);
            int knob = switchH - 6;
            int kx = _checked ? sx + switchW - knob - 3 : sx + 3;
            using (SolidBrush kb = new SolidBrush(_checked && Enabled ? Color.White : _t.Surface))
                g.FillEllipse(kb, kx, sy + 3, knob, knob);

            int textW = Width - switchW - 20;
            Rectangle titleRect = new Rectangle(0, Description == null ? 0 : 4, textW, Description == null ? Height : 26);
            TextRenderer.DrawText(g, Title, Font, titleRect, Enabled ? _t.Text : _t.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (!string.IsNullOrEmpty(Description))
            {
                Rectangle descRect = new Rectangle(0, 28, textW, Height - 30);
                TextRenderer.DrawText(g, Description, _t.FontSmall, descRect, Enabled ? _t.Muted : Draw2.Blend(_t.Muted, _t.Background, 0.5),
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Enabled && e.Button == MouseButtons.Left)
            {
                Focus();
                Checked = !Checked;
            }
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (Enabled && e.KeyCode == Keys.Space)
            {
                Checked = !Checked;
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }
    }

    public sealed class ThemedProgressBar : Control
    {
        private readonly Theme _t;
        private readonly Timer _timer;
        private int _value;
        private bool _marquee;
        private int _offset;

        public ThemedProgressBar(Theme theme)
        {
            _t = theme;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = theme.IsWindows11 ? 8 : 6;
            _timer = new Timer();
            _timer.Interval = 35;
            _timer.Tick += delegate
            {
                _offset += 5;
                if (_offset > Width + 100) _offset = -100;
                Invalidate();
            };
        }

        public int Value
        {
            get { return _value; }
            set { _value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public bool Marquee
        {
            get { return _marquee; }
            set
            {
                _marquee = value;
                if (value) { _offset = -100; _timer.Start(); }
                else _timer.Stop();
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = Height / 2;
            Draw2.FillRounded(g, _t.SurfaceAlt, new Rectangle(0, 0, Width, Height), radius);
            if (_marquee)
            {
                int w = Math.Max(80, Width / 4);
                int x = _offset;
                Rectangle clip = new Rectangle(0, 0, Width, Height);
                Region old = g.Clip;
                g.SetClip(clip);
                Draw2.FillRounded(g, _t.Accent, new Rectangle(x, 0, w, Height), radius);
                g.Clip = old;
            }
            else if (_value > 0)
            {
                int w = (int)((long)Width * _value / 100);
                if (w < Height && w > 0) w = Height;
                Draw2.FillRounded(g, _t.Accent, new Rectangle(0, 0, w, Height), radius);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    public class Card : Panel
    {
        protected readonly Theme T;

        public Card(Theme theme)
        {
            T = theme;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = theme.Surface;
            Padding = new Padding(theme.CardPadding);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath p = Draw2.Rounded(new Rectangle(0, 0, Width, Height), T.Radius))
            {
                Region old = Region;
                Region = new Region(p);
                if (old != null) old.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(T.Surface);
            using (Pen p = new Pen(T.Border))
                e.Graphics.DrawPath(p, Draw2.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), T.Radius));
        }
    }

    public sealed class BannerPanel : Control
    {
        private readonly Theme _t;

        public BannerPanel(Theme theme)
        {
            _t = theme;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = theme.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Image img = Assets.Banner;
            Rectangle dest = new Rectangle(0, 0, Width, Height);
            if (img != null)
            {
                float scale = Math.Max((float)Width / img.Width, (float)Height / img.Height);
                int sw = (int)(Width / scale);
                int sh = (int)(Height / scale);
                int sx = (img.Width - sw) / 2;
                int sy = (img.Height - sh) / 2;
                using (Region clip = new Region(Draw2.Rounded(dest, _t.IsWindows11 ? 10 : 0)))
                {
                    Region old = g.Clip;
                    g.SetClip(clip, CombineMode.Intersect);
                    g.DrawImage(img, dest, new Rectangle(sx, sy, sw, sh), GraphicsUnit.Pixel);
                    g.Clip = old;
                }
                using (Pen p = new Pen(_t.Border))
                    g.DrawPath(p, Draw2.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), _t.IsWindows11 ? 10 : 0));
            }
        }
    }

    public sealed class SearchBox : Panel
    {
        private readonly Theme _t;
        private readonly TextBox _box;
        private readonly Label _hint;

        public SearchBox(Theme theme, string placeholder)
        {
            _t = theme;
            Height = theme.ControlHeight;
            BackColor = theme.Surface;
            Padding = new Padding(14, 0, 14, 0);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _box = new TextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.Font = theme.FontBody;
            _box.BackColor = theme.Surface;
            _box.ForeColor = theme.Text;
            _box.Location = new Point(14, 8);
            _box.Width = Width - 28;
            _box.TextChanged += delegate { UpdateHint(); if (TextChanged != null) TextChanged(this, EventArgs.Empty); };
            _box.GotFocus += delegate { UpdateHint(); Invalidate(); };
            _box.LostFocus += delegate { UpdateHint(); Invalidate(); };

            _hint = new Label();
            _hint.AutoSize = false;
            _hint.Text = placeholder;
            _hint.Font = theme.FontBody;
            _hint.ForeColor = theme.Muted;
            _hint.BackColor = theme.Surface;
            _hint.TextAlign = ContentAlignment.MiddleLeft;
            _hint.Location = new Point(14, 0);
            _hint.Height = Height;
            _hint.Cursor = Cursors.IBeam;
            _hint.Click += delegate { _box.Focus(); };

            Controls.Add(_box);
            Controls.Add(_hint);
            _hint.BringToFront();
            UpdateHint();
        }

        public new event EventHandler TextChanged;
        public TextBox InnerTextBox { get { return _box; } }
        public override string Text { get { return _box.Text; } set { _box.Text = value; } }

        public void SetPlaceholder(string text) { _hint.Text = text; }

        private void UpdateHint()
        {
            _hint.Visible = _box.Text.Length == 0;
            _hint.BringToFront();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (_box == null || _hint == null) return;
            _box.Location = new Point(14, (Height - _box.Height) / 2);
            _box.Width = Width - 28;
            _hint.Location = new Point(14, 0);
            _hint.Height = Height;
            _hint.Width = Width - 28;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color border = _box.Focused ? _t.Accent : _t.BorderStrong;
            Draw2.DrawRounded(e.Graphics, border, new Rectangle(0, 0, Width - 1, Height - 1), _t.IsWindows11 ? 6 : 2);
            if (_box.Focused)
                Draw2.DrawRounded(e.Graphics, Draw2.Blend(_t.Accent, _t.Surface, 0.55), new Rectangle(1, 1, Width - 3, Height - 3), _t.IsWindows11 ? 5 : 1);
        }
    }

    public sealed class NavButton : Control
    {
        private readonly Theme _t;
        private bool _selected;
        private bool _hover;

        public NavButton(Theme theme, string title, string subtitle)
        {
            _t = theme;
            Title = title;
            Subtitle = subtitle;
            Height = theme.IsWindows11 ? 58 : 52;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PageTab;
        }

        public string Title { get; set; }
        public string Subtitle { get; set; }
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width, Height - 4);
            if (_selected) Draw2.FillRounded(g, _t.NavSelected, r, _t.IsWindows11 ? 7 : 0);
            else if (_hover) Draw2.FillRounded(g, _t.NavHover, r, _t.IsWindows11 ? 7 : 0);
            if (_selected)
            {
                using (SolidBrush b = new SolidBrush(_t.Accent))
                    g.FillRectangle(b, new Rectangle(0, 10, 3, Height - 24));
            }
            int left = _t.IsWindows11 ? 18 : 16;
            Rectangle tr = new Rectangle(left, 8, Width - left - 10, 22);
            TextRenderer.DrawText(g, Title, _t.FontNav, tr, _t.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            Rectangle sr = new Rectangle(left, 28, Width - left - 10, 18);
            TextRenderer.DrawText(g, Subtitle, _t.FontNavSub, sr, _t.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(_t.Accent)) { p.DashStyle = DashStyle.Dot; g.DrawRectangle(p, new Rectangle(4, 4, Width - 9, Height - 13)); }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    }

    public sealed class AppRow : Control
    {
        private readonly Theme _t;
        private bool _checked;
        private bool _hover;

        public event EventHandler CheckedChanged;

        public AppRow(Theme theme, AppItem item)
        {
            _t = theme;
            Item = item;
            Height = theme.IsWindows11 ? 66 : 60;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.CheckButton;
        }

        public AppItem Item { get; private set; }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (_hover) Draw2.FillRounded(g, _t.SurfaceAlt, new Rectangle(0, 0, Width - 1, Height - 1), _t.IsWindows11 ? 6 : 2);

            int box = _t.IsWindows11 ? 20 : 17;
            Rectangle cb = new Rectangle(2, (Height - box) / 2, box, box);
            if (_checked) Draw2.FillRounded(g, _t.Accent, cb, _t.IsWindows11 ? 4 : 1);
            else Draw2.FillRounded(g, _t.Surface, cb, _t.IsWindows11 ? 4 : 1);
            if (!_checked) Draw2.DrawRounded(g, _t.BorderStrong, cb, _t.IsWindows11 ? 4 : 1);
            if (_checked)
            {
                using (Pen p = new Pen(Color.White, 2f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    g.DrawLines(p, new Point[] {
                        new Point(cb.X + 5, cb.Y + box / 2),
                        new Point(cb.X + box / 2 - 1, cb.Bottom - 5),
                        new Point(cb.Right - 4, cb.Y + 5)
                    });
                }
            }

            int badgeW = 0;
            if (Item.Recommended)
            {
                string badge = L.T("common.recommended");
                Size bs = TextRenderer.MeasureText(g, badge, _t.FontSmall);
                badgeW = bs.Width + 16;
                Rectangle br = new Rectangle(Width - badgeW - 2, (Height - 22) / 2, badgeW, 22);
                Draw2.FillRounded(g, _t.AccentSoft, br, _t.IsWindows11 ? 11 : 2);
                TextRenderer.DrawText(g, badge, _t.FontSmall, br, _t.Accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            else if (Item.Sponsor)
            {
                string badge = "Sponsor";
                Size bs = TextRenderer.MeasureText(g, badge, _t.FontSmall);
                badgeW = bs.Width + 16;
                Rectangle br = new Rectangle(Width - badgeW - 2, (Height - 22) / 2, badgeW, 22);
                Color bg = Color.FromArgb(220, 245, 225);
                Color fg = Color.FromArgb(16, 124, 16);
                Draw2.FillRounded(g, bg, br, _t.IsWindows11 ? 11 : 2);
                TextRenderer.DrawText(g, badge, _t.FontSmall, br, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }

            int tx = box + 16;
            int tw = Width - tx - badgeW - (badgeW > 0 ? 12 : 4);
            Rectangle nr = new Rectangle(tx, 7, tw, 24);
            TextRenderer.DrawText(g, Item.Name, _t.FontBody, nr, _t.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            Rectangle dr = new Rectangle(tx, 31, tw, 22);
            TextRenderer.DrawText(g, Item.Description, _t.FontSmall, dr, _t.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(_t.Accent)) { p.DashStyle = DashStyle.Dot; g.DrawRectangle(p, new Rectangle(1, 1, Width - 4, Height - 4)); }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { Focus(); Checked = !Checked; }
            base.OnMouseUp(e);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; }
            base.OnKeyDown(e);
        }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    }

    public sealed class SpoilerCard : Card
    {
        private readonly Label _title;
        private readonly Label _status;
        private readonly ThemedButton _more;
        private readonly Label _details;
        private bool _open;

        public SpoilerCard(Theme theme, string title, string status, string details)
            : base(theme)
        {
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(theme.CardPadding);

            _title = new Label();
            _title.AutoSize = true;
            _title.Font = theme.FontH2;
            _title.ForeColor = theme.Text;
            _title.BackColor = theme.Surface;
            _title.Text = title;

            _status = new Label();
            _status.AutoSize = true;
            _status.Font = theme.FontBody;
            _status.ForeColor = theme.Muted;
            _status.BackColor = theme.Surface;
            _status.Text = status;
            _status.MaximumSize = new Size(520, 0);

            _more = new ThemedButton(theme, L.T("common.more"), ButtonStyle.Subtle);
            _more.Width = theme.IsWindows11 ? 92 : 84;
            _more.Height = theme.IsWindows11 ? 30 : 26;
            _more.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _more.Click += delegate
            {
                _open = !_open;
                _details.Visible = _open;
                _more.Text = _open ? L.T("common.less") : L.T("common.more");
                PerformLayout();
                if (Parent != null) Parent.PerformLayout();
            };

            _details = new Label();
            _details.AutoSize = true;
            _details.Font = theme.FontMono;
            _details.ForeColor = theme.Text;
            _details.BackColor = theme.SurfaceAlt;
            _details.Padding = new Padding(10);
            _details.Text = details;
            _details.Visible = false;
            _details.MaximumSize = new Size(520, 0);

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Top;
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.ColumnCount = 2;
            grid.RowCount = 3;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _more.Width + 8));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.Controls.Add(_title, 0, 0);
            grid.Controls.Add(_more, 1, 0);
            grid.Controls.Add(_status, 0, 1);
            grid.SetColumnSpan(_status, 2);
            grid.Controls.Add(_details, 0, 2);
            grid.SetColumnSpan(_details, 2);
            grid.Margin = new Padding(0);
            Controls.Add(grid);

            Resize += delegate
            {
                int w = Math.Max(160, Width - Padding.Horizontal - 4);
                _status.MaximumSize = new Size(w, 0);
                _details.MaximumSize = new Size(w, 0);
                if (_open) _details.Width = w;
            };
        }

        public void SetStatus(string status) { _status.Text = status; PerformLayout(); }
        public void SetDetails(string details) { _details.Text = details; PerformLayout(); }
    }

    public sealed class LogView : Panel
    {
        private readonly RichTextBox _box;
        private readonly Regex _ansi = new Regex("\\x1B\\[[0-9;?]*[ -/]*[@-~]", RegexOptions.Compiled);

        public LogView(Theme theme)
        {
            BackColor = theme.LogBackground;
            _box = new RichTextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.ReadOnly = true;
            _box.BackColor = theme.LogBackground;
            _box.ForeColor = theme.LogText;
            _box.Font = theme.FontMono;
            _box.WordWrap = false;
            _box.ScrollBars = RichTextBoxScrollBars.Vertical;
            _box.DetectUrls = false;
            _box.Dock = DockStyle.Fill;
            Padding = new Padding(12);
            Controls.Add(_box);
        }

        public void Clear() { _box.Clear(); }

        public void Append(string text)
        {
            Append(text, Color.Empty);
        }

        public void Append(string text, Color color)
        {
            if (text == null) return;
            text = _ansi.Replace(text, "");
            bool atBottom = _box.SelectionStart >= _box.TextLength - 2;
            _box.SelectionStart = _box.TextLength;
            _box.SelectionLength = 0;
            if (color != Color.Empty) _box.SelectionColor = color;
            else _box.SelectionColor = _box.ForeColor;
            _box.AppendText(text + Environment.NewLine);
            if (atBottom) _box.SelectionStart = _box.TextLength;
            _box.ScrollToCaret();
        }
    }
}
