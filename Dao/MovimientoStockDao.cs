using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Dao
{
    public class MovimientoStockDao
    {
        public int Agregar(MovimientoStock movimiento)
        {
            ValidarMovimiento(movimiento);

            if (movimiento.Fecha == default(DateTime))
            {
                movimiento.Fecha = DateTime.Now;
            }

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    using (SqliteCommand comando = conexion.CreateCommand())
                    {
                        comando.Transaction = transaccion;
                        comando.CommandText =
                            "INSERT INTO MovimientosStock " +
                            "(ProductoId, ProveedorId, Tipo, Cantidad, Fecha, Observacion) " +
                            "VALUES (@ProductoId, @ProveedorId, @Tipo, @Cantidad, @Fecha, @Observacion); " +
                            "SELECT last_insert_rowid();";
                        AgregarParametrosMovimiento(comando, movimiento);
                        movimiento.Id = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    if (!AplicarCambioStock(conexion, transaccion, movimiento.ProductoId, ObtenerCambio(movimiento)))
                    {
                        throw new InvalidOperationException(
                            "No se pudo actualizar el stock. Verifica que el producto exista y que haya unidades suficientes.");
                    }

                    transaccion.Commit();
                    return movimiento.Id;
                }
            }
        }

        public List<MovimientoStock> ObtenerTodos()
        {
            List<MovimientoStock> movimientos = new List<MovimientoStock>();

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, ProductoId, ProveedorId, Tipo, Cantidad, Fecha, Observacion " +
                        "FROM MovimientosStock ORDER BY Fecha DESC, Id DESC;";

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            movimientos.Add(LeerMovimiento(lector));
                        }
                    }
                }
            }

            return movimientos;
        }

        public MovimientoStock ObtenerPorId(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, ProductoId, ProveedorId, Tipo, Cantidad, Fecha, Observacion " +
                        "FROM MovimientosStock WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Id", id);

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        return lector.Read() ? LeerMovimiento(lector) : null;
                    }
                }
            }
        }

        public bool Actualizar(MovimientoStock movimiento)
        {
            ValidarMovimiento(movimiento);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    MovimientoStock anterior = ObtenerPorId(conexion, transaccion, movimiento.Id);
                    if (anterior == null)
                    {
                        return false;
                    }

                    if (movimiento.Fecha == default(DateTime))
                    {
                        movimiento.Fecha = anterior.Fecha;
                    }

                    if (!AplicarCambioStock(conexion, transaccion, anterior.ProductoId, -ObtenerCambio(anterior)))
                    {
                        throw new InvalidOperationException(
                            "No se pudo revertir el movimiento anterior porque el stock actual no lo permite.");
                    }

                    if (!AplicarCambioStock(conexion, transaccion, movimiento.ProductoId, ObtenerCambio(movimiento)))
                    {
                        throw new InvalidOperationException(
                            "No se pudo aplicar el movimiento nuevo. Verifica que el producto exista y que haya unidades suficientes.");
                    }

                    using (SqliteCommand comando = conexion.CreateCommand())
                    {
                        comando.Transaction = transaccion;
                        comando.CommandText =
                            "UPDATE MovimientosStock SET ProductoId = @ProductoId, ProveedorId = @ProveedorId, " +
                            "Tipo = @Tipo, Cantidad = @Cantidad, Fecha = @Fecha, Observacion = @Observacion " +
                            "WHERE Id = @Id;";
                        AgregarParametrosMovimiento(comando, movimiento);
                        comando.Parameters.AddWithValue("@Id", movimiento.Id);

                        if (comando.ExecuteNonQuery() == 0)
                        {
                            return false;
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();

                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    MovimientoStock movimiento = ObtenerPorId(conexion, transaccion, id);
                    if (movimiento == null)
                    {
                        return false;
                    }

                    if (!AplicarCambioStock(conexion, transaccion, movimiento.ProductoId, -ObtenerCambio(movimiento)))
                    {
                        throw new InvalidOperationException(
                            "No se puede eliminar este movimiento porque los cambios posteriores ya consumieron parte de su stock.");
                    }

                    using (SqliteCommand comando = conexion.CreateCommand())
                    {
                        comando.Transaction = transaccion;
                        comando.CommandText = "DELETE FROM MovimientosStock WHERE Id = @Id;";
                        comando.Parameters.AddWithValue("@Id", id);

                        if (comando.ExecuteNonQuery() == 0)
                        {
                            return false;
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }

        private static MovimientoStock ObtenerPorId(
            SqliteConnection conexion,
            SqliteTransaction transaccion,
            int id)
        {
            using (SqliteCommand comando = conexion.CreateCommand())
            {
                comando.Transaction = transaccion;
                comando.CommandText =
                    "SELECT Id, ProductoId, ProveedorId, Tipo, Cantidad, Fecha, Observacion " +
                    "FROM MovimientosStock WHERE Id = @Id;";
                comando.Parameters.AddWithValue("@Id", id);

                using (SqliteDataReader lector = comando.ExecuteReader())
                {
                    return lector.Read() ? LeerMovimiento(lector) : null;
                }
            }
        }

        private static bool AplicarCambioStock(
            SqliteConnection conexion,
            SqliteTransaction transaccion,
            int productoId,
            int cambio)
        {
            using (SqliteCommand comando = conexion.CreateCommand())
            {
                comando.Transaction = transaccion;
                comando.CommandText =
                    "UPDATE Productos SET StockActual = StockActual + @Cambio " +
                    "WHERE Id = @ProductoId AND StockActual + @Cambio >= 0;";
                comando.Parameters.AddWithValue("@Cambio", cambio);
                comando.Parameters.AddWithValue("@ProductoId", productoId);

                return comando.ExecuteNonQuery() > 0;
            }
        }

        private static int ObtenerCambio(MovimientoStock movimiento)
        {
            return movimiento.Tipo == "Entrada" ? movimiento.Cantidad : -movimiento.Cantidad;
        }

        private static void ValidarMovimiento(MovimientoStock movimiento)
        {
            if (movimiento == null)
            {
                throw new ArgumentNullException(nameof(movimiento));
            }

            if (movimiento.ProductoId <= 0)
            {
                throw new ArgumentException("Selecciona un producto válido.", nameof(movimiento));
            }

            if (movimiento.ProveedorId.HasValue && movimiento.ProveedorId.Value <= 0)
            {
                throw new ArgumentException("El proveedor debe ser válido o quedar vacío.", nameof(movimiento));
            }

            if (movimiento.Tipo != "Entrada" && movimiento.Tipo != "Salida")
            {
                throw new ArgumentException("El tipo debe ser 'Entrada' o 'Salida'.", nameof(movimiento));
            }

            if (movimiento.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.", nameof(movimiento));
            }
        }

        private static void AgregarParametrosMovimiento(SqliteCommand comando, MovimientoStock movimiento)
        {
            comando.Parameters.AddWithValue("@ProductoId", movimiento.ProductoId);
            comando.Parameters.AddWithValue(
                "@ProveedorId",
                movimiento.ProveedorId.HasValue ? (object)movimiento.ProveedorId.Value : DBNull.Value);
            comando.Parameters.AddWithValue("@Tipo", movimiento.Tipo);
            comando.Parameters.AddWithValue("@Cantidad", movimiento.Cantidad);
            comando.Parameters.AddWithValue(
                "@Fecha",
                movimiento.Fecha.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@Observacion", (object)movimiento.Observacion ?? DBNull.Value);
        }

        private static MovimientoStock LeerMovimiento(SqliteDataReader lector)
        {
            return new MovimientoStock
            {
                Id = lector.GetInt32(0),
                ProductoId = lector.GetInt32(1),
                ProveedorId = lector.IsDBNull(2) ? (int?)null : lector.GetInt32(2),
                Tipo = lector.GetString(3),
                Cantidad = lector.GetInt32(4),
                Fecha = DateTime.Parse(lector.GetString(5), CultureInfo.InvariantCulture),
                Observacion = lector.IsDBNull(6) ? null : lector.GetString(6)
            };
        }
    }
}
