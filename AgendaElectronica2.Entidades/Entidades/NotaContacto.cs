using System;

namespace AgendaElectronica2.Entidades.Entidades
{
    public class NotaContacto
    {
        public int IdNotaContacto { get; set; }

        public int IdContacto { get; set; }

        public string Titulo { get; set; }

        public string Contenido { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}