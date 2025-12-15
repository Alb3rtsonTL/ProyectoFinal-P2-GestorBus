using CapaEntidades;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormPrincipal : Form
    {
        // Variable para rastrear el estado del formulario
        private FormWindowState estadoAnterior;

        // Constante para permitir arrastrar la ventana
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private Usuario _usuarioActual;
        private Form formularioActual = null;

        public FormPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            // Mostrar información del usuario 
            lblUsuarioActual.Text = $"Usuario: {_usuarioActual.NombreUsuario} ({_usuarioActual.TipoUsuario})";

            // Configurar permisos según tipo de usuario
            ConfigurarPermisos();

            // Centrar formulario
            this.CenterToScreen();
        }

        private void ConfigurarPermisos()
        {
            bool esAdministrador = _usuarioActual.EsAdministrador();

            // Los administradores tienen acceso a todo
            // Los usuarios genéricos solo pueden hacer asignaciones
            btnChoferes.Enabled = esAdministrador;
            btnAutobuses.Enabled = esAdministrador;
            btnRutas.Enabled = esAdministrador;
            btnAsignaciones.Enabled = true; // Ambos pueden asignar

            // Cambiar color si está deshabilitado
            if (!esAdministrador)
            {
                btnChoferes.BackColor = System.Drawing.Color.Gray;
                btnAutobuses.BackColor = System.Drawing.Color.Gray;
                btnRutas.BackColor = System.Drawing.Color.Gray;
            }
        }

        /// <summary>
        /// Método genérico para abrir cualquier formulario hijo dentro de pnlContend
        /// </summary>
        private void AbrirFormularioHijo(Form formularioHijo)
        {
            // Si hay un formulario abierto, cerrarlo primero
            if (formularioActual != null)
            {
                formularioActual.Close();
            }

            // Ocultar el menú
            OcultarMenu();

            // Configurar el formulario hijo
            formularioActual = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            // Agregar el formulario al panel
            pnlContend.Controls.Add(formularioHijo);
            pnlContend.Tag = formularioHijo;
            formularioHijo.BringToFront();

            // Suscribirse al evento de cierre
            formularioHijo.FormClosed += FormularioHijo_FormClosed;

            // Mostrar el formulario
            formularioHijo.Show();
        }

        /// <summary>
        /// Evento que se ejecuta cuando se cierra un formulario hijo
        /// </summary>
        private void FormularioHijo_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Limpiar el formulario actual
            if (formularioActual != null)
            {
                pnlContend.Controls.Remove(formularioActual);
                formularioActual = null;
            }

            // Mostrar el menú nuevamente
            MostrarMenu();
        }

        /// <summary>
        /// Oculta los botones del menú
        /// </summary>
        private void OcultarMenu()
        {
            lblMenu.Visible = false;
            btnChoferes.Visible = false;
            btnAutobuses.Visible = false;
            btnRutas.Visible = false;
            btnAsignaciones.Visible = false;
            btnSalir.Visible = false;
        }

        /// <summary>
        /// Muestra los botones del menú
        /// </summary>
        private void MostrarMenu()
        {
            lblMenu.Visible = true;
            btnChoferes.Visible = true;
            btnAutobuses.Visible = true;
            btnRutas.Visible = true;
            btnAsignaciones.Visible = true;
            btnSalir.Visible = true;
        }

        private void btnChoferes_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormChoferes());
        }

        private void btnAutobuses_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormAutobuses());
        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormRutas());
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormAsignaciones());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnMaximice_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void btnMinimice_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pnlTopbar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}