using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para Rutas
    /// Implementa Patrón Repository
    /// </summary>
    public class RutaDatos
    {
        private ConexionDB _conexion;

        public RutaDatos()
        {
            _conexion = ConexionDB.Instancia;
        }

        /// <summary>
        /// Inserta una nueva ruta
        /// </summary>
        public int Insertar(Ruta ruta)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@NombreRuta", ruta.NombreRuta)
                };

                object resultado = _conexion.EjecutarEscalar("sp_InsertarRuta", parametros);
                return Convert.ToInt32(resultado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar ruta: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza una ruta existente
        /// </summary>
        public bool Actualizar(Ruta ruta)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@RutaID", ruta.RutaID),
                    new SqlParameter("@NombreRuta", ruta.NombreRuta)
                };

                return _conexion.EjecutarComando("sp_ActualizarRuta", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar ruta: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina una ruta
        /// </summary>
        public bool Eliminar(int rutaID)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@RutaID", rutaID)
                };

                return _conexion.EjecutarComando("sp_EliminarRuta", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar ruta: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todas las rutas
        /// </summary>
        public List<Ruta> ObtenerTodos()
        {
            List<Ruta> lista = new List<Ruta>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerRutas");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Ruta
                    {
                        RutaID = Convert.ToInt32(fila["RutaID"]),
                        NombreRuta = fila["NombreRuta"].ToString(),
                        Disponible = Convert.ToBoolean(fila["Disponible"]),
                        FechaCreacion = Convert.ToDateTime(fila["FechaCreacion"])
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener rutas: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene solo las rutas disponibles
        /// </summary>
        public List<Ruta> ObtenerDisponibles()
        {
            List<Ruta> lista = new List<Ruta>();

            try
            {
                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerRutasDisponibles");

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Ruta
                    {
                        RutaID = Convert.ToInt32(fila["RutaID"]),
                        NombreRuta = fila["NombreRuta"].ToString(),
                        Disponible = true
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener rutas disponibles: " + ex.Message);
            }
        }
    }
}