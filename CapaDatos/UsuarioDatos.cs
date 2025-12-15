using System;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para Usuarios
    /// Implementa Patrón Repository
    /// </summary>
    public class UsuarioDatos
    {
        private ConexionDB _conexion;

        public UsuarioDatos()
        {
            _conexion = ConexionDB.Instancia;
        }

        /// <summary>
        /// Valida las credenciales de un usuario
        /// </summary>
        public Usuario ValidarUsuario(string nombreUsuario, string contrasena)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@NombreUsuario", nombreUsuario),
                    new SqlParameter("@Contrasena", contrasena)
                };

                DataTable tabla = _conexion.EjecutarConsulta("sp_ValidarUsuario", parametros);

                if (tabla.Rows.Count > 0)
                {
                    DataRow fila = tabla.Rows[0];
                    return new Usuario
                    {
                        UsuarioID = Convert.ToInt32(fila["UsuarioID"]),
                        NombreUsuario = fila["NombreUsuario"].ToString(),
                        TipoUsuario = fila["TipoUsuario"].ToString(),
                        Activo = Convert.ToBoolean(fila["Activo"])
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar usuario: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo usuario
        /// </summary>
        public int InsertarUsuario(Usuario usuario)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@NombreUsuario", usuario.NombreUsuario),
                    new SqlParameter("@Contrasena", usuario.Contrasena),
                    new SqlParameter("@TipoUsuario", usuario.TipoUsuario)
                };

                object resultado = _conexion.EjecutarEscalar("sp_InsertarUsuario", parametros);
                return Convert.ToInt32(resultado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar usuario: " + ex.Message);
            }
        }
    }
}