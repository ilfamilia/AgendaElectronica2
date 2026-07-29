using System;
using System.Collections.Generic;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Controladores
{
    public class CorreoContactoControlador
    {
        private readonly CorreoContactoServicio
            correoContactoServicio;

        public CorreoContactoControlador(
            CorreoContactoServicio
                correoContactoServicio)
        {
            if (correoContactoServicio == null)
            {
                throw new ArgumentNullException(
                    nameof(
                        correoContactoServicio));
            }

            this.correoContactoServicio =
                correoContactoServicio;
        }

        public int Insertar(
            CorreoContacto correoContacto)
        {
            return correoContactoServicio
                .Insertar(
                    correoContacto);
        }

        public void Actualizar(
            CorreoContacto correoContacto)
        {
            correoContactoServicio
                .Actualizar(
                    correoContacto);
        }

        public void Eliminar(
            int idCorreoContacto)
        {
            correoContactoServicio
                .Eliminar(
                    idCorreoContacto);
        }

        public List<CorreoContacto> ListarPorContacto(
            int idContacto)
        {
            return correoContactoServicio
                .ListarPorContacto(
                    idContacto);
        }

        public void EstablecerPrincipal(
            int idCorreoContacto)
        {
            correoContactoServicio
                .EstablecerPrincipal(
                    idCorreoContacto);
        }
    }
}