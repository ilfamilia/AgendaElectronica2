using System;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class ContactoResumenDto
    {
        public int IdContacto { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string NombreCompleto { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        public string Empresa { get; set; }

        public string Cargo { get; set; }

        public bool EsFavorito { get; set; }

        public string RutaFotografia { get; set; }

        public string TelefonoPrincipal { get; set; }

        public string CorreoPrincipal { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}