using System;
using System.Collections.Generic;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Validaciones;

namespace AgendaElectronica2.LogicaNegocio.Servicios
{
    public class CorreoContactoServicio
    {
        private readonly CorreoContactoRepositorio
            correoContactoRepositorio;

        public CorreoContactoServicio(
            CorreoContactoRepositorio
                correoContactoRepositorio)
        {
            if (correoContactoRepositorio == null)
            {
                throw new ArgumentNullException(
                    nameof(correoContactoRepositorio));
            }

            this.correoContactoRepositorio =
                correoContactoRepositorio;
        }

        public int Insertar(
            CorreoContacto correoContacto)
        {
            CorreoContactoValidador
                .ValidarParaInsertar(
                    correoContacto);

            return correoContactoRepositorio
                .Insertar(
                    correoContacto);
        }

        public void Actualizar(
            CorreoContacto correoContacto)
        {
            CorreoContactoValidador
                .ValidarParaActualizar(
                    correoContacto);

            correoContactoRepositorio
                .Actualizar(
                    correoContacto);
        }

        public void Eliminar(
            int idCorreoContacto)
        {
            CorreoContactoValidador
                .ValidarIdCorreoContacto(
                    idCorreoContacto);

            correoContactoRepositorio
                .Eliminar(
                    idCorreoContacto);
        }

        public List<CorreoContacto> ListarPorContacto(
                int idContacto)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            return correoContactoRepositorio
                .ListarPorContacto(
                    idContacto);
        }

        public void EstablecerPrincipal(
            int idCorreoContacto)
        {
            CorreoContactoValidador
                .ValidarIdCorreoContacto(
                    idCorreoContacto);

            correoContactoRepositorio
                .EstablecerPrincipal(
                    idCorreoContacto);
        }
    }
}