using System;
using System.Collections.Generic;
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

        public List<ContactoResumenDto> Listar(
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            string criterioValidado =
                ContactoValidador.ValidarCriterioOrden(
                    criterioOrden);

            return contactoRepositorio.Listar(
                idCategoria,
                soloFavoritos,
                criterioValidado);
        }

        public List<ContactoResumenDto> Buscar(
            string textoBusqueda,
            int? idCategoria = null,
            bool? soloFavoritos = null,
            string criterioOrden = "NombreAscendente")
        {
            string textoValidado =
                ContactoValidador.ValidarTextoBusqueda(
                    textoBusqueda);

            string criterioValidado =
                ContactoValidador.ValidarCriterioOrden(
                    criterioOrden);

            return contactoRepositorio.Buscar(
                textoValidado,
                idCategoria,
                soloFavoritos,
                criterioValidado);
        }

        public void CambiarFavorito(
            int idContacto,
            bool esFavorito)
        {
            ContactoValidador.ValidarIdContacto(
                idContacto);

            contactoRepositorio.CambiarFavorito(
                idContacto,
                esFavorito);
        }

        public List<ProximoCumpleanosDto> ListarCumpleanosProximos(
            int cantidadDias = 30)
        {
            ContactoValidador
                .ValidarCantidadDiasCumpleanos(
                    cantidadDias);

            return contactoRepositorio
                .ListarCumpleanosProximos(
                    cantidadDias);
        }

        public ContadoresContactoDto ObtenerContadores()
        {
            return contactoRepositorio.ObtenerContadores();
        }

        public List<ActividadRecienteDto> ListarActividadReciente(
            int cantidadRegistros = 5)
        {
            if (cantidadRegistros <= 0 ||
                cantidadRegistros > 20)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(cantidadRegistros),
                    "La cantidad de registros debe estar entre 1 y 20.");
            }

            return contactoRepositorio
                .ListarActividadReciente(
                    cantidadRegistros);
        }
    }
}