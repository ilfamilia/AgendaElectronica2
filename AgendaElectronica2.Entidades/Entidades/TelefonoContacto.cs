using System;
using AgendaElectronica2.Entidades.Enums;

namespace AgendaElectronica2.Entidades.Entidades
{
    public class TelefonoContacto
    {
        public int IdTelefonoContacto { get; set; }

        public int IdContacto { get; set; }

        public string Numero { get; set; }

        public TipoTelefono TipoTelefono { get; set; }

        public bool EsPrincipal { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}