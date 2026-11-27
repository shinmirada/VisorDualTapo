# Corrección del empaquetado de Visor Dual Tapo 3.1

Objetivo: reducir el paquete a Windows x64 y eliminar el ZIP dentro de otro ZIP al descargar desde **Actions > Summary > Artifacts**.

## Archivos que deben sustituirse en el repositorio

- `.github/workflows/windows-x64.yml`
- `scripts/Empaquetar.ps1`

Se conserva la compilación .NET Framework 4.8 y las dependencias de la versión 3.1.0. Los cambios de distribución no modifican las credenciales almacenadas en el PC.

## Pasos en Antigravity

1. Haz una copia de seguridad de los dos archivos actuales.
2. Extrae este ZIP de corrección y copia ambos archivos a las mismas rutas dentro del repositorio local `VisorDualTapo_3_1_Proyecto`.
3. En la terminal situada en la raíz del repositorio, ejecuta:

```cmd
git status
git diff -- .github/workflows/windows-x64.yml scripts/Empaquetar.ps1
git add .github/workflows/windows-x64.yml scripts/Empaquetar.ps1
git commit -m "build: simplify Windows x64 portable artifact"
git push origin main
```

4. Abre **GitHub > Actions > última ejecución verde > Summary > Artifacts**. Descarga el artefacto. Esta vez, su ZIP contendrá directamente `VisorDualTapo.exe`, las DLL, `libvlc/win-x64`, vídeos demo y avisos; no otro ZIP.
5. Extrae **todos** esos archivos juntos dentro de una carpeta, por ejemplo `C:\Apps\VisorDualTapo`. No ejecutes el `.exe` aislado.
6. Repite la prueba de reproducción, F11, cierre e inicio con Windows antes de usarlo en el PC del cliente.

## Publicación futura

En un `push` a la etiqueta `v3.1.0`, el job de Releases reconstruirá un ZIP de distribución de una sola capa y su archivo SHA256. El job se omite en los push ordinarios a `main`.

## Nota importante

El ZIP simplificado que se entrega por separado fue preparado en este entorno y se verificó su integridad, **pero todavía debe probarse en Windows**. Las DLL de x64 y todos los plugins x64 permanecen en el paquete.
