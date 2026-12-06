using System;
using System.Drawing;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class PowerPage : PageBase
    {
        private readonly ThemedButton _balanced;
        private readonly ThemedButton _high;

        public PowerPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("power.title"), L.T("power.subtitle"));

            Card planCard = MakeCard();
            TableLayoutPanel planStack = new TableLayoutPanel();
            planStack.Dock = DockStyle.Top;
            planStack.AutoSize = true;
            planStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            planStack.ColumnCount = 1;
            planStack.RowCount = 0;
            planStack.BackColor = theme.Surface;
            planStack.Margin = new Padding(0);

            Label cur = MakeCardLabel(L.F("power.current", SystemProbe.PlanName(probe.ActivePowerPlanGuid)), theme.FontSmall, theme.Muted, theme.Surface);
            cur.Margin = new Padding(0, 0, 0, 10);
            AddRow(planStack, cur);

            Label planTitle = MakeCardLabel(L.T("power.plan"), theme.FontH2, theme.Text, theme.Surface);
            planTitle.Margin = new Padding(0, 0, 0, 4);
            AddRow(planStack, planTitle);
            Label planDesc = MakeCardLabel(L.T("power.planDesc"), theme.FontSmall, theme.Muted, theme.Surface);
            planDesc.MaximumSize = new Size(650, 0);
            planDesc.Margin = new Padding(0, 0, 0, 10);
            AddRow(planStack, planDesc);

            _balanced = new ThemedButton(theme, L.T("power.balanced"), ButtonStyle.Secondary);
            _high = new ThemedButton(theme, L.T("power.high"), ButtonStyle.Secondary);
            _balanced.Height = theme.ControlHeight + 4;
            _high.Height = theme.ControlHeight + 4;
            _balanced.Dock = DockStyle.Fill;
            _high.Dock = DockStyle.Fill;
            _balanced.Click += delegate { SetPlan("balanced"); };
            _high.Click += delegate { SetPlan("high"); };
            TableLayoutPanel choices = MakeRow(_balanced, _high);
            choices.BackColor = theme.Surface;
            choices.Margin = new Padding(0, 0, 0, 4);
            AddRow(planStack, choices);
            planCard.Controls.Add(planStack);
            Add(planCard);

            Card settings = MakeCard();
            TableLayoutPanel stack = new TableLayoutPanel();
            stack.Dock = DockStyle.Top;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.ColumnCount = 1;
            stack.RowCount = 0;
            stack.BackColor = theme.Surface;
            stack.Margin = new Padding(0);

            AddToggle(stack, L.T("power.usb"), L.T("power.usbDesc"), state.UsbSuspend, delegate(bool v) { state.UsbSuspend = v; });
            AddToggle(stack, L.T("power.pcie"), L.T("power.pcieDesc"), state.PcieAspm, delegate(bool v) { state.PcieAspm = v; });
            AddToggle(stack, L.T("power.boost"), L.T("power.boostDesc"), state.CpuBoost, delegate(bool v) { state.CpuBoost = v; });
            AddToggle(stack, L.T("power.cooling"), L.T("power.coolingDesc"), state.ActiveCooling, delegate(bool v) { state.ActiveCooling = v; });
            AddToggle(stack, L.T("power.disk"), L.T("power.diskDesc"), state.DiskNoSleep, delegate(bool v) { state.DiskNoSleep = v; });
            AddToggle(stack, L.T("power.sleep"), L.T("power.sleepDesc"), state.SleepOff, delegate(bool v) { state.SleepOff = v; });
            AddToggle(stack, L.T("power.display"), L.T("power.displayDesc"), state.DisplayOff, delegate(bool v) { state.DisplayOff = v; });

            settings.Controls.Add(stack);
            Add(settings);

            SetPlan(state.PowerPlan);
        }

        public override string NavTitle { get { return L.T("nav.power"); } }
        public override string NavSubtitle { get { return L.T("nav.powerSub"); } }

        private void SetPlan(string plan)
        {
            State.PowerPlan = plan;
            _balanced.Style = plan == "balanced" ? ButtonStyle.Primary : ButtonStyle.Secondary;
            _high.Style = plan == "high" ? ButtonStyle.Primary : ButtonStyle.Secondary;
            Changed();
        }

        private void AddToggle(TableLayoutPanel stack, string title, string desc, bool value, Action<bool> setter)
        {
            ThemedToggle t = new ThemedToggle(T, title, desc);
            t.Checked = value;
            t.CheckedChanged += delegate { setter(t.Checked); Changed(); };
            t.Margin = new Padding(0, 0, 0, 4);
            t.Dock = DockStyle.Top;
            AddRow(stack, t);
        }

        private static void AddRow(TableLayoutPanel panel, Control c)
        {
            c.Margin = new Padding(0, 0, 0, 6);
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(c, 0, panel.RowCount - 1);
        }
    }
}
