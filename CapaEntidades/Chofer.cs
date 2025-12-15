using System;

namespace CapaEntidades
{
    public class Chofer
    {
        public int ChoferID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Cedula { get; set; }
        public bool Disponible { get; set; }
        public DateTime FechaRegistro { get; set; }

        public Chofer()
        {
            Disponible = true;
            FechaRegistro = DateTime.Now;
        }

        public Chofer(string nombre, string apellido, DateTime fechaNacimiento, string cedula)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            Cedula = cedula;
            Disponible = true;
            FechaRegistro = DateTime.Now;
        }

        // Propiedad calculada Nombre Completo
        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }

        // Propiedad calculada Edad
        public int Edad
        {
            get
            {
                int edad = DateTime.Now.Year - FechaNacimiento.Year;
                if (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear)
                    edad--;
                return edad;
            }
        }

        public override string ToString()
        {
            return $"{NombreCompleto} - {Cedula}";
        }
    }
}