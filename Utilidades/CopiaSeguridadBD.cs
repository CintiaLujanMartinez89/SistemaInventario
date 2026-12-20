using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace SistemaInventario.Utilidades
{
    public static class CopiaSeguridadBD
    {
        public static void Crear(string rutaDestino)
        {
            if (string.IsNullOrWhiteSpace(rutaDestino))
            {
                throw new ArgumentException("Selecciona dónde guardar la copia.", "rutaDestino");
            }

            string rutaCompleta = Path.GetFullPath(rutaDestino);
            string carpeta = Path.GetDirectoryName(rutaCompleta);
            if (!Directory.Exists(carpeta))
            {
                throw new DirectoryNotFoundException("La carpeta seleccionada no existe.");
            }

            using (SqliteConnection origen = ConexionBD.CrearConexion())
            {
                SqliteConnectionStringBuilder configuracionOrigen =
                    new SqliteConnectionStringBuilder(origen.ConnectionString);
                string rutaOrigen = Path.GetFullPath(configuracionOrigen.DataSource);
                if (string.Equals(rutaOrigen, rutaCompleta, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("La copia debe guardarse en una ruta distinta de la base de datos activa.");
                }

                SqliteConnectionStringBuilder configuracionDestino = new SqliteConnectionStringBuilder
                {
                    DataSource = rutaCompleta,
                    ForeignKeys = true
                };

                using (SqliteConnection destino = new SqliteConnection(configuracionDestino.ConnectionString))
                {
                    origen.Open();
                    destino.Open();
                    origen.BackupDatabase(destino);
                }
            }
        }
    }
}
