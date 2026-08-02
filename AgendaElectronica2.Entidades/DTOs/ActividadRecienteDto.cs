using System;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class ActividadRecienteDto
    {
        public int IdContacto { get; set; }

        public string Contacto { get; set; }

        public string Actividad { get; set; }

        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; }
    }
}