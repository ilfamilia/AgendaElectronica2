using AgendaElectronica2.Entidades.Entidades;
using AgendaElectronica2.LogicaNegocio.Excepciones;

namespace AgendaElectronica2.LogicaNegocio.Validaciones
{
    public static class NotaContactoValidador
    {
        public static void ValidarParaInsertar(
            NotaContacto notaContacto)
        {
            ValidarObjeto(notaContacto);

            ContactoValidador.ValidarIdContacto(
                notaContacto.IdContacto);

            NormalizarTextos(notaContacto);
            ValidarDatosComunes(notaContacto);
        }

        public static void ValidarParaActualizar(
            NotaContacto notaContacto)
        {
            ValidarObjeto(notaContacto);

            ValidarIdNotaContacto(
                notaContacto.IdNotaContacto);

            NormalizarTextos(notaContacto);
            ValidarDatosComunes(notaContacto);
        }

        public static void ValidarIdNotaContacto(
            int idNotaContacto)
        {
            if (idNotaContacto <= 0)
            {
                throw new ExcepcionNegocio(
                    "El identificador de la nota debe ser mayor que cero.");
            }
        }

        private static void ValidarObjeto(
            NotaContacto notaContacto)
        {
            if (notaContacto == null)
            {
                throw new ExcepcionNegocio(
                    "La nota del contacto no puede ser nula.");
            }
        }

        private static void ValidarDatosComunes(
            NotaContacto notaContacto)
        {
            if (string.IsNullOrWhiteSpace(
                notaContacto.Titulo))
            {
                throw new ExcepcionNegocio(
                    "El título de la nota es obligatorio.");
            }

            if (notaContacto.Titulo.Length > 100)
            {
                throw new ExcepcionNegocio(
                    "El título de la nota no puede exceder los 100 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(
                notaContacto.Contenido))
            {
                throw new ExcepcionNegocio(
                    "El contenido de la nota es obligatorio.");
            }
        }

        private static void NormalizarTextos(
            NotaContacto notaContacto)
        {
            notaContacto.Titulo =
                NormalizarTexto(
                    notaContacto.Titulo);

            notaContacto.Contenido =
                NormalizarTexto(
                    notaContacto.Contenido);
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