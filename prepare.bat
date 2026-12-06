@echo off
setlocal
title valineOS Setup
cd /d "%~dp0"

net session >nul 2>&1
if errorlevel 1 (
  echo Requesting administrator rights...
  powershell -NoProfile -Command "Start-Process -Verb RunAs -FilePath '%~f0'"
  exit /b
)

set "SRC=%~dp0dist\valineOS.Setup.exe"
if not exist "%SRC%" set "SRC=%~dp0valineOS.Setup.exe"
if not exist "%SRC%" (
  echo Build first: dist\valineOS.Setup.exe not found.
  pause
  exit /b 1
)

set "DST=C:\valineOS"
mkdir "%DST%" 2>nul
copy /y "%SRC%" "%DST%\valineOS.Setup.exe" >nul

reg export "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" "%DST%\winlogon-backup.reg" /y >nul 2>&1
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v Shell /t REG_SZ /d "%DST%\valineOS.Setup.exe" /f >nul
reg delete "HKCU\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v Shell /f >nul 2>&1

> "%DST%\restore-shell.cmd" echo @echo off
>> "%DST%\restore-shell.cmd" echo reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v Shell /t REG_SZ /d explorer.exe /f
>> "%DST%\restore-shell.cmd" echo start explorer.exe

taskkill /f /im explorer.exe >nul 2>&1
echo valineOS Setup is set as the shell.
echo The PC will restart in 5 seconds. Run %DST%\restore-shell.cmd to undo.
shutdown /r /t 5 /c "valineOS Setup"
