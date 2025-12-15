using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    /// <summary>
    /// Clase Singleton para manejar la conexión a la base de datos
    /// Patrón de Diseño: SINGLETON
    /// </summary>
    public sealed class ConexionDB
    {
        private static ConexionDB _instancia = null;
        private static readonly object _lock = new object();
        private string _cadenaConexion;

        // Constructor privado para implementar Singleton
        private ConexionDB()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["SistemaAutobuses"]?.ConnectionString;

            if (string.IsNullOrEmpty(_cadenaConexion))
            {
                // Cadena de conexión por defecto si no está en el config
                _cadenaConexion = @"Server=DESKTOP-B0MFIR9;Database=SistemaAutobuses;Trusted_Connection=True;Encrypt=False;";
            }
        }

        /// <summary>
        /// Obtiene la única instancia de ConexionDB
        /// </summary>
        public static ConexionDB Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_lock)
                    {
                        if (_instancia == null)
                        {
                            _instancia = new ConexionDB();
                        }
                    }
                }
                return _instancia;
            }
        }

        /// <summary>
        /// Obtiene una nueva conexión a la base de datos
        /// </summary>
        public SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(_cadenaConexion);

            try
            {
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                return conexion;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        /// <summary>
        /// Cierra la conexión si está abierta
        /// </summary>
        public void CerrarConexion(SqlConnection conexion)
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
                conexion.Dispose();
            }
        }

        /// <summary>
        /// Ejecuta un procedimiento almacenado sin retorno de datos
        /// </summary>
        public bool EjecutarComando(string nombreSP, SqlParameter[] parametros = null)
        {
            SqlConnection conexion = null;
            SqlCommand comando = null;

            try
            {
                conexion = ObtenerConexion();
                comando = new SqlCommand(nombreSP, conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros);
                }

                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar {nombreSP}: {ex.Message}");
            }
            finally
            {
                comando?.Dispose();
                CerrarConexion(conexion);
            }
        }

        /// <summary>
        /// Ejecuta un procedimiento almacenado y retorna un valor escalar
        /// </summary>
        public object EjecutarEscalar(string nombreSP, SqlParameter[] parametros = null)
        {
            SqlConnection conexion = null;
            SqlCommand comando = null;

            try
            {
                conexion = ObtenerConexion();
                comando = new SqlCommand(nombreSP, conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros);
                }

                return comando.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar {nombreSP}: {ex.Message}");
            }
            finally
            {
                comando?.Dispose();
                CerrarConexion(conexion);
            }
        }

        /// <summary>
        /// Ejecuta un procedimiento almacenado y retorna un DataTable
        /// </summary>
        public DataTable EjecutarConsulta(string nombreSP, SqlParameter[] parametros = null)
        {
            SqlConnection conexion = null;
            SqlCommand comando = null;
            SqlDataAdapter adaptador = null;

            try
            {
                conexion = ObtenerConexion();
                comando = new SqlCommand(nombreSP, conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros);
                }

                DataTable tabla = new DataTable();
                adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(tabla);

                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar {nombreSP}: {ex.Message}");
            }
            finally
            {
                adaptador?.Dispose();
                comando?.Dispose();
                CerrarConexion(conexion);
            }
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        public bool ProbarConexion()
        {
            SqlConnection conexion = null;
            try
            {
                conexion = ObtenerConexion();
                return conexion.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
            finally
            {
                CerrarConexion(conexion);
            }
        }
    }
}