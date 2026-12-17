@echo off
setlocal
rem Solar Orrery - run unit tests
cd /d "%~dp0"

dotnet test src\SolarSystem.sln
echo.
pause
endlocal
