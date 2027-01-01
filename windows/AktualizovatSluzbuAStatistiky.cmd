@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
if errorlevel 1 (
  echo Aktualizace sluzby a statistik se nezdarila.
  pause
  exit /b 1
)
start "" "%ProgramFiles%\SheldonMirror\SheldonTray.exe" --dmin
