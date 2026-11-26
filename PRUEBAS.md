# Plan de pruebas V3.1

| ID | Escenario | Procedimiento | Criterio esperado |
|---|---|---|---|
| T01 | Build | `dotnet build .\VisorDualTapo.csproj -c Release` | Cero errores. |
| T02 | Demo | Pulsa **Probar dos vídeos**, F11, Esc, Detener. | Dos videos distintos visibles; la interfaz responde. |
| T03 | Reabrir | Cierra y abre el EXE varias veces. | No persisten procesos huérfanos. |
| T04 | Instancia única | Con el visor abierto, ejecuta de nuevo el EXE. | No aparecen dos ventanas; intenta llevar la existente al frente. |
| T05 | Preferencias | Cambiar reconexión, guardar, cerrar/reabrir. | Se conserva sin editar JSON manualmente. |
| T06 | DPAPI ficticio | Guardar contraseñas de prueba, revisar el JSON. | `ClaveCifrada` no contiene texto claro. |
| T07 | Reinicio de perfiles | Reiniciar app y abrir ajustes. | Reconoce la clave guardada y no la muestra. |
| T08 | Config migrada | Copiar configuración de OTRO usuario (solo datos ficticios). | Aviso seguro en Iniciar; no se exponen secretos. |
| T09 | Inicio Windows | En ruta definitiva, habilitar inicio, cerrar sesión y entrar. | Abre el programa; luego desactivar en PC de desarrollo. |
| T10 | Conexión errónea | IPs documentales, activar Reconectar, iniciar. | No se congela; muestra estado sin señal; Detener funciona. |
| T11 | Cancelación | Detener, esperar >60s. | No vuelve a conectar. |
| T12 | Paquete | Descargar artefacto de Actions y extraer. | Existe `VisorDualTapo.exe`, `libvlc.dll`, `libvlccore.dll`, plugins y vídeos demo. |
| T13 | Portabilidad | Copiar ZIP extraído a otro Windows sin IDE. | Demo inicia y muestra los 2 vídeos. |
| T14 | Cámaras reales | Registrar ambos perfiles RTSP en el negocio. | Las dos cámaras aparecen, sin introducir clave cada vez. |
| T15 | Red inestable | Cortar/restaurar la red local 2-3 veces. | Se recuperan las cámaras sin congelarse, o documentar limitación. |
| T16 | Hardware real | Mantener 30-60 min en Celeron J4005 / 4 GB. | Interfaz usable, memoria y CPU aceptables para la tarea; medir. |

No enviar nunca `configuracion.json` con datos reales ni capturas de URLs RTSP a GitHub/issues.
