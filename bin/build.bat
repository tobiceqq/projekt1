REM Autor projektu: Tobiáš Bíreš

@echo off
setlocal
cd /d "%~dp0.."
dotnet publish src\PROJEKT.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o vystupy\Windows
if errorlevel 1 (
  echo Sestaveni selhalo. Zkontroluj .NET 10 SDK a dostupnost balicku NuGet.
  pause
  exit /b 1
)
echo Zkopiruj celou slozku vystupy\Windows vcetne config.