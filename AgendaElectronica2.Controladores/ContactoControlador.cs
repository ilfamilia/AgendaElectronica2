using System;
using System.Collections.Generic;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Controladores
{
    public class ContactoControlador
    {
        private readonly ContactoServicio contactoServicio;

        public ContactoControlador(
            ContactoServicio contactoServicio)
        {
            if (contactoServicio == null)
            {
                throw new ArgumentNullException(
                    nameof(contactoServicio));
            }

            this.contactoServicio =
                contactoServicio;
        }

        public int Insertar(Contacto contacto)
        {
            return contactoServicio.Insertar(
                contacto);
        }

        public void Actualizar(Contacto contacto)
        {
            contactoServicio.Actualizar(
                contacto);
        }

        public void Eliminar(int idContacto)
        {
            contactoServicio.Eliminar(
                idContacto);
        }

        public ContactoDetalleDto ObtenerDetalle(
            int idContacto)
        {
            return contactoServicio.ObtenerDetalle(
                idContacto);
        }

        public List<ContactoResumenDto> Listar(
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            return contactoServicio.Listar(
                idCategoria,
                soloFavoritos,
                criterioOrden);
        }

        public List<ContactoResumenDto> Buscar(
            string textoBusqueda,
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            return contactoServicio.Buscar(
                textoBusqueda,
                idCategoria,
                soloFavoritos,
                criterioOrden);
        }

        public void CambiarFavorito(
            int idContacto,
            bool esFavorito)
        {
            contactoServicio.CambiarFavorito(
                idContacto,
                esFavorito);
        }

        public List<ProximoCumpleanosDto> ListarCumpleanosProximos(
            int cantidadDias = 30)
        {
            return contactoServicio.ListarCumpleanosProximos(
                cantidadDias);
        }

        public ContadoresContactoDto ObtenerContadores()
        {
            return contactoServicio.ObtenerContadores();
        }

        public List<ActividadRecienteDto> ListarActividadReciente(
            int cantidadRegistros = 5)
        {
            return contactoServicio
                .ListarActividadReciente(
                    cantidadRegistros);
        }
    }
}