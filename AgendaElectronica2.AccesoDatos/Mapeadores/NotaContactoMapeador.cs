using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class NotaContactoMapeador
    {
        public static NotaContacto Mapear(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new NotaContacto
            {
                IdNotaContacto = Convert.ToInt32(
                    lector["IdNotaContacto"]),

                IdContacto = Convert.ToInt32(
                    lector["IdContacto"]),

                Titulo = lector["Titulo"] == DBNull.Value
                    ? null
                    : Convert.ToString(
                        lector["Titulo"]),

                Contenido = Convert.ToString(
                    lector["Contenido"]),

                FechaCreacion = Convert.ToDateTime(
                    lector["FechaCreacion"]),

                FechaModificacion = Convert.ToDateTime(
                    lector["FechaModificacion"])
            };
        }
    }
}