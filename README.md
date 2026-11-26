# Visor Dual Tapo 3.1 — Dos cámaras en una sola ventana

Aplicación Windows x64 (`.NET Framework 4.8` + WinForms + LibVLCSharp). Muestra dos cámaras Tapo compatibles con RTSP una al lado de la otra, con un botón para iniciar vigilancia y F11 para pantalla completa. No requiere emulador, ni abre dos ventanas VLC.

## Estado y advertencia
**Candidata para nuevas pruebas, no validada en el PC de 4 GB del cliente.** La V3.0 sí superó pruebas locales con dos videos, DPAPI, arranque al iniciar sesión y fallos con IP ficticias. V3.1 contiene correcciones que **deben compilarse y verificarse antes de distribuirla**.

## Desarrollo (Antigravity)

```powershell
dotnet restore .\VisorDualTapo.csproj
dotnet build .\VisorDualTapo.csproj -c Release
.\bin\Release\net48\VisorDualTapo.exe
```

Si estás en Windows, prueba los dos vídeos incluidos con «Probar dos vídeos». El EXE necesita los ficheros nativos del directorio de salida (no copies solo el .exe).

## Para el negocio
1. Colocar la carpeta COMPLETA y ya extraída del ZIP en un destino definitivo (ej. `C:\VisorDualTapo`).
2. En **Ajustes del técnico**, introducir IP, usuario y contraseña RTSP para cada cámara. Seleccionar calidad baja (`stream2`).
3. Guardar y pulsar **Iniciar vigilancia**. Validar conexión, imagen y consumo en el PC con 4 GB de RAM.
4. Si lo deseas, activar **Abrir con Windows**, **Iniciar vigilancia al abrir** y **Pantalla completa al abrir** solo después de validar que las cámaras funcionen bien.
5. Cliente: doble clic en icono y un clic en **Iniciar vigilancia**, o arranque automático configurado por el técnico. `F11` pantalla completa, `Esc` regresar.

Las claves quedan cifradas con DPAPI `CurrentUser` en `%LOCALAPPDATA%\VisorDualTapo\configuracion.json`; no debe subirse ni copiarse al PC del cliente (allí configurar de nuevo). Las credenciales no son las de la cuenta cloud Tapo salvo que la configuración de cámara coincida. No exponer puerto RTSP 554 a Internet.

## GitHub Actions y ZIP automatico

Al hacer push a `main` o ejecutar manualmente **Actions → Compilar Visor Dual Tapo (Windows x64) → Run workflow**, se ejecuta un runner Windows:
- restaura los paquetes NuGet;
- compila Release x64 para net48;
- verifica el EXE, las DLL nativas y la carpeta de plugins VLC;
- genera `VisorDualTapo-3.1.0-Windows-x64.zip` y su SHA-256;
- publica ambos en **Actions → run → Artifacts** por 30 días.

Si posteriormente publicas una etiqueta como `v3.1.0`, se intenta crear una **GitHub Release** permanente con el ZIP (dependiendo de permisos del repositorio). **No se publica una release automáticamente con cada commit de `main`.**

Comandos sugeridos desde la carpeta del proyecto, cuando exista el repo:

```powershell
git init
git branch -M main
git add .
git status
git commit -m "feat: Visor Dual Tapo 3.1 y compilacion automatica"
git remote add origin https://github.com/shinmirada/VisorDualTapo.git
git push -u origin main
```

**Verifica `git status` antes de `git add`**: jamás subas contraseñas, configuraciones reales ni capturas con usuarios/IP del cliente.

## Archivos
- `Program.cs`: punto de entrada, manejo de instancia única.
- `Configuracion.cs`: persistencia, DPAPI, inicio con Windows.
- `VentanaPrincipal.cs`, `VentanaAjustes.cs`: interfaz y reproducción.
- `VideosDemo/`: prueba offline con dos MP4.
- `.github/workflows/windows-x64.yml`: compilación en GitHub Actions.
- `scripts/Empaquetar.ps1`: validación y ZIP portable.
- `AUDITORIA_V3_A_V3_1.md`: resultados, mejoras y riesgos.
- `PRUEBAS.md`: checklist para desarrollo y para el cliente.
- `LEEME_INSTALACION.txt`, `AVISOS_TERCEROS.md`: instrucciones y dependencias legales.

## Límites
No graba video, no da acceso remoto y no tiene detector fiable de fotogramas congelados. Windows 10 1909 está fuera de soporte. Como se usan bibliotecas libres, revisa los avisos de licencia antes de publicar binarios. Esta distribución debe ser validada con cámaras reales antes de entregarla al cliente.
