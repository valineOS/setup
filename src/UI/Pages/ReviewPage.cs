using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValineOS.Setup.Services;

namespace ValineOS.Setup.UI.Pages
{
    public sealed class ReviewPage : PageBase
    {
        private readonly LogView _log;
        private readonly ThemedProgressBar _progress;
        private readonly TextBox _input;
        private readonly ThemedButton _send;
        private Process _current;
        private bool _busy;
        private bool _finished;
        private bool _reboot;
        private int _failures;

        public event EventHandler BusyChanged;
        public event EventHandler PrimaryStateChanged;
        public event EventHandler FinishRequested;
        public event EventHandler RestartRequested;

        public ReviewPage(Theme theme, SetupState state, SystemProbe probe)
            : base(theme, state, probe)
        {
            Initialize(L.T("review.title"), L.T("review.subtitle"));

            AddSpoiler(L.T("review.tweaks"), TweakStatus(), TweakDetails());
            AddSpoiler(L.T("review.apps"), AppsStatus(), AppsDetails());
            AddSpoiler(L.T("review.startup"), L.T("review.startupDesc"), StartupDetails());

            Label backup = MakeLabel(L.F("review.backup", Path.Combine(SetupState.DataDir, "backup")), theme.FontSmall, theme.Muted);
            backup.Margin = new Padding(2, 0, 0, 12);
            Add(backup);

            _progress = new ThemedProgressBar(theme);
            _progress.Visible = false;
            _progress.Marquee = false;
            Add(_progress);

            Card logCard = MakeCard();
            logCard.Padding = new Padding(0);
            TableLayoutPanel logStack = new TableLayoutPanel();
            logStack.Dock = DockStyle.Top;
            logStack.AutoSize = true;
            logStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            logStack.ColumnCount = 1;
            logStack.RowCount = 3;
            logStack.BackColor = theme.Surface;
            logStack.Margin = new Padding(0);
            logStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            logStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 230f));
            logStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label logTitle = MakeCardLabel(L.T("review.log"), theme.FontH2, theme.Text, theme.Surface);
            logTitle.Margin = new Padding(14, 12, 14, 8);
            logStack.Controls.Add(logTitle, 0, 0);

            _log = new LogView(theme);
            _log.Dock = DockStyle.Fill;
            logStack.Controls.Add(_log, 0, 1);

            TableLayoutPanel inputRow = new TableLayoutPanel();
            inputRow.Dock = DockStyle.Top;
            inputRow.AutoSize = true;
            inputRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            inputRow.ColumnCount = 2;
            inputRow.RowCount = 1;
            inputRow.BackColor = theme.Surface;
            inputRow.Margin = new Padding(0);
            inputRow.Padding = new Padding(10);
            inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96f));

            _input = new TextBox();
            _input.BorderStyle = BorderStyle.FixedSingle;
            _input.Font = theme.FontBody;
            _input.BackColor = theme.Surface;
            _input.ForeColor = theme.Text;
            _input.Dock = DockStyle.Fill;
            _input.Enabled = false;
            _input.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { SendInput(); e.SuppressKeyPress = true; }
            };
            _send = new ThemedButton(theme, L.T("review.send"), ButtonStyle.Secondary);
            _send.Height = theme.ControlHeight;
            _send.Dock = DockStyle.Fill;
            _send.Enabled = false;
            _send.Click += delegate { SendInput(); };
            inputRow.Controls.Add(_input, 0, 0);
            inputRow.Controls.Add(_send, 1, 0);
            logStack.Controls.Add(inputRow, 0, 2);

            logCard.Controls.Add(logStack);
            Add(logCard);
        }

        public override string NavTitle { get { return L.T("nav.review"); } }
        public override string NavSubtitle { get { return L.T("nav.reviewSub"); } }

        public bool IsBusy { get { return _busy; } }
        public bool IsFinished { get { return _finished; } }

        public string PrimaryText
        {
            get
            {
                if (_busy) return L.T("common.busy");
                if (_finished) return _reboot ? L.T("common.restart") : L.T("review.finish");
                return L.T("review.apply");
            }
        }

        public void PrimaryAction()
        {
            if (_busy) return;
            if (_finished)
            {
                if (_reboot)
                {
                    if (RestartRequested != null) RestartRequested(this, EventArgs.Empty);
                }
                else
                {
                    if (FinishRequested != null) FinishRequested(this, EventArgs.Empty);
                }
                return;
            }
            StartApply();
        }

        private void AddSpoiler(string title, string status, string details)
        {
            SpoilerCard card = new SpoilerCard(T, title, status, details);
            card.Margin = new Padding(0, 0, 0, 12);
            Add(card);
        }

        private string AppsStatus()
        {
            if (State.SelectedApps.Count == 0) return L.T("review.noApps");
            List<string> names = new List<string>();
            foreach (string id in State.SelectedApps)
            {
                AppItem item = AppCatalog.Find(id);
                if (item != null) names.Add(item.Name);
            }
            names.Sort(StringComparer.CurrentCultureIgnoreCase);
            return L.F("common.items", names.Count) + ": " + string.Join(", ", names.ToArray());
        }

        private string AppsDetails()
        {
            StringBuilder sb = new StringBuilder();
            if (Probe.WingetPath.Length == 0) sb.AppendLine(L.T("detail.wingetBootstrap"));
            foreach (string id in State.SelectedApps)
            {
                AppItem item = AppCatalog.Find(id);
                if (item == null) continue;
                if (item.IsCustom) sb.AppendLine(item.CustomUrl + " " + item.CustomArgs);
                else sb.AppendLine(L.F("detail.winget", id));
            }
            if (sb.Length == 0) sb.Append(L.T("review.noApps"));
            return sb.ToString().Trim();
        }

        private string TweakStatus()
        {
            List<string> items = new List<string>();
            if (State.DarkMode != Probe.DarkMode) items.Add(L.T("appearance.dark") + ": " + (State.DarkMode ? L.T("common.on") : L.T("common.off")));
            if (State.WindowsUpdateStopped) items.Add(L.T("welcome.updateStop"));
            if (State.CompactOs != Probe.CompactOsIsOn) items.Add("CompactOS: " + (State.CompactOs ? L.T("common.on") : L.T("common.off")));
            if (State.Hibernate != Probe.HibernateEnabled) items.Add(L.T("hib.hibernate") + ": " + (State.Hibernate ? L.T("common.on") : L.T("common.off")));
            if (State.FastStartup != Probe.FastStartupEnabled) items.Add(L.T("hib.fast") + ": " + (State.FastStartup ? L.T("common.on") : L.T("common.off")));
            if (State.SvchostGroup != Probe.SvchostGrouped) items.Add(L.T("svc.enable") + ": " + (State.SvchostGroup ? L.T("common.on") : L.T("common.off")));
            string plan = SystemActions.PlanGuid(State.PowerPlan);
            if (!string.Equals(plan, Probe.ActivePowerPlanGuid, StringComparison.OrdinalIgnoreCase))
                items.Add(L.T("power.plan") + ": " + (State.PowerPlan == "high" ? L.T("power.high") : L.T("power.balanced")));
            if (State.UsbSuspend) items.Add(L.T("power.usb"));
            if (State.PcieAspm) items.Add(L.T("power.pcie"));
            if (State.CpuBoost) items.Add(L.T("power.boost"));
            if (State.ActiveCooling) items.Add(L.T("power.cooling"));
            if (State.DiskNoSleep) items.Add(L.T("power.disk"));
            if (State.SleepOff) items.Add(L.T("power.sleep"));
            if (State.DisplayOff) items.Add(L.T("power.display"));
            return items.Count == 0 ? L.T("review.noTweaks") : string.Join(" · ", items.ToArray());
        }

        private string TweakDetails()
        {
            StringBuilder sb = new StringBuilder();
            if (State.DarkMode != Probe.DarkMode)
            {
                string v = State.DarkMode ? "0" : "1";
                string key = "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize";
                sb.AppendLine("reg add \"" + key + "\" /v AppsUseLightTheme /t REG_DWORD /d " + v + " /f");
                sb.AppendLine("reg add \"" + key + "\" /v SystemUsesLightTheme /t REG_DWORD /d " + v + " /f");
            }
            if (State.WindowsUpdateStopped) sb.AppendLine(L.T("detail.updateStop"));
            if (State.CompactOs != Probe.CompactOsIsOn)
                sb.AppendLine(State.CompactOs ? L.T("detail.compactOn") : L.T("detail.compactOff"));
            if (State.Hibernate != Probe.HibernateEnabled)
                sb.AppendLine(State.Hibernate ? L.T("detail.hibOn") : L.T("detail.hibOff"));
            if (State.FastStartup != Probe.FastStartupEnabled)
                sb.AppendLine(State.FastStartup ? L.T("detail.fastOn") : L.T("detail.fastOff"));
            if (State.SvchostGroup != Probe.SvchostGrouped)
                sb.AppendLine(L.T("detail.svcOn"));

            string plan = SystemActions.PlanGuid(State.PowerPlan);
            if (!string.Equals(plan, Probe.ActivePowerPlanGuid, StringComparison.OrdinalIgnoreCase))
                sb.AppendLine(L.F("detail.powerPlan", plan));
            if (State.UsbSuspend) sb.AppendLine(L.F("detail.powerSet", plan, "2a737441-1930-4402-8d77-b2bebba308a3", "48e6b7a6-50f5-4782-a5d4-53bb8f07e226", "0"));
            if (State.PcieAspm) sb.AppendLine(L.F("detail.powerSet", plan, "501a4d13-42af-4429-9fd1-a8218c268e20", "ee12f906-d277-404b-b6da-e5fa1a576df5", "0"));
            if (State.CpuBoost) sb.AppendLine(L.F("detail.powerSet", plan, "54533251-82be-4824-96c1-47b60b740d00", "be337238-0d82-4146-a960-4f3749d470c7", "2"));
            if (State.ActiveCooling) sb.AppendLine(L.F("detail.powerSet", plan, "54533251-82be-4824-96c1-47b60b740d00", "94d3a615-a899-4ac5-ae2b-e4d8f634367f", "1"));
            if (State.DiskNoSleep) sb.AppendLine(L.F("detail.powerSet", plan, "0012ee47-9041-4b5d-9b77-535fba8b1442", "6738e2c4-e8a5-4a42-b16a-e040e769756e", "0"));
            if (State.SleepOff) sb.AppendLine(L.F("detail.powerChange", "standby-timeout-ac", "0"));
            if (State.DisplayOff) sb.AppendLine(L.F("detail.powerChange", "monitor-timeout-ac", "0"));
            if (sb.Length == 0) sb.Append(L.T("review.noTweaks"));
            return sb.ToString().Trim();
        }

        private string StartupDetails()
        {
            string exe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "valineOS.Setup.exe");
            return L.F("detail.autostart", exe);
        }

        private async void StartApply()
        {
            _busy = true;
            _failures = 0;
            _reboot = false;
            _finished = false;
            RaiseBusy();
            RaisePrimary();
            _progress.Visible = true;
            _progress.Marquee = true;
            _log.Clear();
            ScrollToBottom();
            Log(L.T("review.applying"), T.Text);

            try
            {
                await Task.Run(delegate { RegistryBackup.CreateBackup(LogSafe); });

                if (State.FastStartup != Probe.FastStartupEnabled)
                    await Step("Fast Startup", delegate { return SystemActions.SetFastStartup(State.FastStartup, LogSafe); });

                if (State.Hibernate != Probe.HibernateEnabled)
                    await Step("Hibernation", delegate { return SystemActions.SetHibernate(State.Hibernate, LogSafe); });

                if (State.SvchostGroup != Probe.SvchostGrouped)
                {
                    bool ok = await Step("svchost", delegate { return SystemActions.SetSvchostGroup(State.SvchostGroup, Probe.SvchostThreshold, LogSafe); });
                    if (ok) _reboot = true;
                }

                if (PowerNeeded())
                    await Step("Power", delegate { return SystemActions.ApplyPower(State, LogSafe); });

                if (State.DarkMode != Probe.DarkMode)
                    await Step("Dark Mode", delegate { return SystemActions.ApplyDarkMode(State.DarkMode, LogSafe); });

                if (await Step("Setup continuity", delegate { return Persistence.Enable(LogSafe); }))
                {
                    // The task is removed on Finish; it survives a reboot until then.
                }

                await InstallApps();
                if (State.WindowsUpdateStopped)
                    await Step("Windows Update service", delegate { return SystemActions.StopWindowsUpdate(LogSafe); });

                if (State.CompactOs != Probe.CompactOsIsOn)
                    await Step("CompactOS (last)", delegate { return SystemActions.SetCompactOs(State.CompactOs, LogSafe); });

                _progress.Marquee = false;
                _progress.Value = 100;
                Log("", T.Text);
                if (_failures > 0) Log(L.F("review.failedCount", _failures), T.Danger);
                else Log(L.T(_reboot ? "review.doneReboot" : "review.done"), T.Success);
                _finished = true;
            }
            catch (Exception ex)
            {
                _failures++;
                Log("FATAL: " + ex.Message, T.Danger);
                _finished = true;
            }
            finally
            {
                _busy = false;
                _progress.Marquee = false;
                RaiseBusy();
                RaisePrimary();
            }
        }

        private bool PowerNeeded()
        {
            string plan = SystemActions.PlanGuid(State.PowerPlan);
            if (!string.Equals(plan, Probe.ActivePowerPlanGuid, StringComparison.OrdinalIgnoreCase)) return true;
            return State.UsbSuspend || State.PcieAspm || State.CpuBoost || State.ActiveCooling ||
                   State.DiskNoSleep || State.SleepOff || State.DisplayOff;
        }

        private async Task<bool> Step(string title, Func<bool> action)
        {
            Log("=== " + title + " ===", T.Accent);
            bool ok = await Task.Run(action);
            if (!ok) _failures++;
            return ok;
        }

        private async Task InstallApps()
        {
            if (State.SelectedApps.Count == 0) return;
            List<AppItem> apps = new List<AppItem>();
            HashSet<string> set = new HashSet<string>(State.SelectedApps);
            foreach (string id in State.SelectedApps)
            {
                AppItem item = AppCatalog.Find(id);
                if (item != null) apps.Add(item);
            }
            // add dependencies
            foreach (AppItem a in new List<AppItem>(apps))
            {
                if (!string.IsNullOrEmpty(a.CustomRequires) && !set.Contains(a.CustomRequires))
                {
                    AppItem dep = AppCatalog.Find(a.CustomRequires);
                    if (dep != null && !set.Contains(dep.Id)) { apps.Add(dep); set.Add(dep.Id); Log("Auto-adding dependency: " + dep.Name, T.Muted); }
                }
            }
            apps.Sort(delegate(AppItem a, AppItem b)
            {
                if (a.IsCustom && a.CustomRequires != null && b.Id == a.CustomRequires) return 1;
                if (b.IsCustom && b.CustomRequires != null && a.Id == b.CustomRequires) return -1;
                return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
            });

            string winget = null;
            foreach (AppItem app in apps) if (!app.IsCustom) { winget = await Task.Run(delegate { return WingetService.Ensure(LogSafe); }); break; }
            if (apps.Exists(a => !a.IsCustom) && string.IsNullOrEmpty(winget))
            {
                _failures++;
                Log("WinGet is not available; some apps were skipped.", T.Danger);
            }

            foreach (AppItem app in apps)
            {
                Log("=== " + app.Name + " ===", T.Accent);
                try
                {
                    if (app.IsCustom) await InstallCustom(app);
                    else
                    {
                        int code = await Task.Run(delegate
                        {
                            return WingetService.Install(winget, app, LogSafe, delegate(Process p)
                            {
                                try { BeginInvoke(new MethodInvoker(delegate { _current = p; UpdateInput(); })); } catch { }
                            });
                        });
                        _current = null;
                        UpdateInput();
                        if (code != 0) { _failures++; Log(L.F("apps.installed", app.Name, code), T.Warning); }
                    }
                }
                catch (Exception ex)
                {
                    _current = null;
                    UpdateInput();
                    _failures++;
                    Log(L.F("apps.failed", app.Name, ex.Message), T.Danger);
                }
            }
        }

        private async Task InstallCustom(AppItem app)
        {
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
            string dir = Path.Combine(SetupState.DataDir, "downloads");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, Path.GetFileName(new Uri(app.CustomUrl).AbsolutePath));
            if (!File.Exists(file) || new FileInfo(file).Length == 0)
            {
                Log("Downloading " + app.CustomUrl, T.Muted);
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    wc.Headers["User-Agent"] = "valineOS-setup";
                    await Task.Run(delegate { wc.DownloadFile(app.CustomUrl, file); });
                }
            }
            Log("Running: " + file + " " + app.CustomArgs, T.Muted);
            await Task.Run(delegate
            {
                using (Process p = Cmd.Start(file, app.CustomArgs, LogSafe, LogSafe))
                {
                    try { BeginInvoke(new MethodInvoker(delegate { _current = p; UpdateInput(); })); } catch { }
                    p.WaitForExit();
                    _current = null;
                    if (p.ExitCode != 0) { _failures++; Log(app.Name + " exited with code " + p.ExitCode, T.Warning); }
                    try { BeginInvoke(new MethodInvoker(delegate { UpdateInput(); })); } catch { }
                }
            });
        }

        private void SendInput()
        {
            if (_current == null) return;
            try
            {
                _current.StandardInput.WriteLine(_input.Text);
                _current.StandardInput.Flush();
                Log("> " + _input.Text, T.Muted);
                _input.Clear();
            }
            catch (Exception ex)
            {
                Log("Input failed: " + ex.Message, T.Danger);
            }
        }

        private void UpdateInput()
        {
            bool active = _current != null;
            _input.Enabled = active;
            _send.Enabled = active;
            if (!active) _input.Clear();
        }

        private void Log(string text, Color color)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new MethodInvoker(delegate { Log(text, color); })); } catch { }
                return;
            }
            if (_log != null) _log.Append(text, color);
        }

        private void LogSafe(string text)
        {
            Log(text, Color.Empty);
        }

        private void RaiseBusy()
        {
            if (BusyChanged != null) BusyChanged(this, EventArgs.Empty);
        }

        private void RaisePrimary()
        {
            if (PrimaryStateChanged != null) PrimaryStateChanged(this, EventArgs.Empty);
        }
    }
}
