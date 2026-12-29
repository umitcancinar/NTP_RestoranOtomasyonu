@echo off
title Gerekli programlar kuruluyor
echo Git, .NET 10 SDK ve Visual Studio Community kurulacak.
echo Lisans sorusu gelirse okuyup Y ile onaylayin. Windows izin isterse Evet deyin.
echo Visual Studio birkac GB indirir, uzun surebilir.
echo.
where winget >nul 2>nul
if errorlevel 1 (
  echo winget bulunamadi. Microsoft Store'dan "Uygulama Yukleyicisi"ni guncelleyip yeniden deneyin.
  pause
  exit /b 1
)
winget install --id Git.Git -e --source winget
winget install --id Microsoft.DotNet.SDK.10 -e --source winget
winget install --id Microsoft.VisualStudio.Community -e --source winget --override "--passive --wait --norestart --add Microsoft.VisualStudio.Workload.ManagedDesktop --includeRecommended"
echo.
echo Bitti. Simdi 2-DERLE-VE-CALISTIR.bat dosyasina cift tiklayin.
pause
