using System;
using AgendaElectronica2.Entidades.Enums;

namespace AgendaElectronica2.Entidades.Entidades
{
    public class CorreoContacto
    {
        public int IdCorreoContacto { get; set; }

        public int IdContacto { get; set; }

        public string CorreoElectronico { get; set; }

        public TipoCorreo TipoCorreo { get; set; }

        public bool EsPrincipal { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}