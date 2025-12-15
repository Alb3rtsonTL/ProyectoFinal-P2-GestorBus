using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormAsignaciones : Form
    {
        private AsignacionNegocio _asignacionNegocio;
        private ChoferNegocio _choferNegocio;
        private AutobusNegocio _autobusNegocio;
        private RutaNegocio _rutaNegocio;

        public FormAsignaciones()
        {
            InitializeComponent();
            _asignacionNegocio = new AsignacionNegocio();
            _choferNegocio = new ChoferNegocio();
            _autobusNegocio = new AutobusNegocio();
            _rutaNegocio = new RutaNegocio();
        }

        private void FormAsignaciones_Load(object sender, EventArgs e)
        {
            CargarAsignaciones();
            CargarCombos();
        }

        private void CargarAsignaciones()
        {
            try
            {
                // Por defecto mostrar solo activas
                bool soloActivas = chkSoloActivas.Checked;
                List<Asignacion> asignaciones = _asignacionNegocio.ObtenerTodas(soloActivas);
                dgvAsignaciones.DataSource = asignaciones;

                if (dgvAsignaciones.Columns.Count > 0)
                {
                    dgvAsignaciones.Columns["AsignacionID"].HeaderText = "ID";
                    dgvAsignaciones.Columns["AsignacionID"].Width = 50;
                    dgvAsignaciones.Columns["NombreChofer"].HeaderText = "Chofer";
                    dgvAsignaciones.Columns["NombreChofer"].Width = 150;
                    dgvAsignaciones.Columns["CedulaChofer"].HeaderText = "Cédula";
                    dgvAsignaciones.Columns["CedulaChofer"].Width = 100;
                    dgvAsignaciones.Columns["DescripcionAutobus"].HeaderText = "Autobús";
                    dgvAsignaciones.Columns["DescripcionAutobus"].Width = 150;
                    dgvAsignaciones.Columns["Placa"].Width = 80;
                    dgvAsignaciones.Columns["NombreRuta"].HeaderText = "Ruta";
                    dgvAsignaciones.Columns["NombreRuta"].Width = 120;
                    dgvAsignaciones.Columns["FechaAsignacion"].HeaderText = "Fecha Asignación";
                    dgvAsignaciones.Columns["FechaAsignacion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvAsignaciones.Columns["FechaAsignacion"].Width = 130;
                    dgvAsignaciones.Columns["FechaFinalizacion"].HeaderText = "Fecha Fin";
                    dgvAsignaciones.Columns["FechaFinalizacion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvAsignaciones.Columns["FechaFinalizacion"].Width = 130;
                    dgvAsignaciones.Columns["Activo"].Width = 70;

                    // Ocultar IDs y propiedades adicionales
                    dgvAsignaciones.Columns["ChoferID"].Visible = false;
                    dgvAsignaciones.Columns["AutobusID"].Visible = false;
                    dgvAsignaciones.Columns["RutaID"].Visible = false;
                    dgvAsignaciones.Columns["Duracion"].Visible = false;
                    dgvAsignaciones.Columns["EstadoDescriptivo"].Visible = false;
                }

                lblTotal.Text = $"Total de asignaciones:  {asignaciones.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar asignaciones: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCombos()
        {
            try
            {
                // Cargar solo elementos DISPONIBLES
                List<Chofer> choferes = _choferNegocio.ObtenerDisponibles();
                cboChofer.DataSource = choferes;
                cboChofer.DisplayMember = "NombreCompleto";
                cboChofer.ValueMember = "ChoferID";
                cboChofer.SelectedIndex = -1;

                List<Autobus> autobuses = _autobusNegocio.ObtenerDisponibles();
                cboAutobus.DataSource = autobuses;
                cboAutobus.DisplayMember = "DescripcionCompleta";
                cboAutobus.ValueMember = "AutobusID";
                cboAutobus.SelectedIndex = -1;

                List<Ruta> rutas = _rutaNegocio.ObtenerDisponibles();
                cboRuta.DataSource = rutas;
                cboRuta.DisplayMember = "NombreRuta";
                cboRuta.ValueMember = "RutaID";
                cboRuta.SelectedIndex = -1;

                ActualizarEstadoDisponibilidad();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoDisponibilidad()
        {
            // Mostrar contadores de disponibilidad
            int choferesDisp = cboChofer.Items.Count;
            int autobusesDisp = cboAutobus.Items.Count;
            int rutasDisp = cboRuta.Items.Count;

            lblDisponibilidad.Text = $"Disponibles → Choferes: {choferesDisp} | Autobuses: {autobusesDisp} | Rutas: {rutasDisp}";

            // Validar si se puede crear asignación
            bool puedeAsignar = choferesDisp > 0 && autobusesDisp > 0 && rutasDisp > 0;

            if (!puedeAsignar)
            {
                string mensaje = "No hay suficientes recursos disponibles para crear una asignación.";
                if (choferesDisp == 0) mensaje += "\n- No hay choferes disponibles";
                if (autobusesDisp == 0) mensaje += "\n- No hay autobuses disponibles";
                if (rutasDisp == 0) mensaje += "\n- No hay rutas disponibles";

                lblDisponibilidad.Text += "\n" + mensaje;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Recargar combos para obtener los disponibles actuales
            CargarCombos();
            cboChofer.SelectedIndex = -1;
            cboAutobus.SelectedIndex = -1;
            cboRuta.SelectedIndex = -1;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (cboChofer.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un chofer.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboChofer.Focus();
                    return;
                }

                if (cboAutobus.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un autobús.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboAutobus.Focus();
                    return;
                }

                if (cboRuta.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una ruta.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboRuta.Focus();
                    return;
                }

                // Confirmar asignación
                string mensaje = $"¿Desea crear esta asignación?\n\n" +
                                $"Chofer: {cboChofer.Text}\n" +
                                $"Autobús: {cboAutobus.Text}\n" +
                                $"Ruta: {cboRuta.Text}";

                if (MessageBox.Show(mensaje, "Confirmar Asignación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // Crear asignación
                Asignacion asignacion = new Asignacion
                {
                    ChoferID = Convert.ToInt32(cboChofer.SelectedValue),
                    AutobusID = Convert.ToInt32(cboAutobus.SelectedValue),
                    RutaID = Convert.ToInt32(cboRuta.SelectedValue)
                };

                int id = _asignacionNegocio.CrearAsignacion(asignacion);

                MessageBox.Show("Asignación creada exitosamente.\n\n" +
                               "El chofer, autobús y ruta quedan marcados como NO DISPONIBLES.",
                               "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar todo
                CargarAsignaciones();
                CargarCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (dgvAsignaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una asignación para finalizar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvAsignaciones.SelectedRows[0];
            bool activo = Convert.ToBoolean(fila.Cells["Activo"].Value);

            if (!activo)
            {
                MessageBox.Show("Esta asignación ya está finalizada.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string mensaje = $"¿Desea finalizar esta asignación?\n\n" +
                           $"Chofer: {fila.Cells["NombreChofer"].Value}\n" +
                           $"Autobús: {fila.Cells["DescripcionAutobus"].Value}\n" +
                           $"Ruta: {fila.Cells["NombreRuta"].Value}\n\n" +
                           $"Esto liberará al chofer, autobús y ruta para nuevas asignaciones.";

            if (MessageBox.Show(mensaje, "Confirmar Finalización",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int asignacionID = Convert.ToInt32(fila.Cells["AsignacionID"].Value);
                    _asignacionNegocio.FinalizarAsignacion(asignacionID);

                    MessageBox.Show("Asignación finalizada exitosamente.\n\n" +
                                   "El chofer, autobús y ruta están ahora DISPONIBLES.",
                                   "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarAsignaciones();
                    CargarCombos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void chkSoloActivas_CheckedChanged(object sender, EventArgs e)
        {
            CargarAsignaciones();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAsignaciones();
            CargarCombos();
            MessageBox.Show("Datos actualizados correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}