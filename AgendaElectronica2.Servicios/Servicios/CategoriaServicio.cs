using System;
using System.Collections.Generic;
using AgendaElectronica2.AccesoDatos.Repositorios;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Validaciones;

namespace AgendaElectronica2.LogicaNegocio.Servicios
{
    public class CategoriaServicio
    {
        private readonly CategoriaRepositorio categoriaRepositorio;

        public CategoriaServicio(
            CategoriaRepositorio categoriaRepositorio)
        {
            if (categoriaRepositorio == null)
            {
                throw new ArgumentNullException(
                    nameof(categoriaRepositorio));
            }

            this.categoriaRepositorio =
                categoriaRepositorio;
        }

        public int Insertar(
            Categoria categoria)
        {
            CategoriaValidador.ValidarParaInsertar(
                categoria);

            return categoriaRepositorio.Insertar(
                categoria);
        }

        public void Actualizar(
            Categoria categoria)
        {
            CategoriaValidador.ValidarParaActualizar(
                categoria);

            categoriaRepositorio.Actualizar(
                categoria);
        }

        public void Eliminar(
            int idCategoria)
        {
            CategoriaValidador.ValidarIdCategoria(
                idCategoria);

            categoriaRepositorio.Eliminar(
                idCategoria);
        }

        public List<CategoriaResumenDto> Listar()
        {
            return categoriaRepositorio.Listar();
        }
    }
}