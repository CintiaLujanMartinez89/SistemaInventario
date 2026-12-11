using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Dao
{
    public class ProductoDao
    {
        public int Agregar(Producto producto)
        {
            ValidarProducto(producto);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "INSERT INTO Productos " +
                        "(Codigo, Nombre, Descripcion, PrecioCompra, PrecioVenta, StockActual, StockMinimo, CategoriaId) " +
                        "VALUES (@Codigo, @Nombre, @Descripcion, @PrecioCompra, @PrecioVenta, @StockActual, @StockMinimo, @CategoriaId); " +
                        "SELECT last_insert_rowid();";
                    AgregarParametrosProducto(comando, producto);

                    int id = Convert.ToInt32(comando.ExecuteScalar());
                    producto.Id = id;
                    return id;
                }
            }
        }

        public List<Producto> ObtenerTodos()
        {
            List<Producto> productos = new List<Producto>();

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Codigo, Nombre, Descripcion, PrecioCompra, PrecioVenta, " +
                        "StockActual, StockMinimo, CategoriaId " +
                        "FROM Productos ORDER BY Nombre;";

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            productos.Add(LeerProducto(lector));
                        }
                    }
                }
            }

            return productos;
        }

        public Producto ObtenerPorId(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, Codigo, Nombre, Descripcion, PrecioCompra, PrecioVenta, " +
                        "StockActual, StockMinimo, CategoriaId " +
                        "FROM Productos WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        return lector.Read() ? LeerProducto(lector) : null;
                    }
                }
            }
        }

        public bool Actualizar(Producto producto)
        {
            ValidarProducto(producto);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Productos SET Codigo = @Codigo, Nombre = @Nombre, " +
                        "Descripcion = @Descripcion, PrecioCompra = @PrecioCompra, " +
                        "PrecioVenta = @PrecioVenta, StockActual = @StockActual, " +
                        "StockMinimo = @StockMinimo, CategoriaId = @CategoriaId " +
                        "WHERE Id = @Id;";
                    AgregarParametrosProducto(comando, producto);
                    comando.Parameters.AddWithValue("@Id", producto.Id);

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
                    comando.CommandText = "DELETE FROM Productos WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        private static void ValidarProducto(Producto producto)
        {
            if (producto == null)
            {
                throw new ArgumentNullException(nameof(producto));
            }

            if (string.IsNullOrWhiteSpace(producto.Codigo))
            {
                throw new ArgumentException("El código del producto es obligatorio.", nameof(producto));
            }

            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                throw new ArgumentException("El nombre del producto es obligatorio.", nameof(producto));
            }

            if (producto.PrecioCompra < 0 || producto.PrecioVenta < 0 ||
                producto.StockActual < 0 || producto.StockMinimo < 0)
            {
                throw new ArgumentException("Los precios y el stock no pueden ser negativos.", nameof(producto));
            }

            if (producto.CategoriaId <= 0)
            {
                throw new ArgumentException("Selecciona una categoría válida.", nameof(producto));
            }
        }

        private static void AgregarParametrosProducto(SqliteCommand comando, Producto producto)
        {
            comando.Parameters.AddWithValue("@Codigo", producto.Codigo.Trim());
            comando.Parameters.AddWithValue("@Nombre", producto.Nombre.Trim());
            comando.Parameters.AddWithValue("@Descripcion", (object)producto.Descripcion ?? DBNull.Value);
            comando.Parameters.AddWithValue("@PrecioCompra", producto.PrecioCompra);
            comando.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
            comando.Parameters.AddWithValue("@StockActual", producto.StockActual);
            comando.Parameters.AddWithValue("@StockMinimo", producto.StockMinimo);
            comando.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
        }

        private static Producto LeerProducto(SqliteDataReader lector)
        {
            return new Producto
            {
                Id = lector.GetInt32(0),
                Codigo = lector.GetString(1),
                Nombre = lector.GetString(2),
                Descripcion = lector.IsDBNull(3) ? null : lector.GetString(3),
                PrecioCompra = lector.GetDecimal(4),
                PrecioVenta = lector.GetDecimal(5),
                StockActual = lector.GetInt32(6),
                StockMinimo = lector.GetInt32(7),
                CategoriaId = lector.GetInt32(8)
            };
        }
    }
}
