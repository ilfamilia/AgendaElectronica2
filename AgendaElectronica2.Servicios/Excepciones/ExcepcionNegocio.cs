using System;

namespace AgendaElectronica2.LogicaNegocio.Excepciones
{
    public class ExcepcionNegocio : Exception
    {
        public ExcepcionNegocio(string mensaje)
            : base(mensaje)
        {
        }

        public ExcepcionNegocio(
            string mensaje,
            Exception excepcionInterna)
            : base(mensaje, excepcionInterna)
        {
        }
    }
}