using System;
using System.Configuration;
using System.IO;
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

            SqliteConnectionStringBuilder constructor =
                new SqliteConnectionStringBuilder(configuracion.ConnectionString);
            string rutaBaseDatos = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                constructor.DataSource);

            if (!File.Exists(rutaBaseDatos))
            {
                throw new FileNotFoundException(
                    "No se encontró la base de datos junto a la aplicación.",
                    rutaBaseDatos);
            }

            constructor.DataSource = rutaBaseDatos;
            return new SqliteConnection(constructor.ConnectionString);
        }
    }
}
