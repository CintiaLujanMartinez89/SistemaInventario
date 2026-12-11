using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Dao
{
    public class ProveedorDao
    {
        public int Agregar(Proveedor proveedor)
        {
            ValidarProveedor(proveedor);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "INSERT INTO Proveedores (Nombre, Contacto, Telefono, CorreoElectronico, Direccion) " +
                        "VALUES (@Nombre, @Contacto, @Telefono, @CorreoElectronico, @Direccion); " +
                        "SELECT last_insert_rowid();";
                    AgregarParametrosProveedor(comando, proveedor);

                    int id = Convert.ToInt32(comando.ExecuteScalar());
                    proveedor.Id = id;
                    return id;
                }
            }
        }

        public List<Proveedor> ObtenerTodos()
        {
            List<Proveedor> proveedores = new List<Proveedor>();

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Nombre, Contacto, Telefono, CorreoElectronico, Direccion " +
                        "FROM Proveedores ORDER BY Nombre;";

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            proveedores.Add(LeerProveedor(lector));
                        }
                    }
                }
            }

            return proveedores;
        }

        public Proveedor ObtenerPorId(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Nombre, Contacto, Telefono, CorreoElectronico, Direccion " +
                        "FROM Proveedores WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        return lector.Read() ? LeerProveedor(lector) : null;
                    }
                }
            }
        }

        public bool Actualizar(Proveedor proveedor)
        {
            ValidarProveedor(proveedor);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Proveedores SET Nombre = @Nombre, Contacto = @Contacto, " +
                        "Telefono = @Telefono, CorreoElectronico = @CorreoElectronico, " +
                        "Direccion = @Direccion WHERE Id = @Id;";
                    AgregarParametrosProveedor(comando, proveedor);
                    comando.Parameters.AddWithValue("@Id", proveedor.Id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "DELETE FROM Proveedores WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        private static void ValidarProveedor(Proveedor proveedor)
        {
            if (proveedor == null)
            {
                throw new ArgumentNullException(nameof(proveedor));
            }

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            {
                throw new ArgumentException("El nombre del proveedor es obligatorio.", nameof(proveedor));
            }
        }

        private static void AgregarParametrosProveedor(SqliteCommand comando, Proveedor proveedor)
        {
            comando.Parameters.AddWithValue("@Nombre", proveedor.Nombre.Trim());
            comando.Parameters.AddWithValue("@Contacto", (object)proveedor.Contacto ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Telefono", (object)proveedor.Telefono ?? DBNull.Value);
            comando.Parameters.AddWithValue("@CorreoElectronico", (object)proveedor.CorreoElectronico ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Direccion", (object)proveedor.Direccion ?? DBNull.Value);
        }

        private static Proveedor LeerProveedor(SqliteDataReader lector)
        {
            return new Proveedor
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Contacto = lector.IsDBNull(2) ? null : lector.GetString(2),
                Telefono = lector.IsDBNull(3) ? null : lector.GetString(3),
                CorreoElectronico = lector.IsDBNull(4) ? null : lector.GetString(4),
                Direccion = lector.IsDBNull(5) ? null : lector.GetString(5)
            };
        }
    }
}
