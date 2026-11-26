# Publicar Visor Dual Tapo 3.1 en GitHub

## Antes de subir
- Cierra las apps y comprueba que no haya contraseñas ni IP de cámaras reales dentro del código.
- Este ZIP de proyecto no contiene `%LOCALAPPDATA%\VisorDualTapo\configuracion.json`.
- No subas copias de `bin/`, `obj/`, capturas del cliente ni ningún archivo `.env`.
- Se recomienda publicar el repositorio primero como **privado** hasta terminar las pruebas y verificar obligaciones de licencias.

## Crear el repositorio
En GitHub: **New repository** → nombre sugerido `VisorDualTapo` → visibilidad Private (si lo deseas) → **Create repository**, preferiblemente sin README auto-generado porque este proyecto ya lo incluye. No lo mezcles con tus otros repositorios.

Abre la terminal de Antigravity en la carpeta donde está `VisorDualTapo.csproj`:

```powershell
git init
git branch -M main
git add .
git status
git diff --cached --name-only
git commit -m "feat: Visor Dual Tapo 3.1, auditoria y CI portable x64"
git remote add origin https://github.com/shinmirada/VisorDualTapo.git
git push -u origin main
```

`git status` debe listar el código y la carpeta `.github`, pero NO `bin/`, `obj/`, `configuracion.json` o claves. Si Git ya estaba configurado, evita ejecutar `git init` o `git remote add origin` de nuevo; revisa `git remote -v`.

## Generar el ZIP de la app
1. En el repositorio abre **Actions** → **Compilar Visor Dual Tapo (Windows x64)**.
2. Entra al run de `main` y espera el resultado (la interfaz mostrará el estado, no supongas éxito).
3. Si está verde, descarga en **Artifacts** el paquete generado. Este artifact es un contenedor que incluye el ZIP portable y su `.sha256`.
4. Extrae el ZIP portable y comprueba `VisorDualTapo/VisorDualTapo.exe`, sus librerías nativas y los dos vídeos demo.
5. Ejecuta la prueba en Windows antes de entregar al cliente.

## Crear release etiquetada
Solo **después** de que el build y las pruebas estén aprobados:

```powershell
git tag v3.1.0
git push origin v3.1.0
```

El workflow reconoce `v3.1.0` y publica el ZIP como asset de una GitHub Release. Para otra versión será necesario actualizar el número de versión y el workflow; no etiquetar arbitrariamente `v3.1.1` sin actualizar.

## Importante para el PC del cliente
- No copiar `configuracion.json` del equipo de desarrollo, porque DPAPI solo puede descifrarla en el contexto del usuario que la protegió.
- Copiar el ZIP extraído a una carpeta definitiva, configurar allí las credenciales RTSP **una sola vez** y luego habilitar inicio con Windows.
