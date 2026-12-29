@echo off
"%ProgramFiles%\SheldonMirror\SheldonMirror.exe" export --db "%ProgramData%\SheldonMirror\search.db" --out "%LOCALAPPDATA%\SheldonMirror\results"
if not errorlevel 1 start "" explorer.exe "%LOCALAPPDATA%\SheldonMirror\results"
pause
