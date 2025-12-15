using System;

namespace CapaEntidades
{
    public class Asignacion
    {
        public int AsignacionID { get; set; }
        public int ChoferID { get; set; }
        public int AutobusID { get; set; }
        public int RutaID { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public bool Activo { get; set; }

        // Propiedades adicionales para visualización
        public string NombreChofer { get; set; }
        public string CedulaChofer { get; set; }
        public string DescripcionAutobus { get; set; }
        public string Placa { get; set; }
        public string NombreRuta { get; set; }

        public Asignacion()
        {
            FechaAsignacion = DateTime.Now;
            Activo = true;
        }

        public Asignacion(int choferID, int autobusID, int rutaID)
        {
            ChoferID = choferID;
            AutobusID = autobusID;
            RutaID = rutaID;
            FechaAsignacion = DateTime.Now;
            Activo = true;
        }

        // Propiedad calculada Duración de la asignación
        public TimeSpan? Duracion
        {
            get
            {
                if (FechaFinalizacion.HasValue)
                    return FechaFinalizacion.Value - FechaAsignacion;
                else if (Activo)
                    return DateTime.Now - FechaAsignacion;
                return null;
            }
        }

        // Propiedad calculada Estado descriptivo
        public string EstadoDescriptivo
        {
            get { return Activo ? "Activa" : "Finalizada"; }
        }

        public override string ToString()
        {
            return $"{NombreChofer} - {DescripcionAutobus} - {NombreRuta}";
        }
    }
}