using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;

namespace ValineOS.Setup.UI
{
    public sealed class Theme
    {
        public bool IsWindows11;
        public Color Background;
        public Color Surface;
        public Color SurfaceAlt;
        public Color Border;
        public Color BorderStrong;
        public Color Text;
        public Color Muted;
        public Color Accent;
        public Color AccentHover;
        public Color AccentPressed;
        public Color AccentText;
        public Color AccentSoft;
        public Color Success;
        public Color Danger;
        public Color Warning;
        public Color NavHover;
        public Color NavSelected;
        public Color LogBackground;
        public Color LogText;

        public int Radius;
        public int ButtonHeight;
        public int ControlHeight;
        public int PagePadding;
        public int CardPadding;
        public int SidebarWidth;
        public int HeaderHeight;
        public int FooterHeight;

        public Font FontBody;
        public Font FontSmall;
        public Font FontNav;
        public Font FontNavSub;
        public Font FontButton;
        public Font FontH1;
        public Font FontH2;
        public Font FontHero;
        public Font FontMono;

        public static Theme Create(bool windows11) { return Create(windows11, false); }
        public static Theme Create(bool windows11, bool dark)
        {
            Theme t = new Theme();
            t.IsWindows11 = windows11;
            if (dark)
            {
                t.Background = Hex("202020");
                t.Surface = Hex("2B2B2B");
                t.SurfaceAlt = Hex("353535");
                t.Border = Hex("3E3E3E");
                t.BorderStrong = Hex("555555");
                t.Text = Hex("EDEDED");
                t.Muted = Hex("B0B0B0");
                t.Accent = Hex("C99952");
                t.AccentHover = Hex("D6A85F");
                t.AccentPressed = Hex("B07F40");
                t.AccentText = Hex("1A1A1A");
                t.AccentSoft = Hex("4A3B28");
                t.Success = Hex("4EC94E");
                t.Danger = Hex("E05244");
                t.Warning = Hex("E0A040");
                t.NavHover = Hex("333333");
                t.NavSelected = Hex("4A3B28");
                t.LogBackground = Hex("121212");
                t.LogText = Hex("D4D4D4");
                t.Radius = windows11 ? 8 : 2;
                t.ButtonHeight = windows11 ? 36 : 30;
                t.ControlHeight = windows11 ? 38 : 30;
                t.PagePadding = windows11 ? 32 : 24;
                t.CardPadding = windows11 ? 20 : 16;
                t.SidebarWidth = windows11 ? 236 : 220;
                t.HeaderHeight = windows11 ? 64 : 58;
                t.FooterHeight = windows11 ? 72 : 64;
            }
            if (windows11)
            {
                t.Background = Hex("F3F3F3");
                t.Surface = Hex("FFFFFF");
                t.SurfaceAlt = Hex("FAFAFA");
                t.Border = Hex("E3E3E3");
                t.BorderStrong = Hex("C9C9C9");
                t.Text = Hex("1B1B1B");
                t.Muted = Hex("5E5E5E");
                t.Accent = Hex("8A5A28");
                t.AccentHover = Hex("9B6934");
                t.AccentPressed = Hex("744A22");
                t.AccentText = Hex("FFFFFF");
                t.AccentSoft = Hex("F2E7D8");
                t.Success = Hex("0F7B0F");
                t.Danger = Hex("C42B1C");
                t.Warning = Hex("9D5D00");
                t.NavHover = Hex("EAEAEA");
                t.NavSelected = Hex("EADCC8");
                t.LogBackground = Hex("1E1E1E");
                t.LogText = Hex("D4D4D4");
                t.Radius = 8;
                t.ButtonHeight = 36;
                t.ControlHeight = 38;
                t.PagePadding = 32;
                t.CardPadding = 20;
                t.SidebarWidth = 236;
                t.HeaderHeight = 64;
                t.FooterHeight = 72;
            }
            else if (windows11)
            {
                t.Background = Hex("F3F3F3");
                t.Surface = Hex("FFFFFF");
                t.SurfaceAlt = Hex("FAFAFA");
                t.Border = Hex("E3E3E3");
                t.BorderStrong = Hex("C9C9C9");
                t.Text = Hex("1B1B1B");
                t.Muted = Hex("5E5E5E");
                t.Accent = Hex("8A5A28");
                t.AccentHover = Hex("9B6934");
                t.AccentPressed = Hex("744A22");
                t.AccentText = Hex("FFFFFF");
                t.AccentSoft = Hex("F2E7D8");
                t.Success = Hex("0F7B0F");
                t.Danger = Hex("C42B1C");
                t.Warning = Hex("9D5D00");
                t.NavHover = Hex("EAEAEA");
                t.NavSelected = Hex("EADCC8");
                t.LogBackground = Hex("1E1E1E");
                t.LogText = Hex("D4D4D4");
                t.Radius = 8;
                t.ButtonHeight = 36;
                t.ControlHeight = 38;
                t.PagePadding = 32;
                t.CardPadding = 20;
                t.SidebarWidth = 236;
                t.HeaderHeight = 64;
                t.FooterHeight = 72;
            }
            else
            {
                t.Background = Hex("F0F0F0");
                t.Surface = Hex("FFFFFF");
                t.SurfaceAlt = Hex("F7F7F7");
                t.Border = Hex("D1D1D1");
                t.BorderStrong = Hex("B8B8B8");
                t.Text = Hex("000000");
                t.Muted = Hex("6D6D6D");
                t.Accent = Hex("8A5A28");
                t.AccentHover = Hex("9B6934");
                t.AccentPressed = Hex("744A22");
                t.AccentText = Hex("FFFFFF");
                t.AccentSoft = Hex("EFE3D1");
                t.Success = Hex("107C10");
                t.Danger = Hex("C42B1C");
                t.Warning = Hex("9D5D00");
                t.NavHover = Hex("E5E5E5");
                t.NavSelected = Hex("E4D4BC");
                t.LogBackground = Hex("1E1E1E");
                t.LogText = Hex("D4D4D4");
                t.Radius = 2;
                t.ButtonHeight = 30;
                t.ControlHeight = 30;
                t.PagePadding = 24;
                t.CardPadding = 16;
                t.SidebarWidth = 220;
                t.HeaderHeight = 58;
                t.FooterHeight = 64;
            }

            string text = FontExists("Segoe UI Variable Text") ? "Segoe UI Variable Text" : "Segoe UI";
            string display = FontExists("Segoe UI Variable Display") ? "Segoe UI Variable Display" : (FontExists("Segoe UI Semibold") ? "Segoe UI Semibold" : "Segoe UI");
            string mono = FontExists("Cascadia Mono") ? "Cascadia Mono" : "Consolas";

            t.FontBody = new Font(text, windows11 ? 10.5f : 9.5f, FontStyle.Regular, GraphicsUnit.Point);
            t.FontSmall = new Font(text, windows11 ? 9f : 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            t.FontNav = new Font(text, windows11 ? 10.5f : 9.5f, FontStyle.Regular, GraphicsUnit.Point);
            t.FontNavSub = new Font(text, windows11 ? 8.5f : 8f, FontStyle.Regular, GraphicsUnit.Point);
            t.FontButton = new Font(text, windows11 ? 10f : 9f, FontStyle.Regular, GraphicsUnit.Point);
            t.FontH1 = new Font(display, windows11 ? 26f : 22f, FontStyle.Bold, GraphicsUnit.Point);
            t.FontH2 = new Font(display, windows11 ? 15f : 13f, FontStyle.Bold, GraphicsUnit.Point);
            t.FontHero = new Font(display, windows11 ? 30f : 26f, FontStyle.Bold, GraphicsUnit.Point);
            t.FontMono = new Font(mono, windows11 ? 9f : 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            return t;
        }

        private static bool FontExists(string name)
        {
            try
            {
                using (InstalledFontCollection fonts = new InstalledFontCollection())
                {
                    for (int i = 0; i < fonts.Families.Length; i++)
                    {
                        if (string.Equals(fonts.Families[i].Name, name, StringComparison.OrdinalIgnoreCase)) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static Color Hex(string value)
        {
            return Color.FromArgb(
                Convert.ToInt32(value.Substring(0, 2), 16),
                Convert.ToInt32(value.Substring(2, 2), 16),
                Convert.ToInt32(value.Substring(4, 2), 16));
        }
    }

    public static class Assets
    {
        private static readonly Assembly Asm = Assembly.GetExecutingAssembly();
        private static Image _banner;
        private static Image _logoDark;
        private static Image _logoWhite;
        private static Image _icon;

        public static Image Banner { get { if (_banner == null) _banner = Load("valineOS.banner"); return _banner; } }
        public static Image LogoDark { get { if (_logoDark == null) _logoDark = Load("valineOS.logo_dark"); return _logoDark; } }
        public static Image LogoWhite { get { if (_logoWhite == null) _logoWhite = Load("valineOS.logo_white"); return _logoWhite; } }
        public static Image IconImage { get { if (_icon == null) _icon = Load("valineOS.icon"); return _icon; } }

        public static Icon AppIcon()
        {
            try
            {
                using (Stream s = Asm.GetManifestResourceStream("valineOS.app.ico"))
                {
                    if (s != null) return new Icon(s);
                }
            }
            catch { }
            return SystemIcons.Application;
        }

        private static Image Load(string name)
        {
            try
            {
                using (Stream s = Asm.GetManifestResourceStream(name))
                {
                    if (s == null) return null;
                    using (Image img = Image.FromStream(s))
                    {
                        return new Bitmap(img);
                    }
                }
            }
            catch { return null; }
        }
    }
}
