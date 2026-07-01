@echo off
set "PROJECT_DIR=%~dp0"
echo Starting ResumeScreening Project...

echo Starting Backend API...
start "ResumeScreening Backend API" cmd /k "cd /d %PROJECT_DIR%src\ResumeScreening.API && title ResumeScreening Backend API && dotnet run"

echo Starting Frontend Dev Server...
:: Adding a short delay before frontend starts to let backend initialize
timeout /t 2 /nobreak >nul
start "ResumeScreening Frontend" cmd /k "cd /d %PROJECT_DIR%client && title ResumeScreening Frontend && npm run dev"

echo Both services have been started in separate windows!
echo Frontend is typically accessible at http://localhost:5173
echo Backend API is typically accessible at http://localhost:5000 / https://localhost:5001
echo.

