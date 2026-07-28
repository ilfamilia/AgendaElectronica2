using System;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class ProximoCumpleanosDto
    {
        public int IdContacto { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string NombreCompleto { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public DateTime FechaProximoCumpleanos { get; set; }

        public int DiasRestantes { get; set; }

        public string TelefonoPrincipal { get; set; }

        public string CorreoPrincipal { get; set; }

        public string RutaFotografia { get; set; }
    }
}