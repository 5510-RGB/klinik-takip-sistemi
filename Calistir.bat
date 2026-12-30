@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Klinik Takip Sistemi baslatiliyor...
dotnet run --project KlinikTakip.UI\KlinikTakip.UI.csproj
if errorlevel 1 pause
