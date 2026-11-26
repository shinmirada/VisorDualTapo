using System;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LibVLCSharp.Shared;

namespace VisorDualTapo
{
    internal static class Program
    {
        private const string TituloVentana = "Visor Dual Tapo 3.1 - Vigilancia";
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindWindow(string clase, string titulo);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr ventana, int comando);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr ventana);

        [STAThread]
        private static void Main()
        {
            // Evita dos reproducciones simultáneas accidentales al abrir dos veces el icono.
            bool primeraInstancia;
            using (var mutex = new Mutex(true, @"Local\VisorDualTapoV3", out primeraInstancia))
            {
                if (!primeraInstancia)
                {
                    // Para el cliente: si pulsa dos veces el icono, intenta mostrar la ventana existente.
                    var ventana = FindWindow(null, TituloVentana);
                    if (ventana != IntPtr.Zero)
                    {
                        ShowWindow(ventana, 9); // SW_RESTORE
                        SetForegroundWindow(ventana);
                    }
                    else
                        MessageBox.Show("El visor ya está abierto. Búscalo en la barra de tareas.",
                            "Visor Dual Tapo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                try
                {
                    var configuracion = AlmacenConfiguracion.Cargar();
                    Core.Initialize();
                    Application.Run(new VentanaPrincipal(configuracion));
                }
                catch (Exception ex)
                {
                    // Nunca mostrar la ruta RTSP ni el contenido de las contraseñas en errores.
                    MessageBox.Show("No se pudo iniciar la aplicación (" + ex.GetType().Name + ").\n\n" +
                        "Verifica las bibliotecas VLC o el archivo de configuración local. " +
                        "Consulta SOLUCION_DE_PROBLEMAS.md.", "Error al iniciar", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
