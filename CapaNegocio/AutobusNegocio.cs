using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Autobuses
    /// </summary>
    public class AutobusNegocio
    {
        private AutobusDatos _autobusDatos;

        public AutobusNegocio()
        {
            _autobusDatos = new AutobusDatos();
        }

        /// <summary>
        /// Valida los datos de un autobús
        /// </summary>
        private void ValidarAutobus(Autobus autobus)
        {
            if (string.IsNullOrWhiteSpace(autobus.Marca))
                throw new Exception("La marca es requerida.");

            if (autobus.Marca.Length < 2 || autobus.Marca.Length > 50)
                throw new Exception("La marca debe tener entre 2 y 50 caracteres.");

            if (string.IsNullOrWhiteSpace(autobus.Modelo))
                throw new Exception("El modelo es requerido.");

            if (autobus.Modelo.Length < 1 || autobus.Modelo.Length > 50)
                throw new Exception("El modelo debe tener entre 1 y 50 caracteres.");

            if (string.IsNullOrWhiteSpace(autobus.Placa))
                throw new Exception("La placa es requerida.");

            // Validar formato de placa dominicana (A123456 o similar)
            if (!Regex.IsMatch(autobus.Placa, @"^[A-Z]\d{6}$"))
                throw new Exception("Formato de placa inválido. Debe ser una letra seguida de 6 dígitos (Ej: A123456)");

            if (string.IsNullOrWhiteSpace(autobus.Color))
                throw new Exception("El color es requerido.");

            if (autobus.Color.Length < 3 || autobus.Color.Length > 30)
                throw new Exception("El color debe tener entre 3 y 30 caracteres.");

            if (autobus.Anio <= 1900 || autobus.Anio > DateTime.Now.Year + 1)
                throw new Exception($"El año debe estar entre 1900 y {DateTime.Now.Year + 1}.");

            // Validar que el autobús no sea demasiado antiguo (máximo 30 años)
            int antiguedad = DateTime.Now.Year - autobus.Anio;
            if (antiguedad > 30)
                throw new Exception("El autobús no puede tener más de 30 años de antigüedad.");
        }

        /// <summary>
        /// Inserta un nuevo autobús
        /// </summary>
        public int Insertar(Autobus autobus)
        {
            ValidarAutobus(autobus);
            return _autobusDatos.Insertar(autobus);
        }

        /// <summary>
        /// Actualiza un autobús existente
        /// </summary>
        public bool Actualizar(Autobus autobus)
        {
            if (autobus.AutobusID <= 0)
                throw new Exception("ID de autobús inválido.");

            ValidarAutobus(autobus);
            return _autobusDatos.Actualizar(autobus);
        }

        /// <summary>
        /// Elimina un autobús
        /// </summary>
        public bool Eliminar(int autobusID)
        {
            if (autobusID <= 0)
                throw new Exception("ID de autobús inválido.");

            return _autobusDatos.Eliminar(autobusID);
        }

        /// <summary>
        /// Obtiene todos los autobuses
        /// </summary>
        public List<Autobus> ObtenerTodos()
        {
            return _autobusDatos.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene solo los autobuses disponibles
        /// </summary>
        public List<Autobus> ObtenerDisponibles()
        {
            return _autobusDatos.ObtenerDisponibles();
        }
    }
}