@echo off
setlocal
rem Solar Orrery - build then launch (windowed)
cd /d "%~dp0"

set "GODOT=C:\Users\menghl2\WorkSpace\Tools\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64.exe"
if not exist "%GODOT%" (
    echo [ERROR] Godot not found: %GODOT%
    pause
    exit /b 1
)

if not exist "src\.godot\imported" (
    echo [0/2] first run - importing resources...
    "%GODOT%" --headless --import --path src
)

echo [1/2] dotnet build...
dotnet build src\SolarSystem.sln -v q
if errorlevel 1 (
    echo [ERROR] build failed
    pause
    exit /b 1
)

echo [2/2] launching Solar Orrery...
"%GODOT%" --path src
endlocal
