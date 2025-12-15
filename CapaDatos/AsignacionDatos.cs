using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para Asignaciones
    /// Implementa Patrón Repository
    /// </summary>
    public class AsignacionDatos
    {
        private ConexionDB _conexion;

        public AsignacionDatos()
        {
            _conexion = ConexionDB.Instancia;
        }

        /// <summary>
        /// Inserta una nueva asignación
        /// </summary>
        public int Insertar(Asignacion asignacion)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@ChoferID", asignacion.ChoferID),
                    new SqlParameter("@AutobusID", asignacion.AutobusID),
                    new SqlParameter("@RutaID", asignacion.RutaID)
                };

                object resultado = _conexion.EjecutarEscalar("sp_InsertarAsignacion", parametros);
                return Convert.ToInt32(resultado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar asignación: " + ex.Message);
            }
        }

        /// <summary>
        /// Finaliza una asignación activa
        /// </summary>
        public bool Finalizar(int asignacionID)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@AsignacionID", asignacionID)
                };

                return _conexion.EjecutarComando("sp_FinalizarAsignacion", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al finalizar asignación: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todas las asignaciones
        /// </summary>
        public List<Asignacion> ObtenerTodos(bool soloActivas = false)
        {
            List<Asignacion> lista = new List<Asignacion>();

            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@SoloActivas", soloActivas)
                };

                DataTable tabla = _conexion.EjecutarConsulta("sp_ObtenerAsignaciones", parametros);

                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(new Asignacion
                    {
                        AsignacionID = Convert.ToInt32(fila["AsignacionID"]),
                        ChoferID = Convert.ToInt32(fila["ChoferID"]),
                        NombreChofer = fila["NombreChofer"].ToString(),
                        CedulaChofer = fila["CedulaChofer"].ToString(),
                        AutobusID = Convert.ToInt32(fila["AutobusID"]),
                        DescripcionAutobus = fila["DescripcionAutobus"].ToString(),
                        Placa = fila["Placa"].ToString(),
                        RutaID = Convert.ToInt32(fila["RutaID"]),
                        NombreRuta = fila["NombreRuta"].ToString(),
                        FechaAsignacion = Convert.ToDateTime(fila["FechaAsignacion"]),
                        FechaFinalizacion = fila["FechaFinalizacion"] != DBNull.Value
                            ? (DateTime?)Convert.ToDateTime(fila["FechaFinalizacion"])
                            : null,
                        Activo = Convert.ToBoolean(fila["Activo"])
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener asignaciones: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene solo las asignaciones activas
        /// </summary>
        public List<Asignacion> ObtenerActivas()
        {
            return ObtenerTodos(true);
        }
    }
}