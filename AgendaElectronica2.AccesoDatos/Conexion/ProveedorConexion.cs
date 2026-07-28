using System.Data.SqlClient;
using AgendaElectronica2.AccesoDatos.Configuracion;

namespace AgendaElectronica2.AccesoDatos.Conexion
{
    public class ProveedorConexion
    {
        public SqlConnection CrearConexion()
        {
            string cadenaConexion =
                ConfiguracionConexion.ObtenerCadenaConexion();

            return new SqlConnection(cadenaConexion);
        }
    }
}