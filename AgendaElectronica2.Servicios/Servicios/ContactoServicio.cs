using System;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Validaciones;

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

        public int Insertar(Contacto contacto)
        {
            ContactoValidador.ValidarParaInsertar(
                contacto);

            return contactoRepositorio.Insertar(
                contacto);
        }

        public void Actualizar(Contacto contacto)
        {
            ContactoValidador.ValidarParaActualizar(
                contacto);

            contactoRepositorio.Actualizar(
                contacto);
        }

        public void Eliminar(int idContacto)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            contactoRepositorio.Eliminar(
                idContacto);
        }

        public ContactoDetalleDto ObtenerDetalle(
            int idContacto)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            return contactoRepositorio.ObtenerDetalle(
                idContacto);
        }
    }
}