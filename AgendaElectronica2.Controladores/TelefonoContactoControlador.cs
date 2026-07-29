using System;
using System.Collections.Generic;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Controladores
{
    public class TelefonoContactoControlador
    {
        private readonly TelefonoContactoServicio
            telefonoContactoServicio;

        public TelefonoContactoControlador(
            TelefonoContactoServicio
                telefonoContactoServicio)
        {
            if (telefonoContactoServicio == null)
            {
                throw new ArgumentNullException(
                    nameof(
                        telefonoContactoServicio));
            }

            this.telefonoContactoServicio =
                telefonoContactoServicio;
        }

        public int Insertar(
            TelefonoContacto telefonoContacto)
        {
            return telefonoContactoServicio
                .Insertar(
                    telefonoContacto);
        }

        public void Actualizar(
            TelefonoContacto telefonoContacto)
        {
            telefonoContactoServicio
                .Actualizar(
                    telefonoContacto);
        }

        public void Eliminar(
            int idTelefonoContacto)
        {
            telefonoContactoServicio
                .Eliminar(
                    idTelefonoContacto);
        }

        public List<TelefonoContacto> ListarPorContacto(
            int idContacto)
        {
            return telefonoContactoServicio
                .ListarPorContacto(
                    idContacto);
        }

        public void EstablecerPrincipal(
            int idTelefonoContacto)
        {
            telefonoContactoServicio
                .EstablecerPrincipal(
                    idTelefonoContacto);
        }
    }
}