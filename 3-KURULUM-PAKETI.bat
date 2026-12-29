@echo off
title Kurulum paketi hazirlaniyor
cd /d "%~dp0"
set "DN=%ProgramFiles%\dotnet\dotnet.exe"
"%DN%" publish src\Restoran.UI -c Release -r win-x64 --self-contained true -o yayin
if errorlevel 1 ( pause & exit /b 1 )
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" (
  echo Inno Setup kuruluyor...
  winget install --id JRSoftware.InnoSetup -e --source winget
)
if not exist "%ISCC%" set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
"%ISCC%" kurulum\RestoranOtomasyonu.iss
if errorlevel 1 ( pause & exit /b 1 )
echo Kurulum dosyasi: kurulum\cikti\RestoranOtomasyonu-Kurulum.exe
pause
