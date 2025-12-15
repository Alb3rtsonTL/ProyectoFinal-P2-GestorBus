using System;

namespace CapaEntidades
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
        public string TipoUsuario { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Usuario()
        {
            Activo = true;
            FechaCreacion = DateTime.Now;
        }

        public Usuario(string nombreUsuario, string contrasena, string tipoUsuario)
        {
            NombreUsuario = nombreUsuario;
            Contrasena = contrasena;
            TipoUsuario = tipoUsuario;
            Activo = true;
            FechaCreacion = DateTime.Now;
        }

        // Método para validar si es administrador
        public bool EsAdministrador()
        {
            return TipoUsuario?.Equals("Administrador", StringComparison.OrdinalIgnoreCase) ?? false;
        }

        public override string ToString()
        {
            return $"{NombreUsuario} ({TipoUsuario})";
        }
    }
}