using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.DTOs;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class CategoriaAsignadaMapeador
    {
        public static CategoriaAsignadaDto Mapear(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new CategoriaAsignadaDto
            {
                IdCategoria = Convert.ToInt32(
                    lector["IdCategoria"]),

                Nombre = Convert.ToString(
                    lector["Nombre"]),

                Descripcion =
                    lector["Descripcion"] == DBNull.Value
                        ? null
                        : Convert.ToString(
                            lector["Descripcion"]),

                ColorHexadecimal = Convert.ToString(
                    lector["ColorHexadecimal"]),

                FechaAsignacion = Convert.ToDateTime(
                    lector["FechaAsignacion"])
            };
        }
    }
}