using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormRutas : Form
    {
        private RutaNegocio _rutaNegocio;
        private int _rutaSeleccionadaID = 0;

        public FormRutas()
        {
            InitializeComponent();
            _rutaNegocio = new RutaNegocio();
        }

        private void FormRutas_Load(object sender, EventArgs e)
        {
            CargarRutas();
            LimpiarCampos();
        }

        private void CargarRutas()
        {
            try
            {
                List<Ruta> rutas = _rutaNegocio.ObtenerTodos();
                dgvRutas.DataSource = rutas;

                if (dgvRutas.Columns.Count > 0)
                {
                    dgvRutas.Columns["RutaID"].HeaderText = "ID";
                    dgvRutas.Columns["RutaID"].Width = 50;
                    dgvRutas.Columns["NombreRuta"].HeaderText = "Nombre de Ruta";
                    dgvRutas.Columns["NombreRuta"].Width = 300;
                    dgvRutas.Columns["Disponible"].Width = 100;
                    dgvRutas.Columns["FechaCreacion"].HeaderText = "Fecha Creación";
                    dgvRutas.Columns["FechaCreacion"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                lblTotal.Text = $"Total de rutas: {rutas.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar rutas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            _rutaSeleccionadaID = 0;
            txtNombreRuta.Clear();
            btnGuardar.Text = "💾 Guardar";
            btnCancelar.Enabled = false;
            txtNombreRuta.Focus();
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
                if (string.IsNullOrWhiteSpace(txtNombreRuta.Text))
                {
                    MessageBox.Show("Ingrese el nombre de la ruta.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombreRuta.Focus();
                    return;
                }

                Ruta ruta = new Ruta
                {
                    NombreRuta = txtNombreRuta.Text.Trim()
                };

                if (_rutaSeleccionadaID == 0)
                {
                    int id = _rutaNegocio.Insertar(ruta);
                    MessageBox.Show("Ruta registrada exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ruta.RutaID = _rutaSeleccionadaID;
                    _rutaNegocio.Actualizar(ruta);
                    MessageBox.Show("Ruta actualizada exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarRutas();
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
            if (dgvRutas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una ruta para editar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvRutas.SelectedRows[0];

            _rutaSeleccionadaID = Convert.ToInt32(fila.Cells["RutaID"].Value);
            txtNombreRuta.Text = fila.Cells["NombreRuta"].Value.ToString();

            btnGuardar.Text = "💾 Actualizar";
            btnCancelar.Enabled = true;
            txtNombreRuta.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRutas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una ruta para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar esta ruta?", "Confirmar Eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int rutaID = Convert.ToInt32(dgvRutas.SelectedRows[0].Cells["RutaID"].Value);
                    _rutaNegocio.Eliminar(rutaID);

                    MessageBox.Show("Ruta eliminada exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarRutas();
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

        private void dgvRutas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }
    }
}