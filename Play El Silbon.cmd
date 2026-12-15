@echo off
rem Builds El Silbon if anything has changed, then starts it.
setlocal
cd /d "%~dp0"
for /f "delims=" %%G in ('dir /b /s "tools\godot\*_mono_win64.exe" 2^>nul') do set "GODOT=%%G"
if not defined GODOT (
  echo Godot is missing from tools\godot. See README.md.
  pause
  exit /b 1
)
echo Getting the night ready...
dotnet build src\ElSilbon.Game -v quiet -nologo
if errorlevel 1 (
  echo.
  echo The game could not be built. Please show R. Claude the lines above.
  pause
  exit /b 1
)
if not exist "src\ElSilbon.Game\.godot\imported" "%GODOT%" --headless --path src\ElSilbon.Game --import
start "" "%GODOT%" --path src\ElSilbon.Game
