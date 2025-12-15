using System;

namespace CapaEntidades
{
    public class Ruta
    {
        public int RutaID { get; set; }
        public string NombreRuta { get; set; }
        public bool Disponible { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Ruta()
        {
            Disponible = true;
            FechaCreacion = DateTime.Now;
        }

        public Ruta(string nombreRuta)
        {
            NombreRuta = nombreRuta;
            Disponible = true;
            FechaCreacion = DateTime.Now;
        }

        public override string ToString()
        {
            return NombreRuta;
        }
    }
}