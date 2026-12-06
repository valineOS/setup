using System;
using System.Collections.Generic;

namespace ValineOS.Setup.Services
{
    public sealed class AppItem
    {
        public string Id;
        public string NameEn;
        public string NameRu;
        public string DescriptionEn;
        public string DescriptionRu;
        public bool Recommended;
        public bool Sponsor;
        public bool IsCustom;
        public string CustomUrl;
        public string CustomArgs;
        public string CustomRequires;

        public string Name { get { return L.IsRussian ? NameRu : NameEn; } }
        public string Description { get { return L.IsRussian ? DescriptionRu : DescriptionEn; } }
    }

    public static class AppCatalog
    {
        private static readonly List<AppItem> _items = Build();

        public static List<AppItem> Items { get { return _items; } }

        public static AppItem Find(string id)
        {
            for (int i = 0; i < _items.Count; i++) if (_items[i].Id == id) return _items[i];
            return null;
        }

        private static List<AppItem> Build()
        {
            List<AppItem> list = new List<AppItem>();
            Add(list, "Microsoft.DotNet.DesktopRuntime.8", ".NET Desktop Runtime 8", ".NET Desktop Runtime 8",
                "Runs desktop apps built for .NET 8.", "Среда выполнения .NET 8 для настольных приложений.", true);
            Add(list, "Microsoft.DotNet.DesktopRuntime.10", ".NET Desktop Runtime 10", ".NET Desktop Runtime 10",
                "Current LTS desktop runtime for .NET apps.", "Текущая LTS-среда выполнения .NET для настольных приложений.", true);
            Add(list, "Microsoft.DotNet.AspNetCore.8", "ASP.NET Core Runtime 8", "ASP.NET Core Runtime 8",
                "Runtime for ASP.NET Core and self-hosted web apps.", "Среда выполнения ASP.NET Core и веб-приложений.", true);
            Add(list, "Microsoft.VCRedist.2015+.x64", "Visual C++ 2015-2022 (x64)", "Visual C++ 2015-2022 (x64)",
                "Required by many games and native applications.", "Нужен для многих игр и нативных программ.", true);
            Add(list, "Microsoft.VCRedist.2015+.x86", "Visual C++ 2015-2022 (x86)", "Visual C++ 2015-2022 (x86)",
                "32-bit runtime used by older apps and launchers.", "32-битная среда для старых программ и лаунчеров.", true);
            Add(list, "Microsoft.EdgeWebView2Runtime", "WebView2 Runtime", "WebView2 Runtime",
                "Chromium engine used by modern desktop apps.", "Движок Chromium для современных настольных приложений.", true);
            Add(list, "EclipseAdoptium.Temurin.21.JRE", "Java 21 (JRE)", "Java 21 (JRE)",
                "Java runtime for Minecraft, IDE tools and business apps.", "Java для Minecraft, IDE и бизнес-приложений.", false);
            Add(list, "7zip.7zip", "7-Zip", "7-Zip",
                "Fast archive manager with broad format support.", "Быстрый архиватор с поддержкой многих форматов.", true);

            Add(list, "Google.Chrome", "Google Chrome", "Google Chrome",
                "Chromium browser with Google services.", "Браузер Chromium с сервисами Google.", false);
            Add(list, "Mozilla.Firefox", "Mozilla Firefox", "Mozilla Firefox",
                "Independent open-source browser.", "Независимый браузер с открытым кодом.", false);
            Add(list, "Notepad++.Notepad++", "Notepad++", "Notepad++",
                "Lightweight text and code editor.", "Лёгкий текстовый редактор и редактор кода.", false);
            Add(list, "Microsoft.PowerToys", "Microsoft PowerToys", "Microsoft PowerToys",
                "Utilities for window management, launchers and input.", "Утилиты для окон, запуска и ввода.", false);
            Add(list, "Microsoft.WindowsTerminal", "Windows Terminal", "Windows Terminal",
                "Modern terminal host for PowerShell and shells.", "Современный терминал для PowerShell и оболочек.", false);
            Add(list, "Microsoft.PowerShell", "PowerShell 7", "PowerShell 7",
                "Cross-platform PowerShell for automation.", "Кроссплатформенный PowerShell для автоматизации.", false);
            Add(list, "VideoLAN.VLC", "VLC media player", "VLC media player",
                "Plays almost every audio and video format.", "Проигрывает почти все аудио- и видеоформаты.", false);
            Add(list, "OBSProject.OBSStudio", "OBS Studio", "OBS Studio",
                "Recording and live streaming studio.", "Студия записи и трансляций.", false);
            Add(list, "Spotify.Spotify", "Spotify", "Spotify",
                "Music and podcast streaming client.", "Клиент музыки и подкастов.", false);
            Add(list, "Telegram.TelegramDesktop", "Telegram Desktop", "Telegram Desktop",
                "Desktop messenger.", "Мессенджер для компьютера.", false);
            Add(list, "Discord.Discord", "Discord", "Discord",
                "Voice, video and community chat.", "Голосовой и текстовый чат для сообществ.", false);
            Add(list, "Git.Git", "Git", "Git",
                "Distributed version control.", "Распределённая система контроля версий.", false);
            Add(list, "Microsoft.VisualStudioCode", "Visual Studio Code", "Visual Studio Code",
                "Code editor with extensions.", "Редактор кода с расширениями.", false);
            Add(list, "OpenJS.NodeJS.LTS", "Node.js LTS", "Node.js LTS",
                "JavaScript runtime for web and CLI tools.", "Среда выполнения JavaScript для веба и CLI.", false);
            Add(list, "Python.Python.3.13", "Python 3.13", "Python 3.13",
                "Python interpreter and standard library.", "Интерпретатор Python и стандартная библиотека.", false);
            Add(list, "Rustlang.Rustup", "Rust toolchain", "Инструменты Rust",
                "Rust compiler and Cargo package manager.", "Компилятор Rust и менеджер пакетов Cargo.", false);
            Add(list, "GoLang.Go", "Go", "Go",
                "Go compiler and tooling.", "Компилятор и инструменты Go.", false);
            Add(list, "LibreOffice.LibreOffice", "LibreOffice", "LibreOffice",
                "Free office suite: documents, sheets and slides.", "Бесплатный офис: документы, таблицы, презентации.", false);
            Add(list, "qBittorrent.qBittorrent", "qBittorrent", "qBittorrent",
                "Open-source BitTorrent client.", "Открытый BitTorrent-клиент.", false);
            Add(list, "Valve.Steam", "Steam", "Steam",
                "Game store and library client.", "Магазин и библиотека игр.", false);
            Add(list, "ShareX.ShareX", "ShareX", "ShareX",
                "Screenshots, recording and file sharing.", "Скриншоты, запись экрана и отправка файлов.", false);
            Add(list, "Rufus.Rufus", "Rufus", "Rufus",
                "Bootable USB creation tool.", "Создание загрузочных USB-накопителей.", false);
            Add(list, "WinMerge.WinMerge", "WinMerge", "WinMerge",
                "Compare files and folders visually.", "Визуальное сравнение файлов и папок.", false);
            Add(list, "PuTTY.PuTTY", "PuTTY", "PuTTY",
                "SSH and Telnet client.", "Клиент SSH и Telnet.", false);
            Add(list, "WireGuard.WireGuard", "WireGuard", "WireGuard",
                "Fast modern VPN client.", "Быстрый современный VPN-клиент.", false);
            Add(list, "KDE.KDEConnect", "KDE Connect", "KDE Connect",
                "Connect the PC to a phone for notifications and files.", "Связь ПК с телефоном: уведомления и файлы.", false);
            AddCustom(list, "custom.bbruntime", "bbruntime", "bbruntime",
                "Required runtime for 10tweaker and FlaxyIDE.", "Требуемая среда для 10tweaker и FlaxyIDE.", false, false,
                "https://github.com/timinside/bbruntime/releases/latest/download/bbruntimeSetupOffline.exe", "/silent", null);
            AddCustom(list, "custom.xtweaker", "10tweaker (XTweaker) — Sponsor", "10tweaker (XTweaker) — Спонсор",
                "Windows tweaks utility by timinside.", "Утилита настроек Windows от timinside.", false, true,
                "https://github.com/timinside/10tweaker/releases/latest/download/XTweakerSetup.exe", "/silent", "custom.bbruntime");
            AddCustom(list, "custom.flaxyide", "FlaxyIDE (BDN) — Sponsor", "FlaxyIDE (BDN) — Спонсор",
                "FlaxyIDE by timinside (requires BB Runtime).", "FlaxyIDE от timinside (нужен BB Runtime).", false, true,
                "https://github.com/timinside/FlaxyIDE/releases/latest/download/FlaxyIDESetup.exe", "/silent", "custom.bbruntime");
            return list;
        }

        private static void Add(List<AppItem> list, string id, string en, string ru, string descEn, string descRu, bool recommended)
        {
            AddCustom(list, id, en, ru, descEn, descRu, recommended, false, null, null, null);
        }

        private static void AddCustom(List<AppItem> list, string id, string en, string ru, string descEn, string descRu, bool recommended, bool sponsor, string url, string args, string requires)
        {
            AppItem a = new AppItem();
            a.Id = id;
            a.NameEn = en;
            a.NameRu = ru;
            a.DescriptionEn = descEn;
            a.DescriptionRu = descRu;
            a.Recommended = recommended;
            a.Sponsor = sponsor;
            a.IsCustom = url != null;
            a.CustomUrl = url;
            a.CustomArgs = args;
            a.CustomRequires = requires;
            list.Add(a);
        }
    }
}
