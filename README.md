# valineOS Setup

Windows 10/11 step-by-step setup wizard (WinForms, .NET Framework 4.8). Ships as a single EXE.

## Build

```powershell
.\build.ps1          # production (requires administrator manifest)
.\build.ps1 -Dev     # asInvoker for UI testing
```

Output: `dist\valineOS.Setup.exe`.

## Run flags

- `--dev` disable kiosk/close guards
- `--smoke` render and exit quickly
- `--probe` write `%TEMP%\valineos-probe.txt`
- `--ready` / `--resume` start at review step
- `--lang en|ru`

## Deployment (shell replacement)

Run `valineOS.Setup.exe` with **no arguments** (as admin) to prepare: copies to `C:\valineOS\valineOS.Setup.exe`, sets Winlogon shell with `--ready`, writes `C:\valineOS\restore-shell.cmd`, kills Explorer, reboots. On finish/restart the app restores Explorer. `prepare.bat` is optional.

Notes:
- Manifest requires administrator (UAC prompt possible at logon).
- For unattended setups use a task/image policy; do not blindly disable UAC.
- Recovery: run `C:\valineOS\restore-shell.cmd` or set Winlogon Shell to `explorer.exe`.

## Updates

App updates are fetched from GitHub Releases: `releases/latest/download/update.json` and `releases/latest/download/valineOS.Setup.exe`.

## What it configures

- Appearance (Dark Mode), CompactOS, hibernation/Fast Startup, svchost grouping, power/performance presets, WinGet app selection (+ custom sponsors bbruntime/XTweaker/FlaxyIDE), review and apply with backups/logs.

## License

Unlicense (see LICENSE).
