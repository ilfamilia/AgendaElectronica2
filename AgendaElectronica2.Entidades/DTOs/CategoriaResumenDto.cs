using System;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class CategoriaResumenDto
    {
        public int IdCategoria { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string ColorHexadecimal { get; set; }

        public DateTime FechaCreacion { get; set; }

        public long CantidadContactos { get; set; }
    }
}