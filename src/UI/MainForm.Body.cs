using System;
using System.Drawing;
using System.Windows.Forms;

namespace ValineOS.Setup.UI
{
    public sealed partial class MainForm
    {
        private Control BuildBody()
        {
            return BuildRight();
        }

        private Control BuildRight()
        {
            TableLayoutPanel right = new TableLayoutPanel();
            right.Dock = DockStyle.Fill;
            right.ColumnCount = 1;
            right.RowCount = 3;
            right.BackColor = T.Background;
            right.Margin = new Padding(0);
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, T.FooterHeight));
            _content = new Panel();
            _content.Dock = DockStyle.Fill;
            _content.BackColor = T.Background;
            CreatePages();
            right.Controls.Add(BuildStepStrip(), 0, 0);
            right.Controls.Add(_content, 0, 1);
            right.Controls.Add(BuildFooter(), 0, 2);
            return right;
        }

        private Control BuildStepStrip()
        {
            TableLayoutPanel strip = new TableLayoutPanel();
            strip.Dock = DockStyle.Fill;
            strip.ColumnCount = 1;
            strip.RowCount = 2;
            strip.BackColor = T.Background;
            strip.Padding = new Padding(T.PagePadding, 10, T.PagePadding, 6);
            strip.Margin = new Padding(0);
            strip.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            strip.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _stepLabel = new Label();
            _stepLabel.AutoSize = true;
            _stepLabel.Font = T.FontSmall;
            _stepLabel.ForeColor = T.Muted;
            _stepLabel.BackColor = T.Background;
            _stepLabel.Margin = new Padding(0, 0, 0, 7);
            _stepBar = new ThemedProgressBar(T);
            _stepBar.Height = 4;
            _stepBar.Dock = DockStyle.Top;
            strip.Controls.Add(_stepLabel, 0, 0);
            strip.Controls.Add(_stepBar, 0, 1);
            return strip;
        }
    }
}
