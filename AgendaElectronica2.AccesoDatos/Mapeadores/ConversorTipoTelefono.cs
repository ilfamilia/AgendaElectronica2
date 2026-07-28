using System;
using AgendaElectronica2.Entidades.Enums;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class ConversorTipoTelefono
    {
        public static string ConvertirATexto(TipoTelefono tipoTelefono)
        {
            switch (tipoTelefono)
            {
                case TipoTelefono.Movil:
                    return "Móvil";

                case TipoTelefono.Casa:
                    return "Casa";

                case TipoTelefono.Trabajo:
                    return "Trabajo";

                case TipoTelefono.Otro:
                    return "Otro";

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(tipoTelefono),
                        tipoTelefono,
                        "El tipo de teléfono indicado no es válido.");
            }
        }

        public static TipoTelefono ConvertirAEnum(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException(
                    "El valor del tipo de teléfono no puede estar vacío.",
                    nameof(valor));
            }

            switch (valor.Trim())
            {
                case "Móvil":
                case "Movil":
                    return TipoTelefono.Movil;

                case "Casa":
                    return TipoTelefono.Casa;

                case "Trabajo":
                    return TipoTelefono.Trabajo;

                case "Otro":
                    return TipoTelefono.Otro;

                default:
                    throw new ArgumentException(
                        "El valor '" + valor +
                        "' no corresponde a un tipo de teléfono válido.",
                        nameof(valor));
            }
        }
    }
}