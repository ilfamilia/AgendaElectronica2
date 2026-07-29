using System;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Excepciones;

namespace AgendaElectronica2.LogicaNegocio.Validaciones
{
    public static class ContactoValidador
    {
        public static void ValidarParaInsertar(
            Contacto contacto)
        {
            ValidarObjeto(contacto);
            NormalizarTextos(contacto);
            ValidarDatosComunes(contacto);
        }

        public static void ValidarParaActualizar(
            Contacto contacto)
        {
            ValidarObjeto(contacto);
            ValidarIdContacto(contacto.IdContacto);
            NormalizarTextos(contacto);
            ValidarDatosComunes(contacto);
        }

        public static void ValidarIdContacto(
            int idContacto)
        {
            if (idContacto <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador del contacto debe ser mayor que cero.");
            }
        }

        public static string ValidarCriterioOrden(
            string criterioOrden)
        {
            if (string.IsNullOrWhiteSpace(
                criterioOrden))
            {
                return "NombreAscendente";
            }

            string criterioNormalizado =
                criterioOrden.Trim();

            switch (criterioNormalizado)
            {
                case "NombreAscendente":
                case "NombreDescendente":
                case "MasRecientes":
                case "MasAntiguos":
                case "Cumpleanos":
                    return criterioNormalizado;

                default:
                    throw new ExcepcionNegocio(
                        "El criterio de ordenamiento no es válido.");
            }
        }

        public static string ValidarTextoBusqueda(
            string textoBusqueda)
        {
            if (string.IsNullOrWhiteSpace(
                textoBusqueda))
            {
                return string.Empty;
            }

            string textoNormalizado =
                textoBusqueda.Trim();

            if (textoNormalizado.Length > 150)
            {
                throw new ExcepcionNegocio(
                    "El texto de búsqueda no puede exceder los 150 caracteres.");
            }

            return textoNormalizado;
        }

        public static void ValidarCantidadDiasCumpleanos(
            int cantidadDias)
        {
            if (cantidadDias < 0 ||
                cantidadDias > 366)
            {
                throw new ExcepcionNegocio(
                    "La cantidad de días debe estar entre 0 y 366.");
            }
        }

        private static void ValidarObjeto(
            Contacto contacto)
        {
            if (contacto == null)
            {
                throw new ExcepcionNegocio(
                    "El contacto no puede ser nulo.");
            }
        }

        private static void ValidarDatosComunes(
    Contacto contacto)
        {
            if (string.IsNullOrWhiteSpace(
                contacto.Nombres))
            {
                throw new ExcepcionNegocio(
                    "Los nombres del contacto son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(
                contacto.Apellidos))
            {
                throw new ExcepcionNegocio(
                    "Los apellidos del contacto son obligatorios.");
            }

            ValidarLongitud(
                contacto.Nombres,
                80,
                "Los nombres");

            ValidarLongitud(
                contacto.Apellidos,
                80,
                "Los apellidos");

            ValidarLongitud(
                contacto.Empresa,
                100,
                "La empresa");

            ValidarLongitud(
                contacto.Cargo,
                100,
                "El cargo");

            ValidarLongitud(
                contacto.Direccion,
                250,
                "La dirección");

            ValidarLongitud(
                contacto.RutaFotografia,
                500,
                "La ruta de la fotografía");

            if (contacto.FechaNacimiento.HasValue &&
                contacto.FechaNacimiento.Value.Date >
                DateTime.Today)
            {
                throw new ExcepcionNegocio(
                    "La fecha de nacimiento no puede ser posterior a la fecha actual.");
            }

            if (contacto.FechaNacimiento.HasValue &&
                contacto.FechaNacimiento.Value.Date <
                DateTime.Today.AddYears(-120))
            {
                throw new ExcepcionNegocio(
                    "La fecha de nacimiento no puede representar una edad mayor de 120 años.");
            }
        }

        private static void ValidarLongitud(
            string valor,
            int longitudMaxima,
            string nombreCampo)
        {
            if (!string.IsNullOrEmpty(valor) &&
                valor.Length > longitudMaxima)
            {
                throw new ExcepcionNegocio(
                    string.Format(
                        "{0} no puede exceder los {1} caracteres.",
                        nombreCampo,
                        longitudMaxima));
            }
        }

        private static void NormalizarTextos(
            Contacto contacto)
        {
            contacto.Nombres =
                NormalizarTexto(contacto.Nombres);

            contacto.Apellidos =
                NormalizarTexto(contacto.Apellidos);

            contacto.Empresa =
                NormalizarTexto(contacto.Empresa);

            contacto.Cargo =
                NormalizarTexto(contacto.Cargo);

            contacto.Direccion =
                NormalizarTexto(contacto.Direccion);

            contacto.RutaFotografia =
                NormalizarTexto(
                    contacto.RutaFotografia);
        }

        private static string NormalizarTexto(
            string valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? null
                : valor.Trim();
        }
    }
}