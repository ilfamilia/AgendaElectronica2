using System;
using System.Collections.Generic;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Validaciones;

namespace AgendaElectronica2.LogicaNegocio.Servicios
{
    public class NotaContactoServicio
    {
        private readonly NotaContactoRepositorio
            notaContactoRepositorio;

        public NotaContactoServicio(
            NotaContactoRepositorio
                notaContactoRepositorio)
        {
            if (notaContactoRepositorio == null)
            {
                throw new ArgumentNullException(
                    nameof(notaContactoRepositorio));
            }

            this.notaContactoRepositorio =
                notaContactoRepositorio;
        }

        public int Insertar(
            NotaContacto notaContacto)
        {
            NotaContactoValidador
                .ValidarParaInsertar(
                    notaContacto);

            return notaContactoRepositorio
                .Insertar(
                    notaContacto);
        }

        public void Actualizar(
            NotaContacto notaContacto)
        {
            NotaContactoValidador
                .ValidarParaActualizar(
                    notaContacto);

            notaContactoRepositorio
                .Actualizar(
                    notaContacto);
        }

        public void Eliminar(
            int idNotaContacto)
        {
            NotaContactoValidador
                .ValidarIdNotaContacto(
                    idNotaContacto);

            notaContactoRepositorio
                .Eliminar(
                    idNotaContacto);
        }

        public List<NotaContacto> ListarPorContacto(
                int idContacto)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            return notaContactoRepositorio
                .ListarPorContacto(
                    idContacto);
        }
    }
}