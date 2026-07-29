using System;
using System.Collections.Generic;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Servicios;

namespace AgendaElectronica2.Controladores
{
    public class CategoriaControlador
    {
        private readonly CategoriaServicio categoriaServicio;

        public CategoriaControlador(
            CategoriaServicio categoriaServicio)
        {
            if (categoriaServicio == null)
            {
                throw new ArgumentNullException(
                    nameof(categoriaServicio));
            }

            this.categoriaServicio =
                categoriaServicio;
        }

        public int Insertar(
            Categoria categoria)
        {
            return categoriaServicio.Insertar(
                categoria);
        }

        public void Actualizar(
            Categoria categoria)
        {
            categoriaServicio.Actualizar(
                categoria);
        }

        public void Eliminar(
            int idCategoria)
        {
            categoriaServicio.Eliminar(
                idCategoria);
        }

        public List<CategoriaResumenDto> Listar()
        {
            return categoriaServicio.Listar();
        }

        public void AsignarAContacto(
            int idContacto,
            int idCategoria)
        {
            categoriaServicio.AsignarAContacto(
                idContacto,
                idCategoria);
        }

        public void QuitarDeContacto(
            int idContacto,
            int idCategoria)
        {
            categoriaServicio.QuitarDeContacto(
                idContacto,
                idCategoria);
        }

        public List<CategoriaAsignadaDto> ListarPorContacto(
            int idContacto)
        {
            return categoriaServicio.ListarPorContacto(
                idContacto);
        }
    }
}