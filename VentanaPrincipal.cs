using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;

namespace VisorDualTapo
{
    public sealed class VentanaPrincipal : Form
    {
        private enum Modo { Ninguno, Vigilancia, Demostracion }

        private sealed class Canal
        {
            public MediaPlayer Reproductor;
            public VideoView Vista;
            public Label Estado;
            public int Indice;
            public int Fallos;
            public bool ErrorReportado;
            public DateTime ProximoIntentoUtc;
        }

        private const int AltoControles = 178;
        private readonly LibVLC _vlc;
        private readonly Canal[] _canales = new Canal[2];
        private readonly TableLayoutPanel _raiz;
        private readonly Panel _panelControles;
        private readonly Label _informacion;
        private readonly System.Windows.Forms.Timer _vigilante;
        private ConfiguracionVisor _config;
        private Modo _modo = Modo.Ninguno;
        private bool _pantallaCompleta;
        private bool _cerrando;
        private string[] _videosDemo = new string[2];

        public VentanaPrincipal(ConfiguracionVisor configuracion)
        {
            _config = configuracion;
            Text = "Visor Dual Tapo 3.1 - Vigilancia";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1160, 740);
            MinimumSize = new Size(780, 480);
            KeyPreview = true;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(19, 28, 39);

            // Las transmisiones son solo para vigilancia visual; ahorrar audio en el equipo de 4 GB.
            _vlc = new LibVLC("--no-audio", "--network-caching=500");
            for (int i = 0; i < 2; i++)
            {
                var canal = new Canal
                {
                    Indice = i, Reproductor = new MediaPlayer(_vlc),
                    Vista = new VideoView { Dock = DockStyle.Fill, BackColor = Color.Black },
                    Estado = new Label
                    {
                        Dock = DockStyle.Fill, AutoSize = false,
                        TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White,
                        BackColor = Color.FromArgb(38, 57, 76),
                        Padding = new Padding(12, 0, 0, 0),
                        Font = new Font("Segoe UI", 11)
                    }
                };
                canal.Vista.MediaPlayer = canal.Reproductor;
                _canales[i] = canal;
                var indice = i;
                canal.Reproductor.Playing += (s, e) => DespacharUi(() => ReproduccionIniciada(indice));
                canal.Reproductor.EncounteredError += (s, e) => DespacharUi(() => ErrorDeReproduccion(indice));
                canal.Reproductor.EndReached += (s, e) => DespacharUi(() => VideoTerminado(indice));
            }

            _raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            _raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, AltoControles));
            _raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(_raiz);

            _panelControles = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 44, 59) };
            _raiz.Controls.Add(_panelControles, 0, 0);
            var barra = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Padding = new Padding(12, 7, 12, 4)
            };
            barra.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
            barra.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _panelControles.Controls.Add(barra);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, Margin = Padding.Empty, Padding = Padding.Empty
            };
            var iniciar = Boton("▶  Iniciar vigilancia", 214, Color.FromArgb(40, 117, 88));
            var detener = Boton("■  Detener", 115, Color.FromArgb(88, 96, 111));
            var demo = Boton("▶  Probar dos vídeos", 190, Color.FromArgb(59, 91, 133));
            var completa = Boton("Pantalla completa (F11)", 194, Color.FromArgb(59, 91, 133));
            var ajustes = Boton("⚙  Ajustes del técnico", 190, Color.FromArgb(81, 96, 112));
            acciones.Controls.Add(iniciar);
            acciones.Controls.Add(detener);
            acciones.Controls.Add(demo);
            acciones.Controls.Add(completa);
            acciones.Controls.Add(ajustes);
            barra.Controls.Add(acciones, 0, 0);

            _informacion = new Label
            {
                Dock = DockStyle.Fill, ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Pulsa Iniciar vigilancia. Las credenciales se configuran una sola vez en Ajustes."
            };
            barra.Controls.Add(_informacion, 0, 1);

            var monitores = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 2,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            monitores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            monitores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 2; i++)
            {
                var contenedor = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1,
                    BackColor = Color.Black, Margin = new Padding(4), Padding = Padding.Empty
                };
                contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
                contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                contenedor.Controls.Add(_canales[i].Estado, 0, 0);
                contenedor.Controls.Add(_canales[i].Vista, 0, 1);
                monitores.Controls.Add(contenedor, i, 0);
            }
            _raiz.Controls.Add(monitores, 0, 1);

            iniciar.Click += (s, e) => IniciarVigilancia();
            detener.Click += (s, e) => DetenerTodo();
            demo.Click += (s, e) => IniciarDemo();
            completa.Click += (s, e) => AlternarPantallaCompleta();
            ajustes.Click += (s, e) => AbrirAjustes();
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F11 || (e.KeyCode == Keys.Escape && _pantallaCompleta))
                {
                    AlternarPantallaCompleta();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            _videosDemo[0] = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VideosDemo", "Camara1_Demo.mp4");
            _videosDemo[1] = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VideosDemo", "Camara2_Demo.mp4");
            _vigilante = new System.Windows.Forms.Timer { Interval = 3000 };
            _vigilante.Tick += (s, e) => VerificarReconexion();
            _vigilante.Start();
            MostrarEstadosIniciales();

            Shown += (s, e) =>
            {
                if (_config.PantallaCompletaAlAbrir) AlternarPantallaCompleta();
                if (_config.ReproducirAlAbrir)
                    BeginInvoke(new Action(() => { if (!_cerrando) IniciarVigilancia(); }));
            };
        }

        private static Button Boton(string titulo, int ancho, Color color)
        {
            var boton = new Button
            {
                Text = titulo, Width = ancho, Height = 47,
                BackColor = color, ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                Margin = new Padding(3, 3, 9, 3)
            };
            boton.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 172);
            return boton;
        }

        private PerfilCamara Perfil(int indice)
        {
            return indice == 0 ? _config.Camara1 : _config.Camara2;
        }

        private void MostrarEstadosIniciales()
        {
            for (int i = 0; i < 2; i++)
                Estado(i, Perfil(i).Nombre + ": listo");
        }

        private void Estado(int indice, string mensaje)
        {
            if (_canales[indice].Estado != null && !_canales[indice].Estado.IsDisposed)
                _canales[indice].Estado.Text = mensaje;
        }

        private void DespacharUi(Action accion)
        {
            if (_cerrando || IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (!_cerrando && !IsDisposed) accion();
                }));
            }
            catch (InvalidOperationException) { }
        }

        private static Uri ConstruirDireccion(PerfilCamara perfil)
        {
            var host = perfil.Ip.Trim();
            var tipo = Uri.CheckHostName(host);
            if (tipo != UriHostNameType.IPv4 && tipo != UriHostNameType.Dns)
                throw new ArgumentException("IP o nombre de cámara no válido.");
            // Se descifra solo al conectar; no se guarda en archivos ni parámetros de ejecución.
            string clave = AlmacenConfiguracion.Descifrar(perfil.ClaveCifrada);
            string usuario = Uri.EscapeDataString(perfil.Usuario);
            string contrasena = Uri.EscapeDataString(clave);
            return new Uri("rtsp://" + usuario + ":" + contrasena + "@" + host + ":554/stream" + perfil.Calidad);
        }

        private void IniciarVigilancia()
        {
            if (!_config.CamarasCompletas)
            {
                var respuesta = MessageBox.Show(
                    "Primero debes configurar la IP, el usuario y la contraseña de las dos cámaras.\n\n¿Abrir Ajustes del técnico?",
                    "Faltan perfiles", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (respuesta == DialogResult.Yes) AbrirAjustes();
                return;
            }
            // Detecta contraseñas que no se pueden descifrar (otro usuario/PC o archivo alterado)
            // ANTES de entrar al ciclo de reconexión. Nunca se muestra una URI con secretos.
            try
            {
                ConstruirDireccion(_config.Camara1);
                ConstruirDireccion(_config.Camara2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No fue posible usar una de las configuraciones guardadas (" + ex.GetType().Name + ").\n\n" +
                    "Si copiaste el archivo desde otro PC, abre Ajustes del técnico e introduce " +
                    "nuevamente las contraseñas de ambas cámaras.",
                    "Revisar perfiles", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DetenerTodo();
            _modo = Modo.Vigilancia;
            _informacion.Text = "Vigilancia en curso · " + (_config.Reconectar ? "Reconexión activa" : "Reconexión desactivada");
            for (int i = 0; i < 2; i++)
            {
                _canales[i].Fallos = 0;
                _canales[i].ErrorReportado = false;
                IntentarCamara(i);
            }
        }

        private void IntentarCamara(int indice)
        {
            if (_modo != Modo.Vigilancia) return;
            var canal = _canales[indice];
            var perfil = Perfil(indice);
            canal.Fallos++;
            canal.ErrorReportado = false;
            // 18 s para conectar inicialmente; luego 30-60 s entre intentos.
            int espera = canal.Fallos == 1 ? 18 : Math.Min(60, 15 * (1 << Math.Min(2, canal.Fallos - 1)));
            canal.ProximoIntentoUtc = DateTime.UtcNow.AddSeconds(espera);
            Estado(indice, perfil.Nombre + ": conectando...");
            try
            {
                canal.Reproductor.Stop();
                using (var medio = new Media(_vlc, ConstruirDireccion(perfil)))
                {
                    medio.AddOption(":rtsp-tcp");
                    canal.Reproductor.Play(medio);
                }
            }
            catch (Exception ex)
            {
                // No se muestra ex.Message: podría contener una dirección con credenciales.
                Estado(indice, perfil.Nombre + ": conexión fallida (" + ex.GetType().Name + ")");
            }
        }

        private void ReproduccionIniciada(int indice)
        {
            if (_modo == Modo.Vigilancia)
            {
                _canales[indice].Fallos = 0;
                _canales[indice].ErrorReportado = false;
                _canales[indice].ProximoIntentoUtc = DateTime.UtcNow.AddSeconds(18);
                Estado(indice, Perfil(indice).Nombre + ": EN VIVO");
            }
            else if (_modo == Modo.Demostracion)
                Estado(indice, "Vídeo " + (indice + 1) + ": REPRODUCIENDO");
        }

        private void ErrorDeReproduccion(int indice)
        {
            if (_modo == Modo.Demostracion)
                Estado(indice, "Vídeo " + (indice + 1) + ": error de reproducción");
            else if (_modo == Modo.Vigilancia)
            {
                // Algunos controladores aún devuelven IsPlaying=true brevemente tras un error.
                _canales[indice].ErrorReportado = true;
                _canales[indice].ProximoIntentoUtc = DateTime.UtcNow.AddSeconds(15);
                Estado(indice, Perfil(indice).Nombre + (_config.Reconectar ?
                    ": sin señal; se reintentará" : ": sin señal"));
            }
        }

        private void VerificarReconexion()
        {
            if (_modo != Modo.Vigilancia || !_config.Reconectar) return;
            var ahora = DateTime.UtcNow;
            for (int i = 0; i < 2; i++)
            {
                var canal = _canales[i];
                if ((canal.ErrorReportado || !canal.Reproductor.IsPlaying) &&
                    ahora >= canal.ProximoIntentoUtc)
                    IntentarCamara(i);
            }
        }

        private void IniciarDemo()
        {
            for (int i = 0; i < 2; i++)
            {
                if (File.Exists(_videosDemo[i])) continue;
                using (var selector = new OpenFileDialog())
                {
                    selector.Title = "Selecciona el vídeo " + (i + 1);
                    selector.Filter = "Vídeos (*.mp4;*.mkv;*.avi)|*.mp4;*.mkv;*.avi|Todos los archivos (*.*)|*.*";
                    selector.CheckFileExists = true;
                    if (selector.ShowDialog(this) != DialogResult.OK) return;
                    _videosDemo[i] = selector.FileName;
                }
            }
            DetenerTodo();
            _modo = Modo.Demostracion;
            _informacion.Text = "Prueba local: dos vídeos, sin conexión a cámaras ni uso de contraseñas.";
            for (int i = 0; i < 2; i++)
            {
                Estado(i, "Vídeo " + (i + 1) + ": cargando...");
                try
                {
                    using (var medio = new Media(_vlc, Path.GetFullPath(_videosDemo[i]), FromType.FromPath))
                        _canales[i].Reproductor.Play(medio);
                }
                catch (Exception ex)
                {
                    Estado(i, "Vídeo " + (i + 1) + ": error (" + ex.GetType().Name + ")");
                }
            }
        }

        private void VideoTerminado(int indice)
        {
            if (_modo != Modo.Demostracion) return;
            try
            {
                _canales[indice].Reproductor.Stop();
                _canales[indice].Reproductor.Play();
            }
            catch (Exception)
            {
                Estado(indice, "Vídeo " + (indice + 1) + ": terminó; pulsa Probar dos vídeos");
            }
        }

        private void DetenerTodo()
        {
            _modo = Modo.Ninguno;
            foreach (var canal in _canales)
            {
                canal.ProximoIntentoUtc = DateTime.MaxValue;
                canal.ErrorReportado = false;
                canal.Reproductor.Stop();
            }
            if (!_cerrando)
            {
                MostrarEstadosIniciales();
                _informacion.Text = "Detenido · Pulsa Iniciar vigilancia para ver ambas cámaras.";
            }
        }

        private void AbrirAjustes()
        {
            using (var ajustes = new VentanaAjustes(_config))
            {
                if (ajustes.ShowDialog(this) != DialogResult.OK) return;
                DetenerTodo();
                _config = ajustes.Resultado;
                MostrarEstadosIniciales();
                _informacion.Text = "Configuración guardada. Pulsa Iniciar vigilancia para usar los perfiles.";
            }
        }

        private void AlternarPantallaCompleta()
        {
            _pantallaCompleta = !_pantallaCompleta;
            if (_pantallaCompleta)
            {
                _panelControles.Visible = false;
                _raiz.RowStyles[0].Height = 0;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.Sizable;
                _raiz.RowStyles[0].Height = AltoControles;
                _panelControles.Visible = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _cerrando = true;
            _vigilante.Stop();
            _vigilante.Dispose();
            DetenerTodo();
            foreach (var canal in _canales)
            {
                canal.Vista.MediaPlayer = null;
                canal.Reproductor.Dispose();
            }
            _vlc.Dispose();
            base.OnFormClosed(e);
        }
    }
}
