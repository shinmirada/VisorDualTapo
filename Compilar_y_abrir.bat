@echo off
chcp 65001 > nul
cd /d "%~dp0"
echo =====================================
echo   VISOR DUAL TAPO 3.0 - COMPILACION
 echo =====================================
echo.
dotnet build ".\VisorDualTapo.csproj" -c Release
if errorlevel 1 (
  echo.
  echo La compilacion fallo. Copia el error y compartelo.
  pause
  exit /b 1
)
echo.
echo Compilacion correcta. Abriendo la aplicacion...
start "" ".\bin\Release\net48\VisorDualTapo.exe"
pause
