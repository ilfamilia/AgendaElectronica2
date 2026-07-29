using System;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.Entidades.Enums;
using AgendaElectronica2.LogicaNegocio.Excepciones;

namespace AgendaElectronica2.LogicaNegocio.Validaciones
{
    public static class TelefonoContactoValidador
    {
        public static void ValidarParaInsertar(
            TelefonoContacto telefonoContacto)
        {
            ValidarObjeto(telefonoContacto);

            ContactoValidador.ValidarIdContacto(
                telefonoContacto.IdContacto);

            NormalizarTexto(telefonoContacto);
            ValidarDatosComunes(telefonoContacto);
        }

        public static void ValidarParaActualizar(
            TelefonoContacto telefonoContacto)
        {
            ValidarObjeto(telefonoContacto);

            ValidarIdTelefonoContacto(
                telefonoContacto.IdTelefonoContacto);

            NormalizarTexto(telefonoContacto);
            ValidarDatosComunes(telefonoContacto);
        }

        public static void ValidarIdTelefonoContacto(
            int idTelefonoContacto)
        {
            if (idTelefonoContacto <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del teléfono debe ser mayor que cero.");
            }
        }

        private static void ValidarObjeto(
            TelefonoContacto telefonoContacto)
        {
            if (telefonoContacto == null)
            {
                throw new ExcepcionNegocio(
                    "El teléfono del contacto no puede ser nulo.");
            }
        }

        private static void ValidarDatosComunes(
            TelefonoContacto telefonoContacto)
        {
            if (string.IsNullOrWhiteSpace(
                telefonoContacto.Numero))
            {
                throw new ExcepcionNegocio(
                    "El número de teléfono es obligatorio.");
            }

            if (telefonoContacto.Numero.Length > 25)
            {
                throw new ExcepcionNegocio(
                    "El número de teléfono no puede exceder los 25 caracteres.");
            }

            if (!Enum.IsDefined(
                typeof(TipoTelefono),
                telefonoContacto.TipoTelefono))
            {
                throw new ExcepcionNegocio(
                    "El tipo de teléfono no es válido.");
            }
        }

        private static void NormalizarTexto(
            TelefonoContacto telefonoContacto)
        {
            telefonoContacto.Numero =
                string.IsNullOrWhiteSpace(
                    telefonoContacto.Numero)
                    ? null
                    : telefonoContacto.Numero.Trim();
        }
    }
}