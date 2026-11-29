@echo off
setlocal
cd /d "%~dp0.."
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: .NET SDK 8 or newer is required. Nothing was changed.
  echo Install the SDK from https://dotnet.microsoft.com/download and retry.
  pause
  exit /b 1
)
dotnet run --project src\BoardgameBench.Cli\BoardgameBench.Cli.csproj -- %*
if errorlevel 1 (
  echo ERROR: Simulation failed. No game files were changed.
  pause
  exit /b 1
)
pause
