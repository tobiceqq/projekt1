REM Autor projektu: Tobiáš Bíreš

@echo off
setlocal
cd /d "%~dp0.."
dotnet run --project src\PROJEKT.csproj -c Release -- %*
if errorlevel 1 (
  echo Spusteni selhalo. Zkontroluj dotnet --list-sdks.
  pause
  exit /b 1
)