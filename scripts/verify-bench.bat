@echo off
setlocal
cd /d "%~dp0.."
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: .NET SDK 8 or newer is required. No tests ran.
  pause
  exit /b 1
)
dotnet build src\BoardgameBench.Cli\BoardgameBench.Cli.csproj --configuration Release
if errorlevel 1 goto failed
dotnet run --project tests\BoardgameBench.SelfTest\BoardgameBench.SelfTest.csproj --configuration Release
if errorlevel 1 goto failed
dotnet run --project src\BoardgameBench.Cli\BoardgameBench.Cli.csproj --configuration Release -- replay 12345 8
if errorlevel 1 goto failed
echo PASS: Boardgame Bench verification completed.
pause
exit /b 0
:failed
echo ERROR: Verification failed. No game files were changed.
pause
exit /b 1
