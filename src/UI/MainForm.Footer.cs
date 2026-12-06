using System;
using System.Drawing;
using System.Windows.Forms;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private Control BuildFooter()
        {
            Panel f = new Panel();
            f.Dock = DockStyle.Fill;
            f.BackColor = T.Surface;
            f.Padding = new Padding(18, 0, 18, 0);
            f.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(T.Border)) e.Graphics.DrawLine(p, 0, 0, f.Width, 0);
            };

            _status = new Label();
            _status.AutoSize = false;
            _status.Dock = DockStyle.Fill;
            _status.TextAlign = ContentAlignment.MiddleLeft;
            _status.Font = T.FontSmall;
            _status.ForeColor = T.Muted;
            _status.BackColor = T.Surface;
            _status.Text = "Windows " + (Probe.IsWindows11 ? "11" : "10") + "  ·  " + Probe.Edition + "  ·  RAM " +
                           (Probe.RamKB / 1024 / 1024) + " GB";

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Right;
            buttons.AutoSize = true;
            buttons.WrapContents = false;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            buttons.BackColor = T.Surface;
            buttons.Padding = new Padding(0, (T.FooterHeight - T.ButtonHeight) / 2, 0, 0);

            _back = new ThemedButton(T, L.T("common.back"), ButtonStyle.Secondary);
            _next = new ThemedButton(T, L.T("common.next"), ButtonStyle.Primary);
            _back.Width = 104;
            _next.Width = 188;
            _back.Margin = new Padding(0, 0, 8, 0);
            _back.Click += delegate { Navigate(_current - 1); };
            _next.Click += delegate { NextAction(); };
            buttons.Controls.Add(_back);
            buttons.Controls.Add(_next);

            f.Controls.Add(_status);
            f.Controls.Add(buttons);
            return f;
        }

        private void NextAction()
        {
            if (_review.IsBusy) return;
            if (_current == _pages.Count - 1) _review.PrimaryAction();
            else Navigate(_current + 1);
        }
    }
}
