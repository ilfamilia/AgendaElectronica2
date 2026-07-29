using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Conexion;
using AgendaElectronica2.AccesoDatos.Mapeadores;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Repositorios
{
    public class CorreoContactoRepositorio
    {
        private readonly ProveedorConexion proveedorConexion;

        public CorreoContactoRepositorio()
        {
            proveedorConexion =
                new ProveedorConexion();
        }

        public int Insertar(
            CorreoContacto correoContacto)
        {
            if (correoContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(correoContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_CorreoContacto_Insertar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdContacto",
                        SqlDbType.Int).Value =
                        correoContacto.IdContacto;

                    comando.Parameters.Add(
                        "@CorreoElectronico",
                        SqlDbType.NVarChar,
                        150).Value =
                        correoContacto.CorreoElectronico;

                    comando.Parameters.Add(
                        "@TipoCorreo",
                        SqlDbType.NVarChar,
                        30).Value =
                        ConversorTipoCorreo.ConvertirATexto(
                            correoContacto.TipoCorreo);

                    comando.Parameters.Add(
                        "@EsPrincipal",
                        SqlDbType.Bit).Value =
                        correoContacto.EsPrincipal;

                    SqlParameter parametroId =
                        comando.Parameters.Add(
                            "@IdCorreoContacto",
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
            CorreoContacto correoContacto)
        {
            if (correoContacto == null)
            {
                throw new ArgumentNullException(
                    nameof(correoContacto));
            }

            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_CorreoContacto_Actualizar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdCorreoContacto",
                        SqlDbType.Int).Value =
                        correoContacto.IdCorreoContacto;

                    comando.Parameters.Add(
                        "@CorreoElectronico",
                        SqlDbType.NVarChar,
                        150).Value =
                        correoContacto.CorreoElectronico;

                    comando.Parameters.Add(
                        "@TipoCorreo",
                        SqlDbType.NVarChar,
                        30).Value =
                        ConversorTipoCorreo.ConvertirATexto(
                            correoContacto.TipoCorreo);

                    comando.Parameters.Add(
                        "@EsPrincipal",
                        SqlDbType.Bit).Value =
                        correoContacto.EsPrincipal;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int idCorreoContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_CorreoContacto_Eliminar",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdCorreoContacto",
                        SqlDbType.Int).Value =
                        idCorreoContacto;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<CorreoContacto> ListarPorContacto(
            int idContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_CorreoContacto_ListarPorContacto",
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
                        List<CorreoContacto> correos =
                            new List<CorreoContacto>();

                        while (lector.Read())
                        {
                            correos.Add(
                                CorreoContactoMapeador.Mapear(
                                    lector));
                        }

                        return correos;
                    }
                }
            }
        }

        public void EstablecerPrincipal(
            int idCorreoContacto)
        {
            using (SqlConnection conexion =
                proveedorConexion.CrearConexion())
            {
                using (SqlCommand comando = new SqlCommand(
                    "dbo.sp_CorreoContacto_EstablecerPrincipal",
                    conexion))
                {
                    comando.CommandType =
                        CommandType.StoredProcedure;

                    comando.Parameters.Add(
                        "@IdCorreoContacto",
                        SqlDbType.Int).Value =
                        idCorreoContacto;

                    conexion.Open();

                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}