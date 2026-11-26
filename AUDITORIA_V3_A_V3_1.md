# Auditoria tecnica - Visor Dual Tapo 3.0 -> 3.1

## Alcance
Se revisaron los cuatro archivos de codigo C# originales (`Program.cs`, `Configuracion.cs`, `VentanaAjustes.cs`, `VentanaPrincipal.cs`), el proyecto MSBuild, el .gitignore y la documentacion de V3.0. Se mantuvo .NET Framework 4.8, Windows Forms, los dos canales y las versiones de bibliotecas VLC que ya reprodujeron dos videos con exito en el PC del desarrollador.

## Hallazgos y decisiones
| Area | Hallazgo V3.0 | Accion en 3.1 / limite |
|---|---|---|
| Duplicados | Mutex evita dobles instancias, pero el usuario solo ve un aviso. | Intentar restaurar y enfocar la instancia ya abierta; Windows puede impedir el cambio de foco por su politica. |
| Credenciales DPAPI | Contraseñas cifradas con `CurrentUser`, pero en caso de migrar archivo al otro PC fallan al iniciar. | Comprobar que se puedan descifrar antes de empezar a conectar; mostrar explicacion segura sin imprimir URI ni contraseña. |
| Reconexion | `IsPlaying` por si solo puede seguir `true` inmediatamente despues de un error. | Registrar `ErrorReportado` y permitir reintentar aunque `IsPlaying` aun sea true. |
| Registro de Windows | La ruta de inicio es la ruta actual de `VisorDualTapo.exe`. | Documentar que se configure SOLO despues de instalar en ruta definitiva. |
| Entrega | Un EXE suelto no contiene plugins nativos. | Script de empaquetado que comprueba `libvlc.dll`, `libvlccore.dll`, carpeta `plugins` y 2 videos demo, antes de ZIP. |
| Fuentes | Configuracion en `%LOCALAPPDATA%`, `.gitignore` excluye archivos sensibles conocidos. | Prohibir configuracion.json y .env en paquete; revisiones adicionales antes del primer push. |
| UX | Cliente requiere un clic, no formacion tecnica. | Mantener boton grande, pantalla completa y perfiles sin contrasenas visibles. |

## Riesgos pendientes
- `MediaPlayer.Stop()` es sincrono, puede bloquear la UI en algunos escenarios de red. Se necesita prueba en condiciones de reconexion real; no se hizo refactor de hilos de alto riesgo en 3.1.
- `MediaPlayer.Playing` no garantiza que haya fotogramas nuevos. No hay detector fiable de video congelado. El temporizador no permite prometer recuperacion total.
- Los eventos de VLC pueden quedar pendientes cuando el usuario cambia de modo; falta una prueba de estres en Windows usando conexiones reales.
- La red RTSP puede no estar cifrada. Mantener las camaras en la LAN y no publicar puerto 554 hacia Internet.
- Windows 10 version 1909 esta fuera de soporte; considerar modernizar o aislar el dispositivo.
- .NET Framework 4.8 y LibVLCSharp se compilaran mediante GitHub Actions, pero se requiere prueba de ejecucion en Windows. Esta revision se preparo fuera de Windows y NO se ha compilado en esa plataforma.
- La compilacion automatizada **no equivale** a un test de 24 horas ni a una auditoria de seguridad.

## Objetivo de aceptacion
GitHub Action verde; ZIP con biblioteca nativa VLC, plugin y EXE; 2 videos locales reproduciendo sin errores en Windows; cifrado y arranque probados; conexiones RTSP reales estables en el negocio y uso moderado de RAM en el Celeron J4005.
