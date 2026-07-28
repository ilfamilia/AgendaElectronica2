using System;
using AgendaElectronica2.Entidades.Enums;

namespace AgendaElectronica2.AccesoDatos.Mapeadores
{
    public static class ConversorTipoCorreo
    {
        public static string ConvertirATexto(TipoCorreo tipoCorreo)
        {
            switch (tipoCorreo)
            {
                case TipoCorreo.Personal:
                    return "Personal";

                case TipoCorreo.Trabajo:
                    return "Trabajo";

                case TipoCorreo.Academico:
                    return "Académico";

                case TipoCorreo.Otro:
                    return "Otro";

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(tipoCorreo),
                        tipoCorreo,
                        "El tipo de correo indicado no es válido.");
            }
        }

        public static TipoCorreo ConvertirAEnum(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException(
                    "El valor del tipo de correo no puede estar vacío.",
                    nameof(valor));
            }

            switch (valor.Trim())
            {
                case "Personal":
                    return TipoCorreo.Personal;

                case "Trabajo":
                    return TipoCorreo.Trabajo;

                case "Académico":
                case "Academico":
                    return TipoCorreo.Academico;

                case "Otro":
                    return TipoCorreo.Otro;

                default:
                    throw new ArgumentException(
                        "El valor '" + valor +
                        "' no corresponde a un tipo de correo válido.",
                        nameof(valor));
            }
        }
    }
}