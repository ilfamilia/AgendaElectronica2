using System;
using System.Data.SqlClient;
using AgendaElectronica2.Entidades.Entidades;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class TelefonoContactoMapeador
    {
        public static TelefonoContacto Mapear(
            SqlDataReader lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(
                    nameof(lector));
            }

            return new TelefonoContacto
            {
                IdTelefonoContacto = Convert.ToInt32(
                    lector["IdTelefonoContacto"]),

                IdContacto = Convert.ToInt32(
                    lector["IdContacto"]),

                Numero = Convert.ToString(
                    lector["Numero"]),

                TipoTelefono =
                    ConversorTipoTelefono.ConvertirAEnum(
                        Convert.ToString(
                            lector["TipoTelefono"])),

                EsPrincipal = Convert.ToBoolean(
                    lector["EsPrincipal"]),

                FechaCreacion = Convert.ToDateTime(
                    lector["FechaCreacion"])
            };
        }
    }
}