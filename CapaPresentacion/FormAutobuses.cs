using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormAutobuses : Form
    {
        private AutobusNegocio _autobusNegocio;
        private int _autobusSeleccionadoID = 0;

        public FormAutobuses()
        {
            InitializeComponent();
            _autobusNegocio = new AutobusNegocio();
        }

        private void FormAutobuses_Load(object sender, EventArgs e)
        {
            CargarAutobuses();
            LimpiarCampos();
            CargarAnios();
        }

        private void CargarAnios()
        {
            // Cargar años desde 1995 hasta el próximo año
            cboAnio.Items.Clear();
            int anioActual = DateTime.Now.Year;
            for (int i = anioActual + 1; i >= 1995; i--)
            {
                cboAnio.Items.Add(i);
            }
            cboAnio.SelectedIndex = 1; // Año actual
        }

        private void CargarAutobuses()
        {
            try
            {
                List<Autobus> autobuses = _autobusNegocio.ObtenerTodos();
                dgvAutobuses.DataSource = autobuses;

                if (dgvAutobuses.Columns.Count > 0)
                {
                    dgvAutobuses.Columns["AutobusID"].HeaderText = "ID";
                    dgvAutobuses.Columns["AutobusID"].Width = 50;
                    dgvAutobuses.Columns["Marca"].Width = 100;
                    dgvAutobuses.Columns["Modelo"].Width = 100;
                    dgvAutobuses.Columns["Placa"].Width = 100;
                    dgvAutobuses.Columns["Color"].Width = 100;
                    dgvAutobuses.Columns["Anio"].HeaderText = "Año";
                    dgvAutobuses.Columns["Anio"].Width = 70;
                    dgvAutobuses.Columns["Disponible"].Width = 80;
                    dgvAutobuses.Columns["FechaRegistro"].HeaderText = "Fecha Registro";
                    dgvAutobuses.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    dgvAutobuses.Columns["DescripcionCompleta"].Visible = false;
                    dgvAutobuses.Columns["Antiguedad"].Visible = false;
                }

                lblTotal.Text = $"Total de autobuses: {autobuses.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar autobuses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            _autobusSeleccionadoID = 0;
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();
            txtColor.Clear();
            if (cboAnio.Items.Count > 0)
                cboAnio.SelectedIndex = 1;

            btnGuardar.Text = "💾 Guardar";
            btnCancelar.Enabled = false;
            txtMarca.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            btnCancelar.Enabled = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MessageBox.Show("Ingrese la marca del autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMarca.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtModelo.Text))
                {
                    MessageBox.Show("Ingrese el modelo del autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtModelo.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                {
                    MessageBox.Show("Ingrese la placa del autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPlaca.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtColor.Text))
                {
                    MessageBox.Show("Ingrese el color del autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtColor.Focus();
                    return;
                }

                if (cboAnio.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione el año del autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboAnio.Focus();
                    return;
                }

                Autobus autobus = new Autobus
                {
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    Placa = txtPlaca.Text.Trim().ToUpper(),
                    Color = txtColor.Text.Trim(),
                    Anio = Convert.ToInt32(cboAnio.SelectedItem)
                };

                if (_autobusSeleccionadoID == 0)
                {
                    int id = _autobusNegocio.Insertar(autobus);
                    MessageBox.Show("Autobús registrado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    autobus.AutobusID = _autobusSeleccionadoID;
                    _autobusNegocio.Actualizar(autobus);
                    MessageBox.Show("Autobús actualizado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarAutobuses();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvAutobuses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un autobús para editar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvAutobuses.SelectedRows[0];

            _autobusSeleccionadoID = Convert.ToInt32(fila.Cells["AutobusID"].Value);
            txtMarca.Text = fila.Cells["Marca"].Value.ToString();
            txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
            txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
            txtColor.Text = fila.Cells["Color"].Value.ToString();
            cboAnio.SelectedItem = Convert.ToInt32(fila.Cells["Anio"].Value);

            btnGuardar.Text = "💾 Actualizar";
            btnCancelar.Enabled = true;
            txtMarca.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAutobuses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un autobús para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este autobús?", "Confirmar Eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int autobusID = Convert.ToInt32(dgvAutobuses.SelectedRows[0].Cells["AutobusID"].Value);
                    _autobusNegocio.Eliminar(autobusID);

                    MessageBox.Show("Autobús eliminado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarAutobuses();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPlaca_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras, números y backspace
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtPlaca_TextChanged(object sender, EventArgs e)
        {
            // Convertir a mayúsculas automáticamente
            int cursorPos = txtPlaca.SelectionStart;
            txtPlaca.Text = txtPlaca.Text.ToUpper();
            txtPlaca.SelectionStart = cursorPos;
        }

        private void dgvAutobuses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }
    }
}