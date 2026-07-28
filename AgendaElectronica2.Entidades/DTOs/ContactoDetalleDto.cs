using System.Collections.Generic;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.Entidades.DTOs
{
    public class ContactoDetalleDto
    {
        public Contacto Contacto { get; set; }

        public List<TelefonoContacto> Telefonos { get; set; }

        public List<CorreoContacto> Correos { get; set; }

        public List<CategoriaAsignadaDto> Categorias { get; set; }

        public List<NotaContacto> Notas { get; set; }

        public ContactoDetalleDto()
        {
            Telefonos = new List<TelefonoContacto>();
            Correos = new List<CorreoContacto>();
            Categorias = new List<CategoriaAsignadaDto>();
            Notas = new List<NotaContacto>();
        }
    }
}