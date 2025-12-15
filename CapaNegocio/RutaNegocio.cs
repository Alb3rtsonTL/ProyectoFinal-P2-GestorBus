using System;
using System.Collections.Generic;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Rutas
    /// </summary>
    public class RutaNegocio
    {
        private RutaDatos _rutaDatos;

        public RutaNegocio()
        {
            _rutaDatos = new RutaDatos();
        }

        /// <summary>
        /// Valida los datos de una ruta
        /// </summary>
        private void ValidarRuta(Ruta ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta.NombreRuta))
                throw new Exception("El nombre de la ruta es requerido.");

            if (ruta.NombreRuta.Length < 3 || ruta.NombreRuta.Length > 100)
                throw new Exception("El nombre de la ruta debe tener entre 3 y 100 caracteres.");

            // Validar que no contenga caracteres especiales peligrosos
            if (ruta.NombreRuta.Contains(";") || ruta.NombreRuta.Contains("'") ||
                ruta.NombreRuta.Contains("\"") || ruta.NombreRuta.Contains("--"))
                throw new Exception("El nombre de la ruta contiene caracteres no permitidos.");
        }

        /// <summary>
        /// Inserta una nueva ruta
        /// </summary>
        public int Insertar(Ruta ruta)
        {
            ValidarRuta(ruta);
            return _rutaDatos.Insertar(ruta);
        }

        /// <summary>
        /// Actualiza una ruta existente
        /// </summary>
        public bool Actualizar(Ruta ruta)
        {
            if (ruta.RutaID <= 0)
                throw new Exception("ID de ruta inválido.");

            ValidarRuta(ruta);
            return _rutaDatos.Actualizar(ruta);
        }

        /// <summary>
        /// Elimina una ruta
        /// </summary>
        public bool Eliminar(int rutaID)
        {
            if (rutaID <= 0)
                throw new Exception("ID de ruta inválido.");

            return _rutaDatos.Eliminar(rutaID);
        }

        /// <summary>
        /// Obtiene todas las rutas
        /// </summary>
        public List<Ruta> ObtenerTodos()
        {
            return _rutaDatos.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene solo las rutas disponibles
        /// </summary>
        public List<Ruta> ObtenerDisponibles()
        {
            return _rutaDatos.ObtenerDisponibles();
        }
    }
}