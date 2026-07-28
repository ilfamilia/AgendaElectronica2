using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Conexion;
using AgendaElectronica2.AccesoDatos.Mapeadores;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Repositorios
{
    public class TelefonoContactoRepositorio
    {
        private readonly ProveedorConexion proveedorConexion;

        public TelefonoContactoRepositorio()
        {
            proveedorConexion = new ProveedorConexion();
        }

        public int Insertar(
            TelefonoContacto telefonoContacto)
        {
            if (telefonoContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(telefonoContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_TelefonoContacto_Insertar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        telefonoContacto.IdContacto;

                    comando.Parameters.Add(
                        "@Numero",
                        SqlDbType.NVarChar,
                        25).Value =
                        telefonoContacto.Numero;

                    comando.Parameters.Add(
                        "@TipoTelefono",
                        SqlDbType.NVarChar,
                        30).Value =
                        ConversorTipoTelefono.ConvertirATexto(
                            telefonoContacto.TipoTelefono);

                    comando.Parameters.Add(
                        "@EsPrincipal",
                        SqlDbType.Bit).Value =
                        telefonoContacto.EsPrincipal;

                    SqlParameter parametroId =
                        comando.Parameters.Add(
                            "@IdTelefonoContacto",
                            SqlDbType.Int);

                    parametroId.Direction =
                        ParameterDirection.Output;

                    conexion.Open();

                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(
                        parametroId.Value);
                }
            }
        }

        public void Actualizar(
            TelefonoContacto telefonoContacto)
        {
            if (telefonoContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(telefonoContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_TelefonoContacto_Actualizar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdTelefonoContacto",
                        SqlDbType.Int).Value =
                        telefonoContacto.IdTelefonoContacto;

                    comando.Parameters.Add(
                        "@Numero",
                        SqlDbType.NVarChar,
                        25).Value =
                        telefonoContacto.Numero;

                    comando.Parameters.Add(
                        "@TipoTelefono",
                        SqlDbType.NVarChar,
                        30).Value =
                        ConversorTipoTelefono.ConvertirATexto(
                            telefonoContacto.TipoTelefono);

                    comando.Parameters.Add(
                        "@EsPrincipal",
                        SqlDbType.Bit).Value =
                        telefonoContacto.EsPrincipal;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int idTelefonoContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_TelefonoContacto_Eliminar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdTelefonoContacto",
                        SqlDbType.Int).Value =
                        idTelefonoContacto;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<TelefonoContacto> ListarPorContacto(
            int idContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_TelefonoContacto_ListarPorContacto",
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
                        List<TelefonoContacto> telefonos =
                            new List<TelefonoContacto>();

                        while (lector.Read())
                        {
                            telefonos.Add(
                                TelefonoContactoMapeador.Mapear(
                                    lector));
                        }

                        return telefonos;
                    }
                }
            }
        }

        public void EstablecerPrincipal(
            int idTelefonoContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_TelefonoContacto_EstablecerPrincipal",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdTelefonoContacto",
                        SqlDbType.Int).Value =
                        idTelefonoContacto;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}