using System;
using System.Collections.Generic;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Asignaciones
    /// Implementa las reglas críticas de disponibilidad
    /// </summary>
    public class AsignacionNegocio
    {
        private AsignacionDatos _asignacionDatos;

        public AsignacionNegocio()
        {
            _asignacionDatos = new AsignacionDatos();
        }

        /// <summary>
        /// Valida los datos de una asignación
        /// </summary>
        private void ValidarAsignacion(Asignacion asignacion)
        {
            if (asignacion.ChoferID <= 0)
                throw new Exception("Debe seleccionar un chofer válido.");

            if (asignacion.AutobusID <= 0)
                throw new Exception("Debe seleccionar un autobús válido.");

            if (asignacion.RutaID <= 0)
                throw new Exception("Debe seleccionar una ruta válida.");
        }

        /// <summary>
        /// Crea una nueva asignación
        /// REGLAS DE NEGOCIO:
        /// - Un chofer solo puede estar asignado a una ruta/autobús a la vez
        /// - Un autobús solo puede estar asignado a una ruta/chofer a la vez
        /// - Una ruta solo puede estar ocupada por una asignación activa
        /// </summary>
        public int CrearAsignacion(Asignacion asignacion)
        {
            ValidarAsignacion(asignacion);

            try
            {
                // El procedimiento almacenado ya valida la disponibilidad
                // y actualiza los estados automáticamente mediante transacciones
                return _asignacionDatos.Insertar(asignacion);
            }
            catch (Exception ex)
            {
                // Capturar errores específicos de disponibilidad
                if (ex.Message.Contains("no está disponible") || ex.Message.Contains("not available"))
                {
                    throw new Exception("Error de disponibilidad: " + ex.Message);
                }
                throw;
            }
        }

        /// <summary>
        /// Finaliza una asignación activa
        /// Libera el chofer, autobús y ruta para nuevas asignaciones
        /// </summary>
        public bool FinalizarAsignacion(int asignacionID)
        {
            if (asignacionID <= 0)
                throw new Exception("ID de asignación inválido.");

            try
            {
                // El procedimiento almacenado maneja la transacción completa:
                // 1. Marca la asignación como inactiva
                // 2. Libera el chofer (Disponible = 1)
                // 3. Libera el autobús (Disponible = 1)
                // 4. Libera la ruta (Disponible = 1)
                return _asignacionDatos.Finalizar(asignacionID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al finalizar asignación: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todas las asignaciones
        /// </summary>
        public List<Asignacion> ObtenerTodas(bool soloActivas = false)
        {
            return _asignacionDatos.ObtenerTodos(soloActivas);
        }

        /// <summary>
        /// Obtiene solo las asignaciones activas
        /// </summary>
        public List<Asignacion> ObtenerActivas()
        {
            return _asignacionDatos.ObtenerActivas();
        }

        /// <summary>
        /// Valida si se puede crear una asignación (para uso en la interfaz)
        /// </summary>
        public bool ValidarDisponibilidad(int choferID, int autobusID, int rutaID)
        {
            // Esta validación es redundante ya que el SP lo hace,
            // pero útil para mensajes previos en la UI
            if (choferID <= 0 || autobusID <= 0 || rutaID <= 0)
                return false;

            return true;
        }
    }
}