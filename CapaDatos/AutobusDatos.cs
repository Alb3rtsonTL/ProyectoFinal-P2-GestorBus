using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para Autobuses
    /// Implementa Patrón Repository
    /// </summary>
    public class AutobusDatos
    {
        private ConexionDB _conexion;

        public AutobusDatos()
        {
            _conexion = ConexionDB.Instancia;
        }

        /// <summary>
        /// Inserta un nuevo autobús
        /// </summary>
        public int Insertar(Autobus autobus)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@Marca", autobus.Marca),
                    new SqlParameter("@Modelo", autobus.Modelo),
                    new SqlParameter("@Placa", autobus.Placa),
                    new SqlParameter("@Color", autobus.Color),
                    new SqlParameter("@Anio", autobus.Anio)
                };

                object resultado = _conexion.EjecutarEscalar("sp_InsertarAutobus", parametros);
                return Convert.ToInt32(resultado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar autobús: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un autobús existente
        /// </summary>
        public bool Actualizar(Autobus autobus)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@AutobusID", autobus.AutobusID),
                    new SqlParameter("@Marca", autobus.Marca),
                    new SqlParameter("@Modelo", autobus.Modelo),
                    new SqlParameter("@Placa", autobus.Placa),
                    new SqlParameter("@Color", autobus.Color),
                    new SqlParameter("@Anio", autobus.Anio)
                };

                return _conexion.EjecutarComando("sp_ActualizarAutobus", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar autobús: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un autobús
        /// </summary>
        public bool Eliminar(int autobusID)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@AutobusID", autobusID)
                };

                return _conexion.EjecutarComando("sp_EliminarAutobus", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar autobús: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todos los autobuses
        /// </summary>
        public List<Autobus> ObtenerTodos()
        {
            List<Autobus> lista = new List<Autobus>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerAutobuses");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Autobus
                    {
                        AutobusID = Convert.ToInt32(fila["AutobusID"]),
                        Marca = fila["Marca"].ToString(),
                        Modelo = fila["Modelo"].ToString(),
                        Placa = fila["Placa"].ToString(),
                        Color = fila["Color"].ToString(),
                        Anio = Convert.ToInt32(fila["Anio"]),
                        Disponible = Convert.ToBoolean(fila["Disponible"]),
                        FechaRegistro = Convert.ToDateTime(fila["FechaRegistro"])
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener autobuses: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene solo los autobuses disponibles
        /// </summary>
        public List<Autobus> ObtenerDisponibles()
        {
            List<Autobus> lista = new List<Autobus>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerAutobusesDisponibles");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Autobus
                    {
                        AutobusID = Convert.ToInt32(fila["AutobusID"]),
                        Marca = fila["Marca"].ToString(),
                        Modelo = fila["Modelo"].ToString(),
                        Placa = fila["Placa"].ToString(),
                        Disponible = true
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener autobuses disponibles: " + ex.Message);
            }
        }
    }
}