using System;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Usuarios
    /// </summary>
    public class UsuarioNegocio
    {
        private UsuarioDatos _usuarioDatos;

        public UsuarioNegocio()
        {
            _usuarioDatos = new UsuarioDatos();
        }

        /// <summary>
        /// Valida las credenciales de un usuario
        /// </summary>
        public Usuario ValidarUsuario(string nombreUsuario, string contrasena)
        {
            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new Exception("El nombre de usuario es requerido.");

            if (string.IsNullOrWhiteSpace(contrasena))
                throw new Exception("La contraseña es requerida.");

            // Llamar a la capa de datos
            Usuario usuario = _usuarioDatos.ValidarUsuario(nombreUsuario.Trim(), contrasena);

            if (usuario == null)
                throw new Exception("Usuario o contraseña incorrectos.");

            if (!usuario.Activo)
                throw new Exception("El usuario está inactivo.");

            return usuario;
        }

        /// <summary>
        /// Registra un nuevo usuario
        /// </summary>
        public int RegistrarUsuario(Usuario usuario)
        {
            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("El nombre de usuario es requerido.");

            if (usuario.NombreUsuario.Length < 4)
                throw new Exception("El nombre de usuario debe tener al menos 4 caracteres.");

            if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                throw new Exception("La contraseña es requerida.");

            if (usuario.Contrasena.Length < 6)
                throw new Exception("La contraseña debe tener al menos 6 caracteres.");

            if (string.IsNullOrWhiteSpace(usuario.TipoUsuario))
                throw new Exception("El tipo de usuario es requerido.");

            if (usuario.TipoUsuario != "Administrador" && usuario.TipoUsuario != "Usuario")
                throw new Exception("Tipo de usuario inválido.");

            // Llamar a la capa de datos
            return _usuarioDatos.InsertarUsuario(usuario);
        }
    }
}