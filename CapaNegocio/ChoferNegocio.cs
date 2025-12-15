using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Choferes
    /// </summary>
    public class ChoferNegocio
    {
        private ChoferDatos _choferDatos;

        public ChoferNegocio()
        {
            _choferDatos = new ChoferDatos();
        }

        /// <summary>
        /// Valida los datos de un chofer
        /// </summary>
        private void ValidarChofer(Chofer chofer)
        {
            if (string.IsNullOrWhiteSpace(chofer.Nombre))
                throw new Exception("El nombre es requerido.");

            if (chofer.Nombre.Length < 2 || chofer.Nombre.Length > 50)
                throw new Exception("El nombre debe tener entre 2 y 50 caracteres.");

            if (string.IsNullOrWhiteSpace(chofer.Apellido))
                throw new Exception("El apellido es requerido.");

            if (chofer.Apellido.Length < 2 || chofer.Apellido.Length > 50)
                throw new Exception("El apellido debe tener entre 2 y 50 caracteres.");

            if (chofer.FechaNacimiento == DateTime.MinValue)
                throw new Exception("La fecha de nacimiento es requerida.");

            // Validar edad mínima (18 años)
            int edad = DateTime.Now.Year - chofer.FechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < chofer.FechaNacimiento.DayOfYear)
                edad--;

            if (edad < 18)
                throw new Exception("El chofer debe ser mayor de 18 años.");

            if (edad > 70)
                throw new Exception("El chofer no puede tener más de 70 años.");

            if (string.IsNullOrWhiteSpace(chofer.Cedula))
                throw new Exception("La cédula es requerida.");

            // Validar formato de cédula dominicana (XXX-XXXXXXX-X)
            if (!Regex.IsMatch(chofer.Cedula, @"^\d{3}-?\d{7}-?\d{1}$"))
                throw new Exception("Formato de cédula inválido. Debe ser XXX-XXXXXXX-X");
        }

        /// <summary>
        /// Inserta un nuevo chofer
        /// </summary>
        public int Insertar(Chofer chofer)
        {
            ValidarChofer(chofer);
            return _choferDatos.Insertar(chofer);
        }

        /// <summary>
        /// Actualiza un chofer existente
        /// </summary>
        public bool Actualizar(Chofer chofer)
        {
            if (chofer.ChoferID <= 0)
                throw new Exception("ID de chofer inválido.");

            ValidarChofer(chofer);
            return _choferDatos.Actualizar(chofer);
        }

        /// <summary>
        /// Elimina un chofer
        /// </summary>
        public bool Eliminar(int choferID)
        {
            if (choferID <= 0)
                throw new Exception("ID de chofer inválido.");

            return _choferDatos.Eliminar(choferID);
        }

        /// <summary>
        /// Obtiene todos los choferes
        /// </summary>
        public List<Chofer> ObtenerTodos()
        {
            return _choferDatos.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene solo los choferes disponibles
        /// </summary>
        public List<Chofer> ObtenerDisponibles()
        {
            return _choferDatos.ObtenerDisponibles();
        }
    }
}