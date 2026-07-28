using System;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class CategoriaAsignadaDto
    {
        public int IdCategoria { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string ColorHexadecimal { get; set; }

        public DateTime FechaAsignacion { get; set; }
    }
}