@echo off
setlocal

REM Teamy one-click startup script
REM Restores packages, updates TeamyDB, starts the MVC app, and opens the browser.

cd /d "%~dp0"

set TEAMY_URL=http://localhost:5087

echo.
echo === Starting Teamy ===
echo URL: %TEAMY_URL%
echo Database: TeamyDB
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK was not found. Install the .NET 8 SDK or newer.
    pause
    exit /b 1
)

echo Restoring packages if needed...
dotnet restore
if errorlevel 1 (
    echo ERROR: Package restore failed.
    pause
    exit /b 1
)

echo Applying migrations and seed checks...
dotnet ef database update
if errorlevel 1 (
    echo dotnet-ef may be missing. Running setup first...
    call "%~dp0setup-project.bat"
)

echo Opening browser...
start "" "%TEAMY_URL%"

echo Launching application. Close this window to stop the server.
dotnet run --no-launch-profile --urls "%TEAMY_URL%"

pause
