namespace CapaPresentacion
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            lblUsuarioActual = new Label();
            lblStatus = new Label();
            pnlWindowsOptions = new Panel();
            btnMinimice = new Button();
            btnExit = new Button();
            btnAppName = new Button();
            pnlTopbar = new Panel();
            pnlContend = new Panel();
            lblMenu = new Label();
            btnChoferes = new Button();
            btnSalir = new Button();
            btnAutobuses = new Button();
            btnAsignaciones = new Button();
            btnRutas = new Button();
            pnlWindowsOptions.SuspendLayout();
            pnlTopbar.SuspendLayout();
            pnlContend.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.BackColor = Color.FromArgb(52, 73, 94);
            lblUsuarioActual.Dock = DockStyle.Bottom;
            lblUsuarioActual.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuarioActual.ForeColor = Color.White;
            lblUsuarioActual.Location = new Point(0, 665);
            lblUsuarioActual.Margin = new Padding(4, 0, 4, 0);
            lblUsuarioActual.Name = "lblUsuarioActual";
            lblUsuarioActual.Padding = new Padding(12, 0, 0, 0);
            lblUsuarioActual.Size = new Size(900, 35);
            lblUsuarioActual.TabIndex = 1;
            lblUsuarioActual.Text = "Usuario: ";
            lblUsuarioActual.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.WhiteSmoke;
            lblStatus.Location = new Point(206, 9);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(295, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Sistema de Control de Autobuses";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlWindowsOptions
            // 
            pnlWindowsOptions.Controls.Add(btnMinimice);
            pnlWindowsOptions.Controls.Add(btnExit);
            pnlWindowsOptions.Dock = DockStyle.Right;
            pnlWindowsOptions.Location = new Point(818, 0);
            pnlWindowsOptions.Margin = new Padding(0);
            pnlWindowsOptions.Name = "pnlWindowsOptions";
            pnlWindowsOptions.Padding = new Padding(4);
            pnlWindowsOptions.Size = new Size(82, 44);
            pnlWindowsOptions.TabIndex = 5;
            // 
            // btnMinimice
            // 
            btnMinimice.BackColor = Color.Transparent;
            btnMinimice.BackgroundImage = (Image)resources.GetObject("btnMinimice.BackgroundImage");
            btnMinimice.BackgroundImageLayout = ImageLayout.Center;
            btnMinimice.Dock = DockStyle.Right;
            btnMinimice.FlatAppearance.BorderSize = 0;
            btnMinimice.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 12, 22);
            btnMinimice.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 54, 97);
            btnMinimice.FlatStyle = FlatStyle.Flat;
            btnMinimice.Location = new Point(6, 4);
            btnMinimice.Name = "btnMinimice";
            btnMinimice.Size = new Size(36, 36);
            btnMinimice.TabIndex = 5;
            btnMinimice.UseVisualStyleBackColor = false;
            btnMinimice.Click += btnMinimice_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Transparent;
            btnExit.BackgroundImage = (Image)resources.GetObject("btnExit.BackgroundImage");
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 128, 128);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 54, 97);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(42, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(36, 36);
            btnExit.TabIndex = 3;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnAppName
            // 
            btnAppName.BackgroundImageLayout = ImageLayout.Center;
            btnAppName.Dock = DockStyle.Left;
            btnAppName.FlatAppearance.BorderColor = Color.FromArgb(10, 26, 47);
            btnAppName.FlatAppearance.BorderSize = 0;
            btnAppName.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 43, 70);
            btnAppName.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 54, 97);
            btnAppName.FlatStyle = FlatStyle.Flat;
            btnAppName.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAppName.ForeColor = Color.WhiteSmoke;
            btnAppName.Image = (Image)resources.GetObject("btnAppName.Image");
            btnAppName.ImageAlign = ContentAlignment.MiddleLeft;
            btnAppName.Location = new Point(0, 0);
            btnAppName.Name = "btnAppName";
            btnAppName.Size = new Size(200, 44);
            btnAppName.TabIndex = 20;
            btnAppName.Text = "Gestor Bus    ";
            btnAppName.TextAlign = ContentAlignment.MiddleRight;
            btnAppName.UseVisualStyleBackColor = false;
            // 
            // pnlTopbar
            // 
            pnlTopbar.BackColor = Color.FromArgb(10, 26, 47);
            pnlTopbar.Controls.Add(btnAppName);
            pnlTopbar.Controls.Add(pnlWindowsOptions);
            pnlTopbar.Controls.Add(lblStatus);
            pnlTopbar.Dock = DockStyle.Top;
            pnlTopbar.Location = new Point(0, 0);
            pnlTopbar.Margin = new Padding(0);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(900, 44);
            pnlTopbar.TabIndex = 8;
            pnlTopbar.MouseDown += pnlTopbar_MouseDown;
            // 
            // pnlContend
            // 
            pnlContend.BackColor = Color.FromArgb(37, 42, 53);
            pnlContend.Controls.Add(lblMenu);
            pnlContend.Controls.Add(btnChoferes);
            pnlContend.Controls.Add(btnSalir);
            pnlContend.Controls.Add(btnAutobuses);
            pnlContend.Controls.Add(btnAsignaciones);
            pnlContend.Controls.Add(btnRutas);
            pnlContend.Dock = DockStyle.Fill;
            pnlContend.Location = new Point(0, 44);
            pnlContend.Margin = new Padding(0);
            pnlContend.Name = "pnlContend";
            pnlContend.Size = new Size(900, 621);
            pnlContend.TabIndex = 9;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = Color.WhiteSmoke;
            lblMenu.Location = new Point(369, 88);
            lblMenu.Margin = new Padding(4, 0, 4, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(171, 25);
            lblMenu.TabIndex = 13;
            lblMenu.Text = "MENÚ PRINCIPAL";
            // 
            // btnChoferes
            // 
            btnChoferes.BackColor = Color.FromArgb(155, 89, 182);
            btnChoferes.Cursor = Cursors.Hand;
            btnChoferes.FlatStyle = FlatStyle.Flat;
            btnChoferes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChoferes.ForeColor = Color.White;
            btnChoferes.Location = new Point(160, 177);
            btnChoferes.Margin = new Padding(4, 3, 4, 3);
            btnChoferes.Name = "btnChoferes";
            btnChoferes.Size = new Size(257, 69);
            btnChoferes.TabIndex = 8;
            btnChoferes.Text = "👨‍✈️ Gestionar Choferes";
            btnChoferes.UseVisualStyleBackColor = false;
            btnChoferes.Click += btnChoferes_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(231, 76, 60);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(323, 408);
            btnSalir.Margin = new Padding(4, 3, 4, 3);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(257, 58);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "🚪 Cerrar Sesión";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnAutobuses
            // 
            btnAutobuses.BackColor = Color.FromArgb(52, 152, 219);
            btnAutobuses.Cursor = Cursors.Hand;
            btnAutobuses.FlatStyle = FlatStyle.Flat;
            btnAutobuses.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAutobuses.ForeColor = Color.White;
            btnAutobuses.Location = new Point(486, 177);
            btnAutobuses.Margin = new Padding(4, 3, 4, 3);
            btnAutobuses.Name = "btnAutobuses";
            btnAutobuses.Size = new Size(257, 69);
            btnAutobuses.TabIndex = 9;
            btnAutobuses.Text = "🚌 Gestionar Autobuses";
            btnAutobuses.UseVisualStyleBackColor = false;
            btnAutobuses.Click += btnAutobuses_Click;
            // 
            // btnAsignaciones
            // 
            btnAsignaciones.BackColor = Color.FromArgb(46, 204, 113);
            btnAsignaciones.Cursor = Cursors.Hand;
            btnAsignaciones.FlatStyle = FlatStyle.Flat;
            btnAsignaciones.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAsignaciones.ForeColor = Color.White;
            btnAsignaciones.Location = new Point(486, 281);
            btnAsignaciones.Margin = new Padding(4, 3, 4, 3);
            btnAsignaciones.Name = "btnAsignaciones";
            btnAsignaciones.Size = new Size(257, 69);
            btnAsignaciones.TabIndex = 11;
            btnAsignaciones.Text = "📋 Asignaciones";
            btnAsignaciones.UseVisualStyleBackColor = false;
            btnAsignaciones.Click += btnAsignaciones_Click;
            // 
            // btnRutas
            // 
            btnRutas.BackColor = Color.FromArgb(230, 126, 34);
            btnRutas.Cursor = Cursors.Hand;
            btnRutas.FlatStyle = FlatStyle.Flat;
            btnRutas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRutas.ForeColor = Color.White;
            btnRutas.Location = new Point(160, 281);
            btnRutas.Margin = new Padding(4, 3, 4, 3);
            btnRutas.Name = "btnRutas";
            btnRutas.Size = new Size(257, 69);
            btnRutas.TabIndex = 10;
            btnRutas.Text = "🗺️ Gestionar Rutas";
            btnRutas.UseVisualStyleBackColor = false;
            btnRutas.Click += btnRutas_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 700);
            Controls.Add(pnlContend);
            Controls.Add(pnlTopbar);
            Controls.Add(lblUsuarioActual);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Autobuses - Menú Principal";
            Load += FormPrincipal_Load;
            pnlWindowsOptions.ResumeLayout(false);
            pnlTopbar.ResumeLayout(false);
            pnlTopbar.PerformLayout();
            pnlContend.ResumeLayout(false);
            pnlContend.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Label lblUsuarioActual;
        private Label lblStatus;
        private Panel pnlWindowsOptions;
        private Button btnMinimice;
        private Button btnExit;
        private Button btnAppName;
        private Panel pnlTopbar;
        private Panel pnlContend;
        private Label lblMenu;
        private Button btnChoferes;
        private Button btnSalir;
        private Button btnAutobuses;
        private Button btnAsignaciones;
        private Button btnRutas;
    }
}