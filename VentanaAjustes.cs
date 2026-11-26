using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisorDualTapo
{
    public sealed class VentanaAjustes : Form
    {
        private readonly ConfiguracionVisor _original;
        private readonly TextBox[] _nombres = new TextBox[2];
        private readonly TextBox[] _ips = new TextBox[2];
        private readonly TextBox[] _usuarios = new TextBox[2];
        private readonly TextBox[] _claves = new TextBox[2];
        private readonly ComboBox[] _calidades = new ComboBox[2];
        private readonly CheckBox _reconectar;
        private readonly CheckBox _inicioWindows;
        private readonly CheckBox _reproducirAlAbrir;
        private readonly CheckBox _completaAlAbrir;
        public ConfiguracionVisor Resultado { get; private set; }

        public VentanaAjustes(ConfiguracionVisor original)
        {
            _original = original.Copiar();
            Text = "Configuración del técnico - Visor Dual Tapo";
            ClientSize = new Size(940, 580);
            MinimumSize = new Size(790, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(28, 39, 53);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.Sizable;

            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Padding = new Padding(12), Margin = Padding.Empty,
                BackColor = BackColor
            };
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 57));
            Controls.Add(raiz);

            raiz.Controls.Add(new Label
            {
                Text = "Configuración inicial (solo una vez). Deja la contraseña vacía si deseas conservar la ya guardada.",
                AutoSize = false, Dock = DockStyle.Fill,
                ForeColor = Color.WhiteSmoke, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            var camaras = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            camaras.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            camaras.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            camaras.Controls.Add(CrearEditorCamara(0, _original.Camara1), 0, 0);
            camaras.Controls.Add(CrearEditorCamara(1, _original.Camara2), 1, 0);
            raiz.Controls.Add(camaras, 0, 1);

            var opciones = new GroupBox
            {
                Text = "Comportamiento de la aplicación", Dock = DockStyle.Fill,
                ForeColor = Color.White, Padding = new Padding(9)
            };
            var grillaOpciones = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            grillaOpciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grillaOpciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grillaOpciones.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grillaOpciones.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            _reconectar = CrearCasilla("Reconectar cámaras al perder la señal", _original.Reconectar);
            _inicioWindows = CrearCasilla("Abrir programa al iniciar sesión en Windows", _original.IniciarConWindows);
            _reproducirAlAbrir = CrearCasilla("Iniciar vigilancia automáticamente al abrir", _original.ReproducirAlAbrir);
            _completaAlAbrir = CrearCasilla("Abrir a pantalla completa", _original.PantallaCompletaAlAbrir);
            grillaOpciones.Controls.Add(_reconectar, 0, 0);
            grillaOpciones.Controls.Add(_inicioWindows, 1, 0);
            grillaOpciones.Controls.Add(_reproducirAlAbrir, 0, 1);
            grillaOpciones.Controls.Add(_completaAlAbrir, 1, 1);
            opciones.Controls.Add(grillaOpciones);
            raiz.Controls.Add(opciones, 0, 2);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, WrapContents = false,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(4, 9, 2, 0)
            };
            var guardar = Boton("Guardar configuración", 215);
            var cancelar = Boton("Cancelar", 125);
            guardar.Click += (s, e) => Guardar();
            cancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            acciones.Controls.Add(guardar);
            acciones.Controls.Add(cancelar);
            raiz.Controls.Add(acciones, 0, 3);
            AcceptButton = guardar;
            CancelButton = cancelar;
        }

        private Control CrearEditorCamara(int indice, PerfilCamara perfil)
        {
            var grupo = new GroupBox
            {
                Text = "Cámara " + (indice + 1), Dock = DockStyle.Fill,
                ForeColor = Color.White, Padding = new Padding(8), Margin = new Padding(5)
            };
            var campos = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int f = 0; f < 5; f++) campos.RowStyles.Add(new RowStyle(SizeType.Percent, 17));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
            _nombres[indice] = Texto(campos, 0, "Nombre visible", perfil.Nombre, false);
            _ips[indice] = Texto(campos, 1, "IP local / host", perfil.Ip, false);
            _usuarios[indice] = Texto(campos, 2, "Usuario RTSP", perfil.Usuario, false);
            _claves[indice] = Texto(campos, 3, "Contraseña RTSP", "", true);
            var etiquetaCalidad = new Label
            {
                Text = "Calidad", Dock = DockStyle.Fill, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };
            campos.Controls.Add(etiquetaCalidad, 0, 4);
            var calidad = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            calidad.Items.Add("Baja (stream2) - recomendada");
            calidad.Items.Add("Alta (stream1) - requiere más recursos");
            calidad.SelectedIndex = perfil.Calidad == 1 ? 1 : 0;
            _calidades[indice] = calidad;
            campos.Controls.Add(calidad, 1, 4);
            var ayuda = new Label
            {
                Text = "Contraseña " + (string.IsNullOrEmpty(perfil.ClaveCifrada) ? "pendiente" : "ya protegida") +
                    " · Se utiliza el puerto RTSP 554",
                Dock = DockStyle.Fill, ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleLeft
            };
            campos.SetColumnSpan(ayuda, 2);
            campos.Controls.Add(ayuda, 0, 5);
            grupo.Controls.Add(campos);
            return grupo;
        }

        private static TextBox Texto(TableLayoutPanel tabla, int fila, string etiqueta, string valor, bool clave)
        {
            tabla.Controls.Add(new Label
            {
                Text = etiqueta, Dock = DockStyle.Fill, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, fila);
            var campo = new TextBox
            {
                Dock = DockStyle.Fill, Text = valor,
                UseSystemPasswordChar = clave, Font = new Font("Segoe UI", 10)
            };
            tabla.Controls.Add(campo, 1, fila);
            return campo;
        }

        private static CheckBox CrearCasilla(string titulo, bool valor)
        {
            return new CheckBox
            {
                Text = titulo, Checked = valor, Dock = DockStyle.Fill,
                AutoSize = false, ForeColor = Color.White
            };
        }

        private static Button Boton(string texto, int ancho)
        {
            var b = new Button
            {
                Text = texto, Width = ancho, Height = 38,
                BackColor = Color.FromArgb(67, 108, 151), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(122, 158, 192);
            return b;
        }

        private static void Validar(PerfilCamara camara)
        {
            bool alguno = !string.IsNullOrWhiteSpace(camara.Ip) ||
                !string.IsNullOrWhiteSpace(camara.Usuario) ||
                !string.IsNullOrWhiteSpace(camara.ClaveCifrada);
            if (!alguno) return; // Permite guardar opciones durante la prueba local.
            if (!camara.Completo)
                throw new ArgumentException("Completa la IP, el usuario y la contraseña de " + camara.Nombre + ".");
            var tipo = Uri.CheckHostName(camara.Ip);
            if (tipo != UriHostNameType.IPv4 && tipo != UriHostNameType.Dns)
                throw new ArgumentException("Escribe solo la IP o el nombre local de " + camara.Nombre +
                    ", sin rtsp://, puerto ni ruta.");
        }

        private void Guardar()
        {
            try
            {
                var nuevo = _original.Copiar();
                var perfiles = new[] { nuevo.Camara1, nuevo.Camara2 };
                for (int i = 0; i < 2; i++)
                {
                    var perfil = perfiles[i];
                    perfil.Nombre = _nombres[i].Text.Trim();
                    if (perfil.Nombre.Length == 0) perfil.Nombre = "Cámara " + (i + 1);
                    perfil.Ip = _ips[i].Text.Trim();
                    perfil.Usuario = _usuarios[i].Text.Trim();
                    perfil.Calidad = _calidades[i].SelectedIndex == 1 ? 1 : 2;
                    if (_claves[i].Text.Length > 0)
                        perfil.ClaveCifrada = AlmacenConfiguracion.Cifrar(_claves[i].Text);
                    Validar(perfil);
                }
                nuevo.Reconectar = _reconectar.Checked;
                nuevo.IniciarConWindows = _inicioWindows.Checked;
                nuevo.ReproducirAlAbrir = _reproducirAlAbrir.Checked;
                nuevo.PantallaCompletaAlAbrir = _completaAlAbrir.Checked;
                if (nuevo.ReproducirAlAbrir && !nuevo.CamarasCompletas)
                    throw new ArgumentException("Para iniciar vigilancia automáticamente debes configurar ambas cámaras.");

                bool inicioAnterior = InicioWindows.EstaHabilitado();
                try
                {
                    InicioWindows.Configurar(nuevo.IniciarConWindows);
                    AlmacenConfiguracion.Guardar(nuevo);
                }
                catch
                {
                    try { InicioWindows.Configurar(inicioAnterior); } catch { }
                    throw;
                }
                Resultado = nuevo;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Mensajes de validación controlados; ninguna contraseña se incluye en la excepción.
                string mensaje = ex is ArgumentException ? ex.Message :
                    "No se pudo guardar la configuración (" + ex.GetType().Name + "). " +
                    "Comprueba los permisos y el usuario actual de Windows.";
                MessageBox.Show(mensaje, "Revisar ajustes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
