@echo off
pushd "%~dp0.." || exit /b 1
dotnet run -c Release --project src/Tray -- --dmin
popd
