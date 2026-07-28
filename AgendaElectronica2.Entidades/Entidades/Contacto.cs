using System;

namespace AgendaElectronica2.Entidades.Entidades
{
    public class Contacto
    {
        public int IdContacto { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        public string Empresa { get; set; }

        public string Cargo { get; set; }

        public string Direccion { get; set; }

        public bool EsFavorito { get; set; }

        public string RutaFotografia { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}