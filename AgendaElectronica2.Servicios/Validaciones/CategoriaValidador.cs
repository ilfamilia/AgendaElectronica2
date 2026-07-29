using System.Text.RegularExpressions;
using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Excepciones;

namespace AgendaElectronica2.LogicaNegocio.Validaciones
{
    public static class CategoriaValidador
    {
        public static void ValidarParaInsertar(
            Categoria categoria)
        {
            ValidarObjeto(categoria);
            NormalizarTextos(categoria);
            ValidarDatosComunes(categoria);
        }

        public static void ValidarParaActualizar(
            Categoria categoria)
        {
            ValidarObjeto(categoria);
            ValidarIdCategoria(
                categoria.IdCategoria);

            NormalizarTextos(categoria);
            ValidarDatosComunes(categoria);
        }

        public static void ValidarIdCategoria(
            int idCategoria)
        {
            if (idCategoria <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador de la categoría debe ser mayor que cero.");
            }
        }

        private static void ValidarObjeto(
            Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ExcepcionNegocio(
                    "La categoría no puede ser nula.");
            }
        }

        private static void ValidarDatosComunes(
            Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(
                categoria.Nombre))
            {
                throw new ExcepcionNegocio(
                    "El nombre de la categoría es obligatorio.");
            }

            ValidarLongitud(
                categoria.Nombre,
                80,
                "El nombre de la categoría");

            ValidarLongitud(
                categoria.Descripcion,
                250,
                "La descripción de la categoría");

            ValidarLongitud(
                categoria.ColorHexadecimal,
                7,
                "El color hexadecimal");

            ValidarColorHexadecimal(
                categoria.ColorHexadecimal);
        }

        private static void ValidarColorHexadecimal(
            string colorHexadecimal)
        {
            if (string.IsNullOrEmpty(
                colorHexadecimal))
            {
                return;
            }

            bool formatoValido =
                Regex.IsMatch(
                    colorHexadecimal,
                    "^#[0-9A-Fa-f]{6}$");

            if (!formatoValido)
            {
                throw new ExcepcionNegocio(
                    "El color debe tener un formato hexadecimal válido, por ejemplo: #0F172A.");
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
            Categoria categoria)
        {
            categoria.Nombre =
                NormalizarTexto(
                    categoria.Nombre);

            categoria.Descripcion =
                NormalizarTexto(
                    categoria.Descripcion);

            categoria.ColorHexadecimal =
                NormalizarTexto(
                    categoria.ColorHexadecimal);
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