@echo off
echo ========================================
echo Library Management System - Quick Start
echo ========================================
echo.
echo Starting application...
echo.

REM Start Backend API
echo Starting Backend API...
start "Library API" cmd /k "cd LibraryManagementSystem.API && dotnet restore && dotnet run"

REM Wait for API to start
echo Waiting for API to initialize...
timeout /t 5 /nobreak >nul

REM Start Frontend
echo Starting Angular Frontend...
start "Library Frontend" cmd /k "cd LibraryManagementSystem.Frontend && npm install && npx ng serve --open"

echo.
echo ========================================
echo Application Starting!
echo ========================================
echo.
echo Backend API: https://localhost:61227
echo Frontend: http://localhost:4200
echo.
echo Two command windows will open:
echo   1. Library API (keep this running)
echo   2. Library Frontend (keep this running)
echo.
echo Press any key to close this window...
pause >nul
