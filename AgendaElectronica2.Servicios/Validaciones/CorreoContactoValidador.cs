using System;
using System.Net.Mail;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.Entidades.Enums;
using AgendaElectronica2.LogicaNegocio.Excepciones;

namespace AgendaElectronica2.LogicaNegocio.Validaciones
{
    public static class CorreoContactoValidador
    {
        public static void ValidarParaInsertar(
            CorreoContacto correoContacto)
        {
            ValidarObjeto(correoContacto);

            ContactoValidador.ValidarIdContacto(
                correoContacto.IdContacto);

            NormalizarTexto(correoContacto);
            ValidarDatosComunes(correoContacto);
        }

        public static void ValidarParaActualizar(
            CorreoContacto correoContacto)
        {
            ValidarObjeto(correoContacto);

            ValidarIdCorreoContacto(
                correoContacto.IdCorreoContacto);

            NormalizarTexto(correoContacto);
            ValidarDatosComunes(correoContacto);
        }

        public static void ValidarIdCorreoContacto(
            int idCorreoContacto)
        {
            if (idCorreoContacto <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del correo debe ser mayor que cero.");
            }
        }

        private static void ValidarObjeto(
            CorreoContacto correoContacto)
        {
            if (correoContacto == null)
            {
                throw new ExcepcionNegocio(
                    "El correo del contacto no puede ser nulo.");
            }
        }

        private static void ValidarDatosComunes(
            CorreoContacto correoContacto)
        {
            if (string.IsNullOrWhiteSpace(
                correoContacto.CorreoElectronico))
            {
                throw new ExcepcionNegocio(
                    "El correo electrónico es obligatorio.");
            }

            if (correoContacto.CorreoElectronico.Length > 150)
            {
                throw new ExcepcionNegocio(
                    "El correo electrónico no puede exceder los 150 caracteres.");
            }

            try
            {
                MailAddress direccion =
                    new MailAddress(
                        correoContacto.CorreoElectronico);

                if (direccion.Address !=
                    correoContacto.CorreoElectronico)
                {
                    throw new ExcepcionNegocio(
                        "El formato del correo electrónico no es válido.");
                }
            }
            catch
            {
                throw new ExcepcionNegocio(
                    "El formato del correo electrónico no es válido.");
            }

            if (!Enum.IsDefined(
                typeof(TipoCorreo),
                correoContacto.TipoCorreo))
            {
                throw new ExcepcionNegocio(
                    "El tipo de correo no es válido.");
            }
        }

        private static void NormalizarTexto(
            CorreoContacto correoContacto)
        {
            correoContacto.CorreoElectronico =
                string.IsNullOrWhiteSpace(
                    correoContacto.CorreoElectronico)
                    ? null
                    : correoContacto
                        .CorreoElectronico
                        .Trim();
        }
    }
}