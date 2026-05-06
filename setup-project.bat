@echo off
setlocal

REM Teamy setup script
REM Restores NuGet packages, installs dotnet-ef if missing, creates/updates TeamyDB,
REM applies EF Core migrations, and lets the app seed demo data on startup.

cd /d "%~dp0"

echo.
echo === Teamy setup ===
echo Project folder: %cd%
echo Database: TeamyDB on SQL Server LocalDB
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK was not found. Install the .NET 8 SDK or newer.
    pause
    exit /b 1
)

echo Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo ERROR: Package restore failed.
    pause
    exit /b 1
)

echo Checking dotnet-ef...
dotnet ef --version >nul 2>nul
if errorlevel 1 (
    echo Installing dotnet-ef locally for the current Windows user...
    dotnet tool install --global dotnet-ef --version 8.0.0
)

echo Applying migrations to TeamyDB...
dotnet ef database update
if errorlevel 1 (
    echo ERROR: Database migration failed.
    echo Make sure SQL Server LocalDB or SQL Server Express is installed.
    pause
    exit /b 1
)

echo.
echo Setup completed successfully.
echo Admin login: admin@teamy.com / Admin@123
pause
