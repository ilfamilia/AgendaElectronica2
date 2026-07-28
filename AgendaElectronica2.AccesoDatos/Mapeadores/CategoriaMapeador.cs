using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class CategoriaMapeador
    {
        public static Categoria Mapear(
            SqlDataReader lector)
        {
            return new Categoria
            {
                IdCategoria =
                    Convert.ToInt32(
                        lector["IdCategoria"]),

                Nombre =
                    Convert.ToString(
                        lector["Nombre"]),

                Descripcion =
                    lector["Descripcion"] ==
                    DBNull.Value
                        ? null
                        : Convert.ToString(
                            lector["Descripcion"]),

                ColorHexadecimal =
                    lector["ColorHexadecimal"] ==
                    DBNull.Value
                        ? null
                        : Convert.ToString(
                            lector["ColorHexadecimal"]),

                FechaCreacion =
                    Convert.ToDateTime(
                        lector["FechaCreacion"])
            };
        }
    }
}