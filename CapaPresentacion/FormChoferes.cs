using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormChoferes : Form
    {
        private ChoferNegocio _choferNegocio;
        private int _choferSeleccionadoID = 0;

        public FormChoferes()
        {
            InitializeComponent();
            _choferNegocio = new ChoferNegocio();
        }

        private void FormChoferes_Load(object sender, EventArgs e)
        {
            CargarChoferes();
            LimpiarCampos();
        }

        private void CargarChoferes()
        {
            try
            {
                List<Chofer> choferes = _choferNegocio.ObtenerTodos();
                dgvChoferes.DataSource = choferes;

                // Configurar columnas
                if (dgvChoferes.Columns.Count > 0)
                {
                    dgvChoferes.Columns["ChoferID"].HeaderText = "ID";
                    dgvChoferes.Columns["ChoferID"].Width = 50;
                    dgvChoferes.Columns["Nombre"].Width = 120;
                    dgvChoferes.Columns["Apellido"].Width = 120;
                    dgvChoferes.Columns["FechaNacimiento"].HeaderText = "Fecha Nac.";
                    dgvChoferes.Columns["FechaNacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvChoferes.Columns["Cedula"].HeaderText = "Cédula";
                    dgvChoferes.Columns["Cedula"].Width = 120;
                    dgvChoferes.Columns["Disponible"].Width = 80;
                    dgvChoferes.Columns["FechaRegistro"].HeaderText = "Fecha Registro";
                    dgvChoferes.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    // Ocultar propiedades calculadas
                    dgvChoferes.Columns["NombreCompleto"].Visible = false;
                    dgvChoferes.Columns["Edad"].Visible = false;
                }

                lblTotal.Text = $"Total de choferes: {choferes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar choferes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            _choferSeleccionadoID = 0;
            txtNombre.Clear();
            txtApellido.Clear();
            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-25);
            txtCedula.Clear();

            btnGuardar.Text = "💾 Guardar";
            btnCancelar.Enabled = false;
            txtNombre.Focus();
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
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingrese el nombre del chofer.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellido.Text))
                {
                    MessageBox.Show("Ingrese el apellido del chofer.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApellido.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCedula.Text))
                {
                    MessageBox.Show("Ingrese la cédula del chofer.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCedula.Focus();
                    return;
                }

                // Crear objeto chofer
                Chofer chofer = new Chofer
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    FechaNacimiento = dtpFechaNacimiento.Value,
                    Cedula = txtCedula.Text.Trim()
                };

                // Insertar o actualizar
                if (_choferSeleccionadoID == 0)
                {
                    // Insertar nuevo
                    int id = _choferNegocio.Insertar(chofer);
                    MessageBox.Show("Chofer registrado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Actualizar existente
                    chofer.ChoferID = _choferSeleccionadoID;
                    _choferNegocio.Actualizar(chofer);
                    MessageBox.Show("Chofer actualizado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarChoferes();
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
            if (dgvChoferes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un chofer para editar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvChoferes.SelectedRows[0];

            _choferSeleccionadoID = Convert.ToInt32(fila.Cells["ChoferID"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
            dtpFechaNacimiento.Value = Convert.ToDateTime(fila.Cells["FechaNacimiento"].Value);
            txtCedula.Text = fila.Cells["Cedula"].Value.ToString();

            btnGuardar.Text = "💾 Actualizar";
            btnCancelar.Enabled = true;
            txtNombre.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvChoferes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un chofer para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este chofer?", "Confirmar Eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int choferID = Convert.ToInt32(dgvChoferes.SelectedRows[0].Cells["ChoferID"].Value);
                    _choferNegocio.Eliminar(choferID);

                    MessageBox.Show("Chofer eliminado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarChoferes();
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

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir números y guiones
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void dgvChoferes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }
    }
}