using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para Choferes
    /// Implementa Patrón Repository
    /// </summary>
    public class ChoferDatos
    {
        private ConexionDB _conexion;

        public ChoferDatos()
        {
            _conexion = ConexionDB.Instancia;
        }

        /// <summary>
        /// Inserta un nuevo chofer
        /// </summary>
        public int Insertar(Chofer chofer)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@Nombre", chofer.Nombre),
                    new SqlParameter("@Apellido", chofer.Apellido),
                    new SqlParameter("@FechaNacimiento", chofer.FechaNacimiento),
                    new SqlParameter("@Cedula", chofer.Cedula)
                };

                object resultado = _conexion.EjecutarEscalar("sp_InsertarChofer", parametros);
                return Convert.ToInt32(resultado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar chofer: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un chofer existente
        /// </summary>
        public bool Actualizar(Chofer chofer)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@ChoferID", chofer.ChoferID),
                    new SqlParameter("@Nombre", chofer.Nombre),
                    new SqlParameter("@Apellido", chofer.Apellido),
                    new SqlParameter("@FechaNacimiento", chofer.FechaNacimiento),
                    new SqlParameter("@Cedula", chofer.Cedula)
                };

                return _conexion.EjecutarComando("sp_ActualizarChofer", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar chofer: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un chofer
        /// </summary>
        public bool Eliminar(int choferID)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@ChoferID", choferID)
                };

                return _conexion.EjecutarComando("sp_EliminarChofer", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar chofer: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todos los choferes
        /// </summary>
        public List<Chofer> ObtenerTodos()
        {
            List<Chofer> lista = new List<Chofer>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerChoferes");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Chofer
                    {
                        ChoferID = Convert.ToInt32(fila["ChoferID"]),
                        Nombre = fila["Nombre"].ToString(),
                        Apellido = fila["Apellido"].ToString(),
                        FechaNacimiento = Convert.ToDateTime(fila["FechaNacimiento"]),
                        Cedula = fila["Cedula"].ToString(),
                        Disponible = Convert.ToBoolean(fila["Disponible"]),
                        FechaRegistro = Convert.ToDateTime(fila["FechaRegistro"])
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener choferes: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene solo los choferes disponibles
        /// </summary>
        public List<Chofer> ObtenerDisponibles()
        {
            List<Chofer> lista = new List<Chofer>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerChoferesDisponibles");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Chofer
                    {
                        ChoferID = Convert.ToInt32(fila["ChoferID"]),
                        Nombre = fila["Nombre"].ToString(),
                        Apellido = fila["Apellido"].ToString(),
                        Cedula = fila["Cedula"].ToString(),
                        Disponible = true
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener choferes disponibles: " + ex.Message);
            }
        }
    }
}