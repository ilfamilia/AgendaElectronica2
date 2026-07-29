using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Conexion;
using AgendaElectronica2.AccesoDatos.Mapeadores;
using AgendaElectronica2.Entidades.DTOs;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Repositorios
{
    public class CategoriaRepositorio
    {
        private readonly ProveedorConexion proveedorConexion;

        public CategoriaRepositorio()
        {
            proveedorConexion =
                new ProveedorConexion();
        }

        public int Insertar(
            Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(
                    nameof(categoria));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_Categoria_Insertar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@Nombre",
                        SqlDbType.NVarChar,
                        80).Value =
                        categoria.Nombre;

                    comando.Parameters.Add(
                        "@Descripcion",
                        SqlDbType.NVarChar,
                        250).Value =
                        ObtenerValorCadena(
                            categoria.Descripcion);

                    comando.Parameters.Add(
                        "@ColorHexadecimal",
                        SqlDbType.NVarChar,
                        7).Value =
                        ObtenerValorCadena(
                            categoria.ColorHexadecimal);

                    SqlParameter parametroIdCategoria =
                        comando.Parameters.Add(
                            "@IdCategoria",
                            SqlDbType.Int);

                    parametroIdCategoria.Direction =
                        ParameterDirection.Output;

                    conexion.Open();

                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(
                        parametroIdCategoria.Value);
                }
            }
        }

        public void Actualizar(
            Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(
                    nameof(categoria));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_Categoria_Actualizar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdCategoria",
                        SqlDbType.Int).Value =
                        categoria.IdCategoria;

                    comando.Parameters.Add(
                        "@Nombre",
                        SqlDbType.NVarChar,
                        80).Value =
                        categoria.Nombre;

                    comando.Parameters.Add(
                        "@Descripcion",
                        SqlDbType.NVarChar,
                        250).Value =
                        ObtenerValorCadena(
                            categoria.Descripcion);

                    comando.Parameters.Add(
                        "@ColorHexadecimal",
                        SqlDbType.NVarChar,
                        7).Value =
                        ObtenerValorCadena(
                            categoria.ColorHexadecimal);

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int idCategoria)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_Categoria_Eliminar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdCategoria",
                        SqlDbType.Int).Value =
                        idCategoria;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<CategoriaResumenDto> Listar()
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_Categoria_Listar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<CategoriaResumenDto> categorias =
                            new List<CategoriaResumenDto>();

                        while (lector.Read())
                        {
                            categorias.Add(
                                CategoriaMapeador.MapearResumen(
                                    lector));
                        }

                        return categorias;
                    }
                }
            }
        }

        public void AsignarAContacto(
            int idContacto,
            int idCategoria)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_ContactoCategoria_Asignar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        idContacto;

                    comando.Parameters.Add(
                        "@IdCategoria",
                        SqlDbType.Int).Value =
                        idCategoria;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void QuitarDeContacto(
            int idContacto,
            int idCategoria)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_ContactoCategoria_Eliminar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        idContacto;

                    comando.Parameters.Add(
                        "@IdCategoria",
                        SqlDbType.Int).Value =
                        idCategoria;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<CategoriaAsignadaDto> ListarPorContacto(
            int idContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_ContactoCategoria_ListarPorContacto",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        idContacto;

                    conexion.Open();

                    using (SqlDataReader lector =
                        comando.ExecuteReader())
                    {
                        List<CategoriaAsignadaDto> categorias =
                            new List<CategoriaAsignadaDto>();

                        while (lector.Read())
                        {
                            categorias.Add(
                                CategoriaAsignadaMapeador.Mapear(
                                    lector));
                        }

                        return categorias;
                    }
                }
            }
        }

        private object ObtenerValorCadena(
            string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return DBNull.Value;
            }

            return valor;
        }
    }
}