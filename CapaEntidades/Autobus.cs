using System;

namespace CapaEntidades
{
    public class Autobus
    {
        public int AutobusID { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public string Color { get; set; }
        public int Anio { get; set; }
        public bool Disponible { get; set; }
        public DateTime FechaRegistro { get; set; }

        public Autobus()
        {
            Disponible = true;
            FechaRegistro = DateTime.Now;
        }

        public Autobus(string marca, string modelo, string placa, string color, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Placa = placa;
            Color = color;
            Anio = anio;
            Disponible = true;
            FechaRegistro = DateTime.Now;
        }

        // Propiedad calculada Descripción completa
        public string DescripcionCompleta
        {
            get { return $"{Marca} {Modelo} ({Anio}) - {Placa}"; }
        }

        // Propiedad calculada Antigüedad
        public int Antiguedad
        {
            get { return DateTime.Now.Year - Anio; }
        }

        public override string ToString()
        {
            return $"{Marca} {Modelo} - {Placa}";
        }
    }
}