using System;
using System.Data;
using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Conexion;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Repositorios
{
    public class NotaContactoRepositorio
    {
        private readonly ProveedorConexion proveedorConexion;

        public NotaContactoRepositorio()
        {
            proveedorConexion =
                new ProveedorConexion();
        }

        public int Insertar(
            NotaContacto notaContacto)
        {
            if (notaContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(notaContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_NotaContacto_Insertar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        notaContacto.IdContacto;

                    comando.Parameters.Add(
                        "@Titulo",
                        SqlDbType.NVarChar,
                        100).Value =
                        notaContacto.Titulo;

                    comando.Parameters.Add(
                        "@Contenido",
                        SqlDbType.NVarChar,
                        -1).Value =
                        notaContacto.Contenido;

                    SqlParameter parametroIdNotaContacto =
                        comando.Parameters.Add(
                            "@IdNotaContacto",
                            SqlDbType.Int);

                    parametroIdNotaContacto.Direction =
                        ParameterDirection.Output;

                    conexion.Open();

                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(
                        parametroIdNotaContacto.Value);
                }
            }
        }

        public void Actualizar(
    NotaContacto notaContacto)
        {
            if (notaContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(notaContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_NotaContacto_Actualizar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdNotaContacto",
                        SqlDbType.Int).Value =
                        notaContacto.IdNotaContacto;

                    comando.Parameters.Add(
                        "@Titulo",
                        SqlDbType.NVarChar,
                        100).Value =
                        notaContacto.Titulo;

                    comando.Parameters.Add(
                        "@Contenido",
                        SqlDbType.NVarChar,
                        -1).Value =
                        notaContacto.Contenido;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(
    int idNotaContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando =
                    new SqlCommand(
                        "dbo.sp_NotaContacto_Eliminar",
                        conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdNotaContacto",
                        SqlDbType.Int).Value =
                        idNotaContacto;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}