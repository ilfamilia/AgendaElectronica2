using System;
using System.Collections.Generic;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Controladores
{
    public class NotaContactoControlador
    {
        private readonly NotaContactoServicio
            notaContactoServicio;

        public NotaContactoControlador(
            NotaContactoServicio
                notaContactoServicio)
        {
            if (notaContactoServicio == null)
            {
                throw new ArgumentNullException(
                    nameof(
                        notaContactoServicio));
            }

            this.notaContactoServicio =
                notaContactoServicio;
        }

        public int Insertar(
            NotaContacto notaContacto)
        {
            return notaContactoServicio
                .Insertar(
                    notaContacto);
        }

        public void Actualizar(
            NotaContacto notaContacto)
        {
            notaContactoServicio
                .Actualizar(
                    notaContacto);
        }

        public void Eliminar(
            int idNotaContacto)
        {
            notaContactoServicio
                .Eliminar(
                    idNotaContacto);
        }

        public List<NotaContacto> ListarPorContacto(
            int idContacto)
        {
            return notaContactoServicio
                .ListarPorContacto(
                    idContacto);
        }
    }
}