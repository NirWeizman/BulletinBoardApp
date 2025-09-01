@echo off
echo Starting Bulletin Board Application...
echo.

echo Starting Backend API...
start "Backend API" cmd /k "cd Backend\BulletinBoardAPI && dotnet run"

timeout /t 5 /nobreak >nul

echo Starting Frontend...
start "Frontend" cmd /k "cd Frontend\bulletin-board-app && npm start"

echo.
echo Both applications are starting...
echo Backend API: https://localhost:7001
echo Frontend: http://localhost:4200
echo.
echo Press any key to exit...
pause >nul
