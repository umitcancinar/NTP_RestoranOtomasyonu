@echo off
title Restoran Otomasyonu derleniyor
cd /d "%~dp0"
set "DN=%ProgramFiles%\dotnet\dotnet.exe"
if not exist "%DN%" (
  echo .NET SDK bulunamadi. Once 1-KUR.bat dosyasini calistirin.
  pause
  exit /b 1
)
set DOTNET_CLI_UI_LANGUAGE=en
echo Derleniyor. Ilk seferde DevExpress paketleri iner, birkac dakika surebilir...
"%DN%" build RestoranOtomasyonu.sln -c Release > derleme.log 2>&1
if errorlevel 1 (
  echo.
  echo DERLEME HATASI. Ayrintilar derleme.log dosyasinda.
  pause
  exit /b 1
)
echo Testler calisiyor...
"%DN%" run --project tests\Restoran.Testler -c Release --no-build > test.log 2>&1
if errorlevel 1 (
  echo TEST HATASI. Ayrintilar test.log dosyasinda.
  pause
  exit /b 1
)
echo Tamam, program aciliyor.
start "" "src\Restoran.UI\bin\Release\net10.0-windows\RestoranOtomasyonu.exe"
