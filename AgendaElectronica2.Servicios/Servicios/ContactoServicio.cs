using System;
using AgendaElectronica2.AccesoDatos.Repositorios;

namespace AgendaElectronica2.LogicaNegocio.Servicios
{
    public class ContactoServicio
    {
        private readonly ContactoRepositorio contactoRepositorio;

        public ContactoServicio(
            ContactoRepositorio contactoRepositorio)
        {
            if (contactoRepositorio == null)
            {
                throw new ArgumentNullException(
                    nameof(contactoRepositorio));
            }

            this.contactoRepositorio =
                contactoRepositorio;
        }
    }
}