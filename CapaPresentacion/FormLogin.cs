using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormLogin : Form
    {
        // Variable para rastrear el estado del formulario
        private FormWindowState estadoAnterior;

        /// Importación de API de Windows para mover el formulario

        // Constante para permitir arrastrar la ventana
        public const int WM_NCLBUTTONDOWN = 0xA1;
        private Panel pnlUserIcon;
        private Button btnCancelar;
        private PictureBox ptrUser;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Label lblTitulo;
        private Button btnIngresar;
        private Label tlblTipoAPP;
        private PictureBox ptrLogo;
        private Label lblBus;
        private Button btnMostrarContraseña;
        private Label lblVersion;
        private Label label2;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        private UsuarioNegocio _usuarioNegocio;

        public FormLogin()
        {
            InitializeComponent();
            _usuarioNegocio = new UsuarioNegocio();

            txtContraseña.UseSystemPasswordChar = false;
            txtContraseña.PasswordChar = '•';
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FormLogin));
            pnlUserIcon = new Panel();
            lblVersion = new Label();
            lblBus = new Label();
            ptrLogo = new PictureBox();
            tlblTipoAPP = new Label();
            ptrUser = new PictureBox();
            btnCancelar = new Button();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            lblTitulo = new Label();
            btnIngresar = new Button();
            btnMostrarContraseña = new Button();
            label2 = new Label();
            pnlUserIcon.SuspendLayout();
            ((ISupportInitialize)ptrLogo).BeginInit();
            ((ISupportInitialize)ptrUser).BeginInit();
            SuspendLayout();
            // 
            // pnlUserIcon
            // 
            pnlUserIcon.BackColor = Color.FromArgb(37, 42, 53);
            pnlUserIcon.Controls.Add(label2);
            pnlUserIcon.Controls.Add(lblVersion);
            pnlUserIcon.Controls.Add(lblBus);
            pnlUserIcon.Controls.Add(ptrLogo);
            pnlUserIcon.Controls.Add(tlblTipoAPP);
            pnlUserIcon.Dock = DockStyle.Left;
            pnlUserIcon.Location = new Point(0, 0);
            pnlUserIcon.Margin = new Padding(0);
            pnlUserIcon.Name = "pnlUserIcon";
            pnlUserIcon.Size = new Size(301, 334);
            pnlUserIcon.TabIndex = 3;
            pnlUserIcon.MouseDown += pnlUserIcon_MouseDown;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.Transparent;
            lblVersion.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = SystemColors.ControlLight;
            lblVersion.Location = new Point(193, 255);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(36, 30);
            lblVersion.TabIndex = 28;
            lblVersion.Text = "v2";
            // 
            // lblBus
            // 
            lblBus.AutoSize = true;
            lblBus.BackColor = Color.Transparent;
            lblBus.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBus.ForeColor = Color.FromArgb(33, 165, 217);
            lblBus.Location = new Point(146, 255);
            lblBus.Name = "lblBus";
            lblBus.Size = new Size(47, 30);
            lblBus.TabIndex = 27;
            lblBus.Text = "Bus";
            // 
            // ptrLogo
            // 
            ptrLogo.Image = (Image)resources.GetObject("ptrLogo.Image");
            ptrLogo.Location = new Point(52, 56);
            ptrLogo.Name = "ptrLogo";
            ptrLogo.Size = new Size(200, 200);
            ptrLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            ptrLogo.TabIndex = 26;
            ptrLogo.TabStop = false;
            // 
            // tlblTipoAPP
            // 
            tlblTipoAPP.AutoSize = true;
            tlblTipoAPP.BackColor = Color.Transparent;
            tlblTipoAPP.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tlblTipoAPP.ForeColor = SystemColors.ControlLight;
            tlblTipoAPP.Location = new Point(77, 255);
            tlblTipoAPP.Name = "tlblTipoAPP";
            tlblTipoAPP.Size = new Size(77, 30);
            tlblTipoAPP.TabIndex = 25;
            tlblTipoAPP.Text = "Gestor";
            // 
            // ptrUser
            // 
            ptrUser.Image = (Image)resources.GetObject("ptrUser.Image");
            ptrUser.Location = new Point(393, 12);
            ptrUser.Name = "ptrUser";
            ptrUser.Size = new Size(138, 93);
            ptrUser.SizeMode = PictureBoxSizeMode.StretchImage;
            ptrUser.TabIndex = 5;
            ptrUser.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Transparent;
            btnCancelar.BackgroundImage = (Image)resources.GetObject("btnCancelar.BackgroundImage");
            btnCancelar.BackgroundImageLayout = ImageLayout.Center;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 128, 128);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 54, 97);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Location = new Point(573, 0);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(50, 48);
            btnCancelar.TabIndex = 4;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.AccessibleDescription = "Ingresa tu usuario";
            txtUsuario.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(331, 163);
            txtUsuario.Multiline = true;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Ingresa tu usuario";
            txtUsuario.Size = new Size(263, 30);
            txtUsuario.TabIndex = 5;
            txtUsuario.KeyPress += txtUsuario_KeyPress;
            // 
            // txtContraseña
            // 
            txtContraseña.AccessibleDescription = "Ingresa tu contraseña";
            txtContraseña.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtContraseña.Location = new Point(331, 208);
            txtContraseña.Multiline = true;
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '•';
            txtContraseña.PlaceholderText = "Ingresa tu contraseña";
            txtContraseña.Size = new Size(227, 30);
            txtContraseña.TabIndex = 6;
            txtContraseña.KeyPress += txtContraseña_KeyPress;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(380, 118);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(167, 30);
            lblTitulo.TabIndex = 7;
            lblTitulo.Text = "Inicio de  Sesión";
            // 
            // btnIngresar
            // 
            btnIngresar.Anchor = AnchorStyles.None;
            btnIngresar.BackColor = Color.FromArgb(0, 173, 239);
            btnIngresar.BackgroundImageLayout = ImageLayout.Center;
            btnIngresar.FlatAppearance.BorderColor = Color.FromArgb(10, 26, 47);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 150, 210);
            btnIngresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 180);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIngresar.ForeColor = Color.FromArgb(37, 42, 53);
            btnIngresar.ImageAlign = ContentAlignment.MiddleLeft;
            btnIngresar.Location = new Point(331, 255);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(263, 34);
            btnIngresar.TabIndex = 24;
            btnIngresar.Text = "Iniciar Sesión";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnMostrarContraseña
            // 
            btnMostrarContraseña.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMostrarContraseña.Location = new Point(564, 208);
            btnMostrarContraseña.Name = "btnMostrarContraseña";
            btnMostrarContraseña.Size = new Size(30, 30);
            btnMostrarContraseña.TabIndex = 25;
            btnMostrarContraseña.Text = "👁️";
            btnMostrarContraseña.TextAlign = ContentAlignment.TopCenter;
            btnMostrarContraseña.UseVisualStyleBackColor = true;
            btnMostrarContraseña.Click += btnMostrarPassword_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Silver;
            label2.Location = new Point(86, 295);
            label2.Name = "label2";
            label2.Size = new Size(130, 30);
            label2.TabIndex = 29;
            label2.Text = "Alb3rtsonTL";
            // 
            // FormLogin
            // 
            ClientSize = new Size(623, 334);
            Controls.Add(btnMostrarContraseña);
            Controls.Add(ptrUser);
            Controls.Add(pnlUserIcon);
            Controls.Add(btnIngresar);
            Controls.Add(lblTitulo);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormLogin_Load;
            MouseDown += FormLogin_MouseDown;
            pnlUserIcon.ResumeLayout(false);
            pnlUserIcon.PerformLayout();
            ((ISupportInitialize)ptrLogo).EndInit();
            ((ISupportInitialize)ptrUser).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }


        #region Eventos de Botones de Ventana
        /// <summary>
        /// Cierra la aplicación con confirmación
        /// </summary>
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar Salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        #endregion

        private void pnlUserIcon_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void FormLogin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Ingrese el nombre de usuario.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContraseña.Text))
                {
                    MessageBox.Show("Ingrese la contraseña.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseña.Focus();
                    return;
                }

                // Deshabilitar botón para evitar doble clic
                btnIngresar.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // Validar usuario
                Usuario usuario = _usuarioNegocio.ValidarUsuario(
                    txtUsuario.Text.Trim(),
                    txtContraseña.Text);

                if (usuario != null)
                {
                    // Login exitoso
                    MessageBox.Show($"¡Bienvenido {usuario.NombreUsuario}!", "Acceso Concedido",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Abrir formulario principal y pasar el usuario
                    FormPrincipal formPrincipal = new FormPrincipal(usuario);
                    formPrincipal.FormClosed += (s, args) =>
                    {
                        this.Show(); // volver al login al cerrar sesión
                    };

                    this.Hide();
                    formPrincipal.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Autenticación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContraseña.Clear();
                txtContraseña.Focus();
            }
            finally
            {
                btnIngresar.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir Enter para hacer login
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnIngresar_Click(sender, e);
            }
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir Enter para hacer login
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnIngresar_Click(sender, e);
            }
        }

        bool mostrandoContraseña;

        private void btnMostrarPassword_Click(object sender, EventArgs e)
        {
            if (mostrandoContraseña)
            {
                // Ocultar contraseña
                txtContraseña.UseSystemPasswordChar = false;
                txtContraseña.PasswordChar = '•';
                btnMostrarContraseña.Text = "👁️";
                mostrandoContraseña = false;
            }
            else
            {
                // Mostrar contraseña
                txtContraseña.UseSystemPasswordChar = false;
                txtContraseña.PasswordChar = '\0';  // \0 significa sin carácter
                btnMostrarContraseña.Text = "🔒";
                mostrandoContraseña = true;
            }
        }
    }
}