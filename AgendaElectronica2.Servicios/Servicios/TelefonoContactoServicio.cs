using System;
using System.Collections.Generic;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Validaciones;

namespace AgendaElectronica2.LogicaNegocio.Servicios
{
    public class TelefonoContactoServicio
    {
        private readonly TelefonoContactoRepositorio
            telefonoContactoRepositorio;

        public TelefonoContactoServicio(
            TelefonoContactoRepositorio
                telefonoContactoRepositorio)
        {
            if (telefonoContactoRepositorio == null)
            {
                throw new ArgumentNullException(
                    nameof(
                        telefonoContactoRepositorio));
            }

            this.telefonoContactoRepositorio =
                telefonoContactoRepositorio;
        }

        public int Insertar(
            TelefonoContacto telefonoContacto)
        {
            TelefonoContactoValidador
                .ValidarParaInsertar(
                    telefonoContacto);

            return telefonoContactoRepositorio
                .Insertar(
                    telefonoContacto);
        }

        public void Actualizar(
            TelefonoContacto telefonoContacto)
        {
            TelefonoContactoValidador
                .ValidarParaActualizar(
                    telefonoContacto);

            telefonoContactoRepositorio
                .Actualizar(
                    telefonoContacto);
        }

        public void Eliminar(
            int idTelefonoContacto)
        {
            TelefonoContactoValidador
                .ValidarIdTelefonoContacto(
                    idTelefonoContacto);

            telefonoContactoRepositorio
                .Eliminar(
                    idTelefonoContacto);
        }

        public List<TelefonoContacto> ListarPorContacto(
                int idContacto)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            return telefonoContactoRepositorio
                .ListarPorContacto(
                    idContacto);
        }

        public void EstablecerPrincipal(
            int idTelefonoContacto)
        {
            TelefonoContactoValidador
                .ValidarIdTelefonoContacto(
                    idTelefonoContacto);

            telefonoContactoRepositorio
                .EstablecerPrincipal(
                    idTelefonoContacto);
        }
    }
}