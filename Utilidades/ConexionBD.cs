using System.Configuration;
using Microsoft.Data.Sqlite;

namespace SistemaInventario.Utilidades
{
    public static class ConexionBD
    {
        public static SqliteConnection CrearConexion()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings["ConexionSQLite"];

            if (configuracion == null)
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión 'ConexionSQLite' en App.config.");
            }

            return new SqliteConnection(configuracion.ConnectionString);
        }
    }
}
