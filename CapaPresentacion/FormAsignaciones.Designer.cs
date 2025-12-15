namespace CapaPresentacion
{
    partial class FormAsignaciones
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
            lblTitulo = new Label();
            groupBox1 = new GroupBox();
            lblDisponibilidad = new Label();
            cboRuta = new ComboBox();
            label3 = new Label();
            cboAutobus = new ComboBox();
            label2 = new Label();
            cboChofer = new ComboBox();
            label1 = new Label();
            dgvAsignaciones = new DataGridView();
            btnNuevo = new Button();
            btnAsignar = new Button();
            btnFinalizar = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            lblTotal = new Label();
            chkSoloActivas = new CheckBox();
            checkBox1 = new CheckBox();
            label4 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.FromArgb(46, 204, 113);
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(884, 69);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📋 ASIGNACIONES - CHOFER | AUTOBÚS | RUTA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblDisponibilidad);
            groupBox1.Controls.Add(cboRuta);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboAutobus);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboChofer);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.ImeMode = ImeMode.On;
            groupBox1.Location = new Point(14, 82);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(858, 149);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nueva Asignación (Solo elementos DISPONIBLES)";
            // 
            // lblDisponibilidad
            // 
            lblDisponibilidad.AutoSize = true;
            lblDisponibilidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDisponibilidad.ForeColor = Color.FromArgb(41, 128, 185);
            lblDisponibilidad.Location = new Point(35, 111);
            lblDisponibilidad.Margin = new Padding(4, 0, 4, 0);
            lblDisponibilidad.Name = "lblDisponibilidad";
            lblDisponibilidad.Size = new Size(284, 15);
            lblDisponibilidad.TabIndex = 6;
            lblDisponibilidad.Text = "Disponibles → Choferes: 0 | Autobuses: 0 | Rutas: 0";
            // 
            // cboRuta
            // 
            cboRuta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRuta.Font = new Font("Segoe UI", 10F);
            cboRuta.FormattingEnabled = true;
            cboRuta.Location = new Point(561, 69);
            cboRuta.Margin = new Padding(4, 3, 4, 3);
            cboRuta.Name = "cboRuta";
            cboRuta.Size = new Size(267, 25);
            cboRuta.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(561, 40);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(40, 19);
            label3.TabIndex = 4;
            label3.Text = "Ruta:";
            // 
            // cboAutobus
            // 
            cboAutobus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAutobus.Font = new Font("Segoe UI", 10F);
            cboAutobus.FormattingEnabled = true;
            cboAutobus.Location = new Point(286, 69);
            cboAutobus.Margin = new Padding(4, 3, 4, 3);
            cboAutobus.Name = "cboAutobus";
            cboAutobus.Size = new Size(267, 25);
            cboAutobus.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(286, 40);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(64, 19);
            label2.TabIndex = 2;
            label2.Text = "Autobús:";
            // 
            // cboChofer
            // 
            cboChofer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChofer.Font = new Font("Segoe UI", 10F);
            cboChofer.FormattingEnabled = true;
            cboChofer.Location = new Point(35, 69);
            cboChofer.Margin = new Padding(4, 3, 4, 3);
            cboChofer.Name = "cboChofer";
            cboChofer.Size = new Size(243, 25);
            cboChofer.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(35, 40);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(53, 19);
            label1.TabIndex = 0;
            label1.Text = "Chofer:";
            // 
            // dgvAsignaciones
            // 
            dgvAsignaciones.AllowUserToAddRows = false;
            dgvAsignaciones.AllowUserToDeleteRows = false;
            dgvAsignaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsignaciones.BackgroundColor = Color.White;
            dgvAsignaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignaciones.Location = new Point(13, 303);
            dgvAsignaciones.Margin = new Padding(4, 3, 4, 3);
            dgvAsignaciones.MultiSelect = false;
            dgvAsignaciones.Name = "dgvAsignaciones";
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.Size = new Size(858, 248);
            dgvAsignaciones.TabIndex = 2;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(52, 152, 219);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(13, 247);
            btnNuevo.Margin = new Padding(4, 3, 4, 3);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(190, 50);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "🔄 Recargar Disponibles";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnAsignar
            // 
            btnAsignar.BackColor = Color.FromArgb(46, 204, 113);
            btnAsignar.Cursor = Cursors.Hand;
            btnAsignar.FlatStyle = FlatStyle.Flat;
            btnAsignar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAsignar.ForeColor = Color.White;
            btnAsignar.Location = new Point(211, 247);
            btnAsignar.Margin = new Padding(4, 3, 4, 3);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(165, 50);
            btnAsignar.TabIndex = 4;
            btnAsignar.Text = "✅ Crear Asignación";
            btnAsignar.UseVisualStyleBackColor = false;
            btnAsignar.Click += btnAsignar_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.FromArgb(231, 76, 60);
            btnFinalizar.Cursor = Cursors.Hand;
            btnFinalizar.FlatStyle = FlatStyle.Flat;
            btnFinalizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFinalizar.ForeColor = Color.White;
            btnFinalizar.Location = new Point(384, 247);
            btnFinalizar.Margin = new Padding(4, 3, 4, 3);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(188, 50);
            btnFinalizar.TabIndex = 5;
            btnFinalizar.Text = "⛔ Finalizar Asignación";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(241, 196, 15);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(580, 247);
            btnActualizar.Margin = new Padding(4, 3, 4, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 50);
            btnActualizar.TabIndex = 6;
            btnActualizar.Text = "🔄 Actualizar Todo";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 73, 94);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(738, 247);
            btnCerrar.Margin = new Padding(4, 3, 4, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(133, 50);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "🚪 Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(23, 692);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(168, 19);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Total de asignaciones: 0";
            // 
            // chkSoloActivas
            // 
            chkSoloActivas.AutoSize = true;
            chkSoloActivas.Checked = true;
            chkSoloActivas.CheckState = CheckState.Checked;
            chkSoloActivas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkSoloActivas.Location = new Point(657, 692);
            chkSoloActivas.Margin = new Padding(4, 3, 4, 3);
            chkSoloActivas.Name = "chkSoloActivas";
            chkSoloActivas.Size = new Size(134, 23);
            chkSoloActivas.TabIndex = 9;
            chkSoloActivas.Text = "✅ Solo Activas";
            chkSoloActivas.UseVisualStyleBackColor = true;
            chkSoloActivas.CheckedChanged += chkSoloActivas_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            checkBox1.Location = new Point(738, 552);
            checkBox1.Margin = new Padding(4, 3, 4, 3);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(134, 23);
            checkBox1.TabIndex = 11;
            checkBox1.Text = "✅ Solo Activas";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(13, 554);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(168, 19);
            label4.TabIndex = 10;
            label4.Text = "Total de asignaciones: 0";
            // 
            // FormAsignaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 582);
            Controls.Add(checkBox1);
            Controls.Add(label4);
            Controls.Add(chkSoloActivas);
            Controls.Add(lblTotal);
            Controls.Add(btnCerrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnFinalizar);
            Controls.Add(btnAsignar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvAsignaciones);
            Controls.Add(groupBox1);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormAsignaciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Asignaciones";
            Load += FormAsignaciones_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDisponibilidad;
        private System.Windows.Forms.ComboBox cboRuta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboAutobus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboChofer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnAsignar;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.CheckBox chkSoloActivas;
        private CheckBox checkBox1;
        private Label label4;
    }
}