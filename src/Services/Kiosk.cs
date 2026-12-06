using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ValineOS.Setup.Services
{
    public sealed class KioskController : IDisposable
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYUP = 0x0105;
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
        private const int VK_TAB = 0x09;
        private const int VK_ESCAPE = 0x1B;
        private const int VK_SPACE = 0x20;
        private const int VK_CONTROL = 0x11;
        private const int VK_MENU = 0x12;
        private const int VK_SHIFT = 0x10;
        private const int VK_LWIN = 0x5B;
        private const int VK_RWIN = 0x5C;
        private const int VK_F4 = 0x73;
        private const int VK_F12 = 0x7B;

        private readonly Form _form;
        private readonly bool _windows11;
        private IntPtr _hook = IntPtr.Zero;
        private NativeMethods.LowLevelKeyboardProc _proc;
        private WinTimer _timer;
        private readonly List<IntPtr> _taskbars = new List<IntPtr>();
        private bool _exitPending;
        private bool _attached;
        private int _tick;
        private bool _disposed;

        public event EventHandler ExitRequested;
        public bool AllowClose { get; set; }

        public KioskController(Form form, bool windows11)
        {
            _form = form;
            _windows11 = windows11;
        }

        public void Attach()
        {
            if (_attached) return;
            _attached = true;
            _form.TopMost = true;
            if (_windows11)
            {
                try
                {
                    int pref = 2;
                    NativeMethods.DwmSetWindowAttribute(_form.Handle, 33, ref pref, sizeof(int));
                }
                catch { }
            }
            HideTaskbar();
            _proc = HookProc;
            _hook = NativeMethods.SetWindowsHookEx(WH_KEYBOARD_LL, _proc, NativeMethods.GetModuleHandle(null), 0);
            _timer = new WinTimer();
            _timer.Interval = 500;
            _timer.Tick += delegate { Enforce(); };
            _timer.Start();
        }

        public void Detach()
        {
            if (!_attached) return;
            _attached = false;
            try { if (_hook != IntPtr.Zero) NativeMethods.UnhookWindowsHookEx(_hook); } catch { }
            _hook = IntPtr.Zero;
            if (_timer != null) { _timer.Stop(); _timer.Dispose(); _timer = null; }
            ShowTaskbar();
        }

        public void ResetExitRequest() { _exitPending = false; }

        private void Enforce()
        {
            if (!_attached || _form.IsDisposed) return;
            try
            {
                if (!_form.Visible) _form.Show();
                if (_form.WindowState == FormWindowState.Minimized) _form.WindowState = FormWindowState.Normal;
                _form.TopMost = true;

                IntPtr fg = NativeMethods.GetForegroundWindow();
                if (fg != IntPtr.Zero)
                {
                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(fg, out pid);
                    if (pid != (uint)Process.GetCurrentProcess().Id && !_form.ContainsFocus)
                        NativeMethods.SetForegroundWindow(_form.Handle);
                }

                _tick++;
                if (_tick % 10 == 0) HideTaskbar();
                else
                {
                    for (int i = 0; i < _taskbars.Count; i++)
                        if (NativeMethods.IsWindowVisible(_taskbars[i])) NativeMethods.ShowWindow(_taskbars[i], SW_HIDE);
                }
            }
            catch { }
        }

        private void HideTaskbar()
        {
            _taskbars.Clear();
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                StringBuilder sb = new StringBuilder(128);
                NativeMethods.GetClassName(hWnd, sb, sb.Capacity);
                string cls = sb.ToString();
                if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd")
                {
                    _taskbars.Add(hWnd);
                    NativeMethods.ShowWindow(hWnd, SW_HIDE);
                }
                return true;
            }, IntPtr.Zero);
        }

        private void ShowTaskbar()
        {
            for (int i = 0; i < _taskbars.Count; i++)
            {
                try { NativeMethods.ShowWindow(_taskbars[i], SW_SHOW); } catch { }
            }
            _taskbars.Clear();
            IntPtr main = NativeMethods.FindWindow("Shell_TrayWnd", null);
            if (main != IntPtr.Zero) NativeMethods.ShowWindow(main, SW_SHOW);
        }

        private IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                try
                {
                    KBDLLHOOKSTRUCT k = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                    bool down = wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN;
                    bool up = wParam == (IntPtr)WM_KEYUP || wParam == (IntPtr)WM_SYSKEYUP;
                    bool ctrl = (NativeMethods.GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
                    bool alt = (NativeMethods.GetAsyncKeyState(VK_MENU) & 0x8000) != 0;
                    bool shift = (NativeMethods.GetAsyncKeyState(VK_SHIFT) & 0x8000) != 0;

                    if (down && ctrl && alt && shift && k.vkCode == VK_F12)
                    {
                        if (!_exitPending)
                        {
                            _exitPending = true;
                            try { _form.BeginInvoke(new MethodInvoker(delegate { OnExitRequested(); })); } catch { }
                        }
                        return (IntPtr)1;
                    }

                    bool block = false;
                    if (k.vkCode == VK_LWIN || k.vkCode == VK_RWIN) block = true;
                    if (alt && (k.vkCode == VK_TAB || k.vkCode == VK_ESCAPE || k.vkCode == VK_F4 || k.vkCode == VK_SPACE)) block = true;
                    if (ctrl && k.vkCode == VK_ESCAPE) block = true;
                    if (ctrl && shift && k.vkCode == VK_ESCAPE) block = true;
                    if (block && (down || up)) return (IntPtr)1;
                }
                catch { }
            }
            return NativeMethods.CallNextHookEx(_hook, nCode, wParam, lParam);
        }

        private void OnExitRequested()
        {
            try { if (ExitRequested != null) ExitRequested(this, EventArgs.Empty); }
            finally { _exitPending = false; }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Detach();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
    }

    internal static class NativeMethods
    {
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    }
}
