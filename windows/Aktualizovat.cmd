@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0UpdateEngine.ps1"
if errorlevel 1 (
  echo Aktualizace se nezdarila. Zkontrolujte vypis vyse.
  pause
  exit /b 1
)
echo Aktualizace dokoncena.
"%ProgramFiles%\SheldonMirror\SheldonMirror.exe" status --db "%ProgramData%\SheldonMirror\search.db"
pause
