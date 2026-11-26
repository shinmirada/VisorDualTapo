using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using System.Windows.Forms;

namespace VisorDualTapo
{
    [DataContract]
    public sealed class PerfilCamara
    {
        [DataMember] public string Nombre { get; set; }
        [DataMember] public string Ip { get; set; }
        [DataMember] public string Usuario { get; set; }
        [DataMember] public string ClaveCifrada { get; set; }
        [DataMember] public int Calidad { get; set; }

        public PerfilCamara()
        {
            Nombre = "Cámara";
            Ip = "";
            Usuario = "";
            ClaveCifrada = "";
            Calidad = 2;
        }

        public PerfilCamara Copiar()
        {
            return new PerfilCamara
            {
                Nombre = Nombre, Ip = Ip, Usuario = Usuario,
                ClaveCifrada = ClaveCifrada, Calidad = Calidad
            };
        }

        public bool Completo
        {
            get { return !string.IsNullOrWhiteSpace(Ip) &&
                !string.IsNullOrWhiteSpace(Usuario) &&
                !string.IsNullOrEmpty(ClaveCifrada); }
        }
    }

    [DataContract]
    public sealed class ConfiguracionVisor
    {
        [DataMember] public PerfilCamara Camara1 { get; set; }
        [DataMember] public PerfilCamara Camara2 { get; set; }
        [DataMember] public bool Reconectar { get; set; }
        [DataMember] public bool IniciarConWindows { get; set; }
        [DataMember] public bool ReproducirAlAbrir { get; set; }
        [DataMember] public bool PantallaCompletaAlAbrir { get; set; }

        public ConfiguracionVisor()
        {
            Camara1 = new PerfilCamara { Nombre = "Cámara 1" };
            Camara2 = new PerfilCamara { Nombre = "Cámara 2" };
            Reconectar = true;
            IniciarConWindows = false;
            ReproducirAlAbrir = false;
            PantallaCompletaAlAbrir = false;
        }

        public bool CamarasCompletas { get { return Camara1.Completo && Camara2.Completo; } }

        public ConfiguracionVisor Copiar()
        {
            return new ConfiguracionVisor
            {
                Camara1 = Camara1.Copiar(), Camara2 = Camara2.Copiar(),
                Reconectar = Reconectar, IniciarConWindows = IniciarConWindows,
                ReproducirAlAbrir = ReproducirAlAbrir,
                PantallaCompletaAlAbrir = PantallaCompletaAlAbrir
            };
        }
    }

    public static class AlmacenConfiguracion
    {
        // %LOCALAPPDATA% no forma parte del proyecto ni debe subirse al repositorio.
        public static readonly string Carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VisorDualTapo");
        public static readonly string Archivo = Path.Combine(Carpeta, "configuracion.json");

        public static ConfiguracionVisor Cargar()
        {
            if (!File.Exists(Archivo)) return new ConfiguracionVisor();
            using (var stream = File.OpenRead(Archivo))
            {
                var serializer = new DataContractJsonSerializer(typeof(ConfiguracionVisor));
                var config = (ConfiguracionVisor)serializer.ReadObject(stream);
                if (config == null || config.Camara1 == null || config.Camara2 == null)
                    throw new SerializationException("Configuración incompleta");
                return config;
            }
        }

        public static void Guardar(ConfiguracionVisor config)
        {
            Directory.CreateDirectory(Carpeta);
            var temporal = Archivo + ".tmp";
            try
            {
                using (var stream = File.Create(temporal))
                {
                    var serializer = new DataContractJsonSerializer(typeof(ConfiguracionVisor));
                    serializer.WriteObject(stream, config);
                    stream.Flush();
                }
                if (File.Exists(Archivo))
                    File.Replace(temporal, Archivo, null);
                else
                    File.Move(temporal, Archivo);
            }
            finally
            {
                if (File.Exists(temporal)) File.Delete(temporal);
            }
        }

        public static string Cifrar(string claro)
        {
            if (string.IsNullOrEmpty(claro)) throw new ArgumentException("La clave no puede estar vacía");
            var datos = Encoding.UTF8.GetBytes(claro);
            try
            {
                return Convert.ToBase64String(ProtectedData.Protect(
                    datos, null, DataProtectionScope.CurrentUser));
            }
            finally { Array.Clear(datos, 0, datos.Length); }
        }

        public static string Descifrar(string cifrado)
        {
            var datos = ProtectedData.Unprotect(Convert.FromBase64String(cifrado),
                null, DataProtectionScope.CurrentUser);
            try { return Encoding.UTF8.GetString(datos); }
            finally { Array.Clear(datos, 0, datos.Length); }
        }
    }

    public static class InicioWindows
    {
        private const string Ruta = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string Nombre = "VisorDualTapo";

        public static void Configurar(bool activar)
        {
            using (var clave = Registry.CurrentUser.CreateSubKey(Ruta))
            {
                if (clave == null) throw new InvalidOperationException("No se pudo abrir el inicio de Windows");
                if (activar)
                    clave.SetValue(Nombre, "\"" + Application.ExecutablePath + "\"", RegistryValueKind.String);
                else
                    clave.DeleteValue(Nombre, false);
            }
        }

        public static bool EstaHabilitado()
        {
            using (var clave = Registry.CurrentUser.OpenSubKey(Ruta, false))
                return clave != null && clave.GetValue(Nombre) != null;
        }
    }
}
