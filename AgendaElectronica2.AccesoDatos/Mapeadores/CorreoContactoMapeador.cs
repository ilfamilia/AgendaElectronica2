using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class CorreoContactoMapeador
    {
        public static CorreoContacto Mapear(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new CorreoContacto
            {
                IdCorreoContacto = Convert.ToInt32(
                    lector["IdCorreoContacto"]),

                IdContacto = Convert.ToInt32(
                    lector["IdContacto"]),

                CorreoElectronico = Convert.ToString(
                    lector["CorreoElectronico"]),

                TipoCorreo =
                    ConversorTipoCorreo.ConvertirAEnum(
                        Convert.ToString(
                            lector["TipoCorreo"])),

                EsPrincipal = Convert.ToBoolean(
                    lector["EsPrincipal"]),

                FechaCreacion = Convert.ToDateTime(
                    lector["FechaCreacion"])
            };
        }
    }
}