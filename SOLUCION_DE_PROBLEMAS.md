# Diagnóstico de problemas 3.1

- **No se abre el EXE:** extrae el ZIP completo, comprueba Windows x64 y .NET Framework 4.8. No copies solo el ejecutable.
- **Faltan bibliotecas VLC:** busca `libvlc.dll`, `libvlccore.dll` y `plugins` dentro de la carpeta. Si faltan, el Action debe fallar; no publiques ZIP incompleto.
- **Sin imagen:** valida primero cada RTSP desde VLC en la misma red. IP, usuario, clave y `/stream2` deben ser correctos.
- **No se pueden descifrar credenciales:** no copies la configuración cifrada desde otro Windows/usuario. En Ajustes vuelve a escribir las dos contraseñas.
- **El inicio con Windows abre un EXE viejo:** mueve la carpeta a ruta definitiva y vuelve a guardar la opción; se actualiza la ruta registrada bajo HKCU.
- **No responde con red inestable:** `Stop` de VLC es sincrónico; si se reproduce, documenta tiempo del bloqueo. Puede requerir refactor de operaciones en segundo plano en otra versión.
- **Video congelado sin mensaje:** no hay detector de fotogramas confiable. Pulsa Detener e Iniciar, y conserva evidencia del caso para próxima versión.
- **Al hacer clic en el icono por segunda vez no se enfoca:** Windows puede impedir a una aplicación robar el foco. Busca su ventana en la barra de tareas.
- **Administrador de tareas siempre encima:** desactiva en sus ajustes «Siempre visible»; es una preferencia de Windows, no del visor.
- **No mostrar contraseñas, enlaces RTSP ni archivos de configuración reales en capturas.**
