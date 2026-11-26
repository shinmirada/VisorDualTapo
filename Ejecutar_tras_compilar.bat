@echo off
cd /d "%~dp0"
if not exist ".\bin\Release\net48\VisorDualTapo.exe" (
  echo Aun no has compilado. Ejecuta Compilar_y_abrir.bat primero.
  pause
  exit /b 1
)
start "" ".\bin\Release\net48\VisorDualTapo.exe"
