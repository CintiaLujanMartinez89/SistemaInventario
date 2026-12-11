using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Dao
{
    public class CategoriaDao
    {
        public int Agregar(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(nameof(categoria));
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(categoria));
            }

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "INSERT INTO Categorias (Nombre, Descripcion) " +
                        "VALUES (@Nombre, @Descripcion); " +
                        "SELECT last_insert_rowid();";
                    comando.Parameters.AddWithValue("@Nombre", categoria.Nombre.Trim());
                    comando.Parameters.AddWithValue(
                        "@Descripcion",
                        (object)categoria.Descripcion ?? DBNull.Value);

                    int id = Convert.ToInt32(comando.ExecuteScalar());
                    categoria.Id = id;
                    return id;
                }
            }
        }

        public List<Categoria> ObtenerTodas()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Nombre, Descripcion " +
                        "FROM Categorias " +
                        "ORDER BY Nombre;";

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Categoria categoria = new Categoria
                            {
                                Id = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                            };

                            categorias.Add(categoria);
                        }
                    }
                }
            }

            return categorias;
        }

        public Categoria ObtenerPorId(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Nombre, Descripcion " +
                        "FROM Categorias " +
                        "WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        return new Categoria
                        {
                            Id = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                        };
                    }
                }
            }
        }

        public bool Actualizar(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(nameof(categoria));
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(categoria));
            }

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Categorias " +
                        "SET Nombre = @Nombre, Descripcion = @Descripcion " +
                        "WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Nombre", categoria.Nombre.Trim());
                    comando.Parameters.AddWithValue(
                        "@Descripcion",
                        (object)categoria.Descripcion ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Id", categoria.Id);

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
                    comando.CommandText = "DELETE FROM Categorias WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
