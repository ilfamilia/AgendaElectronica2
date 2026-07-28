using System;
using System.Configuration;

namespace AgendaElectronica2.AccesoDatos.Configuracion
{
    public static class ConfiguracionConexion
    {
        private const string NombreCadenaConexion = "ConexionAgendaElectronica";

        public static string ObtenerCadenaConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings[NombreCadenaConexion];

            if (configuracion == null ||
                string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new InvalidOperationException(
                    "No se encontró una cadena de conexión válida con el nombre '" +
                    NombreCadenaConexion +
                    "' en el archivo de configuración de la aplicación.");
            }

            return configuracion.ConnectionString;
        }
    }
}