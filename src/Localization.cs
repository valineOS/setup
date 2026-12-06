using System;
using System.Collections.Generic;

namespace ValineOS.Setup
{
    public static class L
    {
        private static string _lang = "en";
        private static readonly Dictionary<string, string> En = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> Ru = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static string Language { get { return _lang; } }
        public static bool IsRussian { get { return _lang == "ru"; } }

        public static void SetLanguage(string lang)
        {
            _lang = string.Equals(lang, "ru", StringComparison.OrdinalIgnoreCase) ? "ru" : "en";
        }

        public static string T(string key)
        {
            string value;
            Dictionary<string, string> d = IsRussian ? Ru : En;
            if (d.TryGetValue(key, out value)) return value;
            if (En.TryGetValue(key, out value)) return value;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        private static void Add(string key, string en, string ru)
        {
            En[key] = en;
            Ru[key] = ru;
        }

        static L()
        {
            Add("app.name", "valineOS Setup", "Настройка valineOS");
            Add("app.short", "valineOS", "valineOS");
            Add("app.tagline", "A clean start for your PC", "Чистый старт для вашего ПК");
            Add("app.osBadge", "Windows {0} style", "Стиль Windows {0}");
            Add("common.back", "Back", "Назад");
            Add("common.next", "Continue", "Продолжить");
            Add("common.install", "Install", "Установить");
            Add("common.finish", "Finish", "Завершить");
            Add("common.restart", "Restart now", "Перезагрузить");
            Add("common.cancel", "Cancel", "Отмена");
            Add("common.yes", "Yes", "Да");
            Add("common.no", "No", "Нет");
            Add("common.on", "On", "Вкл.");
            Add("common.off", "Off", "Выкл.");
            Add("common.enabled", "Enabled", "Включено");
            Add("common.disabled", "Disabled", "Отключено");
            Add("common.unknown", "Unknown", "Неизвестно");
            Add("common.current", "Current", "Сейчас");
            Add("common.recommended", "Recommended", "Рекомендуется");
            Add("common.more", "More...", "Подробнее...");
            Add("common.less", "Less", "Скрыть");
            Add("common.selectAll", "Select all", "Выбрать все");
            Add("common.clear", "Clear", "Снять");
            Add("common.search", "Search", "Поиск");
            Add("common.notAvailable", "Not available", "Недоступно");
            Add("common.checking", "Checking...", "Проверка...");
            Add("common.ready", "Ready", "Готово");
            Add("common.failed", "Failed", "Ошибка");
            Add("common.success", "Done", "Готово");
            Add("common.warning", "Warning", "Внимание");
            Add("common.apply", "Apply changes", "Применить изменения");
            Add("common.busy", "Working...", "Выполняется...");
            Add("common.log", "Log", "Журнал");
            Add("common.command", "Command", "Команда");
            Add("common.none", "Nothing selected", "Ничего не выбрано");
            Add("common.items", "{0} items", "{0} шт.");
            Add("common.rebootRequired", "A restart is required to finish.", "Для завершения требуется перезагрузка.");

            Add("nav.welcome", "Welcome", "Приветствие");
            Add("nav.welcomeSub", "Network and updates", "Сеть и обновления");
            Add("nav.appearance", "Appearance", "Оформление");
            Add("nav.appearanceSub", "Dark Mode", "Тёмная тема");
            Add("nav.compact", "CompactOS", "CompactOS");
            Add("nav.compactSub", "System compression", "Сжатие системы");
            Add("nav.hibernate", "Hibernation", "Гибернация");
            Add("nav.hibernateSub", "Hibernate and Fast Startup", "Гибернация и быстрый запуск");
            Add("nav.svchost", "Services", "Службы");
            Add("nav.svchostSub", "svchost grouping", "Объединение svchost");
            Add("nav.power", "Performance", "Производительность");
            Add("nav.powerSub", "Power settings", "Настройки питания");
            Add("nav.apps", "Apps", "Программы");
            Add("nav.appsSub", "Install with WinGet", "Установка через WinGet");
            Add("nav.review", "Review", "Проверка");
            Add("nav.reviewSub", "Confirm your settings", "Подтверждение настроек");

            Add("welcome.title", "Welcome to valineOS", "Добро пожаловать в valineOS");
            Add("welcome.subtitle", "A few choices and your PC is ready. Everything can be reviewed before it is applied.", "Несколько настроек — и компьютер готов. Все изменения можно проверить перед применением.");
            Add("welcome.network", "Network", "Сеть");
            Add("welcome.ethernetOn", "Ethernet connected", "Ethernet подключён");
            Add("welcome.ethernetOff", "Ethernet is not connected", "Ethernet не подключён");
            Add("welcome.networkName", "Adapter: {0}", "Адаптер: {0}");
            Add("welcome.check", "Check for setup updates", "Проверить обновления настройки");
            Add("welcome.checking", "Searching for setup updates...", "Поиск обновлений настройки...");
            Add("welcome.updatesFound", "Setup update {0} available.", "Доступно обновление настройки {0}.");
            Add("welcome.noUpdates", "Setup is up to date.", "Настройка обновлена.");
            Add("welcome.checkFailed", "Could not check for updates: {0}", "Не удалось проверить обновления: {0}");
            Add("welcome.installUpdates", "Install updates and restart", "Установить обновления и перезагрузить");
            Add("welcome.updateQueued", "Windows updates will be installed when you apply the settings.", "Обновления Windows будут установлены при применении настроек.");
            Add("welcome.infoTitle", "What happens next", "Что будет дальше");
            Add("welcome.info1", "Choose the system tweaks you need.", "Выберите нужные настройки системы.");
            Add("welcome.info2", "Select applications to install with WinGet.", "Выберите программы для установки через WinGet.");
            Add("welcome.info3", "Review every command and registry change.", "Проверьте каждую команду и изменение реестра.");
            Add("welcome.info4", "Apply once. A single UAC prompt is used for the whole session.", "Примените один раз. Один запрос UAC на всю сессию.");
            Add("welcome.appUpdateAvailable", "valineOS Setup {0} is available.", "Доступна версия valineOS Setup {0}.");
            Add("welcome.appUpToDate", "valineOS Setup is up to date.", "Установлена последняя версия valineOS Setup.");
            Add("welcome.downloading", "Downloading app update...", "Загрузка обновления приложения...");
            Add("welcome.installAppUpdate", "Install app update", "Установить обновление");
            Add("welcome.updateStop", "Keep Windows Update stopped", "Оставить обновления Windows остановленными");
            Add("welcome.updateStopDesc", "Stops the Windows Update service after setup. This app starts it temporarily when you install updates here.", "Останавливает службу обновления Windows после настройки. Приложение временно запускает её при установке обновлений здесь.");
            Add("welcome.autoNote", "This window stays on top and cannot be closed until setup is finished.", "Это окно остаётся поверх остальных и не закрывается до завершения настройки.");

            Add("appearance.title", "Appearance", "Оформление");
            Add("appearance.subtitle", "Choose the Windows and app theme. Dark Mode changes both the system and supported applications.", "Выберите тему Windows и приложений. Тёмная тема меняет систему и поддерживаемые приложения.");
            Add("appearance.dark", "Enable Dark Mode", "Включить тёмную тему");
            Add("appearance.darkDesc", "Sets Windows and apps to dark mode. Some apps apply it after the next launch or sign-in.", "Включает тёмную тему Windows и приложений. Некоторые программы применят её после запуска или входа.");
            Add("appearance.current", "Current: {0}", "Сейчас: {0}");
            Add("appearance.note", "This changes the current user (HKCU) theme only. The registry values are listed on the review page.", "Меняется тема только текущего пользователя (HKCU). Значения реестра указаны на странице проверки.");

            Add("compact.title", "CompactOS", "CompactOS");
            Add("compact.subtitle", "Compress Windows system files to free disk space. This can be reverted later.", "Сжать системные файлы Windows, чтобы освободить место. Это можно отменить.");
            Add("compact.enable", "Enable CompactOS", "Включить CompactOS");
            Add("compact.description", "Uses transparent NTFS compression for system binaries. Saves several GB on clean installs at the cost of some CPU overhead.", "Использует прозрачное сжатие NTFS для системных файлов. Экономит несколько ГБ на чистой установке ценой небольшой нагрузки на процессор.");
            Add("compact.current", "Current state: {0}", "Текущее состояние: {0}");
            Add("compact.warning", "CompactOS is not recommended on slow CPUs or very small SSDs where free space is not a concern. The operation can take a long time.", "CompactOS не рекомендуется на слабых процессорах или маленьких SSD, если место не критично. Операция может занять много времени.");

            Add("hib.title", "Hibernation and Fast Startup", "Гибернация и быстрый запуск");
            Add("hib.subtitle", "Control the hibernation file and the Fast Startup boot path.", "Управление файлом гибернации и быстрым запуском.");
            Add("hib.hibernate", "Hibernation", "Гибернация");
            Add("hib.hibernateDesc", "Writes the system state to disk so the PC can resume exactly where it left off.", "Сохраняет состояние системы на диск, чтобы продолжить работу с того же места.");
            Add("hib.fast", "Fast Startup", "Быстрый запуск");
            Add("hib.fastDesc", "Keeps the kernel session on disk for a faster boot. Requires hibernation.", "Сохраняет сеанс ядра на диске для ускорения загрузки. Требует гибернации.");
            Add("hib.fastNeedsHibernate", "Enable hibernation first.", "Сначала включите гибернацию.");
            Add("hib.current", "Hibernate: {0} / Fast Startup: {1}", "Гибернация: {0} / Быстрый запуск: {1}");
            Add("hib.warning", "Fast Startup can cause problems with dual boot, some drivers and firmware updates. Disable it if you experience boot issues.", "Быстрый запуск может мешать двойной загрузке, некоторым драйверам и обновлениям прошивки. Отключите его при проблемах с загрузкой.");

            Add("svc.title", "svchost.exe grouping", "Объединение svchost.exe");
            Add("svc.subtitle", "Reduce the number of service host processes by changing the Windows split threshold.", "Уменьшить число процессов служб, изменив порог разделения Windows.");
            Add("svc.enable", "Reduce svchost.exe process count", "Уменьшить количество процессов svchost.exe");
            Add("svc.description", "Windows normally isolates services into many svchost.exe processes. Grouping them lowers RAM and process overhead, but also lowers fault isolation.", "Windows обычно изолирует службы в отдельных процессах svchost.exe. Объединение снижает расход памяти и число процессов, но уменьшает изоляцию сбоев.");
            Add("svc.current", "Current svchost.exe processes: {0}. Split threshold: {1} KB.", "Сейчас процессов svchost.exe: {0}. Порог разделения: {1} КБ.");
            Add("svc.warning", "Requires a restart. If Windows becomes unstable, restore the original threshold. The original value is backed up first.", "Требуется перезагрузка. При нестабильности Windows восстановите исходный порог. Исходное значение сначала сохраняется в резервной копии.");

            Add("power.title", "Performance and power", "Производительность и питание");
            Add("power.subtitle", "Choose a power plan and the performance behaviours that matter for this PC.", "Выберите схему питания и параметры производительности для этого ПК.");
            Add("power.plan", "Power plan", "Схема питания");
            Add("power.balanced", "Balanced", "Сбалансированная");
            Add("power.high", "High performance", "Высокая производительность");
            Add("power.planDesc", "The plan to activate. High performance keeps the CPU ready at the cost of more power and heat.", "Активируемая схема. Высокая производительность держит процессор готовым ценой большего энергопотребления и нагрева.");
            Add("power.usb", "Disable USB selective suspend", "Отключить выборочную приостановку USB");
            Add("power.usbDesc", "Keeps USB devices awake. Useful for audio interfaces, controllers and some external drives.", "Не даёт USB-устройствам засыпать. Полезно для аудиоинтерфейсов, геймпадов и некоторых внешних дисков.");
            Add("power.pcie", "Disable PCIe power saving (ASPM)", "Отключить энергосбережение PCIe (ASPM)");
            Add("power.pcieDesc", "Can improve stability and latency for NVMe and discrete GPUs, at the cost of idle power.", "Может улучшить стабильность и задержки NVMe и дискретных GPU ценой энергопотребления в простое.");
            Add("power.boost", "Aggressive CPU performance boost", "Агрессивное повышение частоты CPU");
            Add("power.boostDesc", "Lets the processor boost more eagerly. Increases heat and power draw under load.", "Позволяет процессору активнее повышать частоту. Увеличивает нагрев и потребление под нагрузкой.");
            Add("power.cooling", "Active cooling policy", "Активное охлаждение");
            Add("power.coolingDesc", "Favours fan speed over throttling when the CPU gets hot.", "Предпочитает повышение оборотов вентилятора вместо снижения частоты при нагреве.");
            Add("power.disk", "Never sleep hard disks", "Не отключать жёсткие диски");
            Add("power.diskDesc", "Prevents HDD/SSD idle spin-down. Usually desirable on desktops, not on laptops.", "Запрещает отключение дисков в простое. Обычно полезно на ПК, не на ноутбуках.");
            Add("power.sleep", "Never sleep the PC", "Не переводить ПК в сон");
            Add("power.sleepDesc", "Sets the AC sleep timeout to Never.", "Устанавливает переход в сон от сети в значение «Никогда».");
            Add("power.display", "Never turn off the display", "Не отключать экран");
            Add("power.displayDesc", "Sets the AC display timeout to Never.", "Устанавливает отключение экрана от сети в значение «Никогда».");
            Add("power.current", "Active plan: {0}", "Активная схема: {0}");

            Add("apps.title", "Preinstall apps", "Предустановка программ");
            Add("apps.subtitle", "Pick the software and runtimes you want. WinGet handles installation and updates.", "Выберите программы и библиотеки. Установку и обновление выполнит WinGet.");
            Add("apps.searchPlaceholder", "Search apps, runtimes, tools...", "Поиск программ, библиотек, утилит...");
            Add("apps.recommended", "Recommended", "Рекомендуемые");
            Add("apps.all", "All apps", "Все программы");
            Add("apps.selected", "Selected: {0}", "Выбрано: {0}");
            Add("apps.wingetReady", "WinGet is ready.", "WinGet готов.");
            Add("apps.wingetMissing", "WinGet is not installed. It will be downloaded and installed automatically when you apply.", "WinGet не установлен. Он будет автоматически скачан и установлен при применении.");
            Add("apps.noResults", "No matching apps.", "Подходящих программ нет.");
            Add("apps.installing", "Installing {0}...", "Установка {0}...");
            Add("apps.installed", "{0} finished with code {1}.", "{0} завершено с кодом {1}.");
            Add("apps.failed", "{0} failed: {1}", "{0}: ошибка — {1}");
            Add("apps.inputHint", "Type a response for the running command", "Введите ответ для выполняемой команды");
            Add("apps.send", "Send", "Отправить");

            Add("review.title", "Confirm your settings", "Подтвердите настройки");
            Add("review.subtitle", "Check what will be changed. Open “More...” to see the exact commands and registry values.", "Проверьте, что будет изменено. Откройте «Подробнее...», чтобы увидеть точные команды и значения реестра.");
            Add("review.updates", "Windows updates", "Обновления Windows");
            Add("review.tweaks", "System tweaks", "Настройки системы");
            Add("review.apps", "Applications", "Программы");
            Add("review.startup", "Setup continuity", "Продолжение настройки");
            Add("review.noUpdates", "No updates selected.", "Обновления не выбраны.");
            Add("review.updatesSelected", "Search, download and install Windows updates, then restart.", "Найти, скачать и установить обновления Windows, затем перезагрузить.");
            Add("review.noTweaks", "No system tweaks selected.", "Настройки системы не выбраны.");
            Add("review.noApps", "No apps selected.", "Программы не выбраны.");
            Add("review.startupDesc", "Create a temporary logon task so valineOS Setup returns after a restart, then remove it when setup finishes.", "Создать временное задание входа, чтобы «Настройка valineOS» вернулась после перезагрузки, и удалить его после завершения.");
            Add("review.backup", "Before changing anything, the current registry values and power scheme are exported to {0}.", "Перед изменениями текущие значения реестра и схема питания экспортируются в {0}.");
            Add("review.log", "Installation log", "Журнал установки");
            Add("review.apply", "Install everything", "Установить всё");
            Add("review.applying", "Applying changes. Do not close the window.", "Применение изменений. Не закрывайте окно.");
            Add("review.done", "Setup is complete.", "Настройка завершена.");
            Add("review.doneReboot", "Setup is complete. Restart to finish.", "Настройка завершена. Перезагрузите компьютер.");
            Add("review.failedCount", "{0} action(s) failed. See the log.", "Не удалось выполнить действий: {0}. См. журнал.");
            Add("review.restartCountdown", "Restarting in {0} seconds...", "Перезагрузка через {0} сек...");
            Add("review.cancelRestart", "Cancel restart", "Отменить перезагрузку");
            Add("review.restartPrompt", "Windows updates need a restart. Restart now?", "Для обновлений Windows требуется перезагрузка. Перезагрузить сейчас?");
            Add("review.restartTitle", "Restart required", "Требуется перезагрузка");
            Add("review.finish", "Finish and close", "Завершить и закрыть");
            Add("review.inputHint", "Type input for the running command", "Ввод для выполняемой команды");
            Add("review.send", "Send", "Отправить");
            Add("review.tweaksHeader", "Selected tweaks", "Выбранные настройки");
            Add("review.appsHeader", "Selected apps", "Выбранные программы");

            Add("exit.title", "Exit setup?", "Выйти из настройки?");
            Add("exit.text", "This will restore the taskbar and close valineOS Setup. Changes already applied are kept.", "Панель задач будет восстановлена, а «Настройка valineOS» закроется. Уже применённые изменения сохранятся.");
            Add("exit.confirm", "Exit", "Выйти");
            Add("admin.required", "valineOS Setup must run as administrator.", "«Настройка valineOS» должна запускаться от имени администратора.");

            Add("detail.compactOn", "compact.exe /CompactOS:always", "compact.exe /CompactOS:always");
            Add("detail.compactOff", "compact.exe /CompactOS:never", "compact.exe /CompactOS:never");
            Add("detail.hibOn", "powercfg.exe /hibernate on", "powercfg.exe /hibernate on");
            Add("detail.hibOff", "powercfg.exe /hibernate off", "powercfg.exe /hibernate off");
            Add("detail.fastOn", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v HiberbootEnabled /t REG_DWORD /d 1 /f", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v HiberbootEnabled /t REG_DWORD /d 1 /f");
            Add("detail.fastOff", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v HiberbootEnabled /t REG_DWORD /d 0 /f", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v HiberbootEnabled /t REG_DWORD /d 0 /f");
            Add("detail.svcOn", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\" /v SvcHostSplitThresholdInKB /t REG_DWORD /d 4294967295 /f", "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\" /v SvcHostSplitThresholdInKB /t REG_DWORD /d 4294967295 /f");
            Add("detail.powerPlan", "powercfg.exe /setactive {0}", "powercfg.exe /setactive {0}");
            Add("detail.powerSet", "powercfg.exe /setacvalueindex {0} {1} {2} {3}", "powercfg.exe /setacvalueindex {0} {1} {2} {3}");
            Add("detail.powerChange", "powercfg.exe /change {0} {1}", "powercfg.exe /change {0} {1}");
            Add("detail.winget", "winget install --id {0} --exact --silent --accept-package-agreements --accept-source-agreements", "winget install --id {0} --exact --silent --accept-package-agreements --accept-source-agreements");
            Add("detail.wingetBootstrap", "Download and install the latest Microsoft.DesktopAppInstaller MSIX bundle and its VCLibs/UI.Xaml dependencies.", "Скачать и установить последний пакет Microsoft.DesktopAppInstaller MSIX и зависимости VCLibs/UI.Xaml.");
            Add("detail.update", "Microsoft.Update.Session: search IsInstalled=0 and IsHidden=0 and Type='Software', download, install; shutdown.exe /r /t 15", "Microsoft.Update.Session: поиск IsInstalled=0 and IsHidden=0 and Type='Software', скачивание, установка; shutdown.exe /r /t 15");
            Add("detail.updateStop", "sc.exe stop wuauserv; sc.exe config wuauserv start= demand; sc.exe stop UsoSvc; sc.exe config UsoSvc start= demand", "sc.exe stop wuauserv; sc.exe config wuauserv start= demand; sc.exe stop UsoSvc; sc.exe config UsoSvc start= demand");
            Add("detail.autostart", "schtasks.exe /Create /SC ONLOGON /RL HIGHEST /TN \"valineOS Setup\" /TR \"\\\"{0}\\\" --resume\" /F", "schtasks.exe /Create /SC ONLOGON /RL HIGHEST /TN \"valineOS Setup\" /TR \"\\\"{0}\\\" --resume\" /F");
        }
    }
}
