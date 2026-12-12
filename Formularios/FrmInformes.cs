using System;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Formularios
{
    public class FrmInformes : FormularioModuloBase
    {
        private readonly NumericUpDown _numLimiteStock = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 999999999,
            Value = 100,
            ThousandsSeparator = true
        };
        private readonly DateTimePicker _fechaDesde = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today.AddMonths(-1)
        };
        private readonly DateTimePicker _fechaHasta = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today
        };
        private readonly Label _lblResultado = new Label
        {
            AutoSize = true,
            Location = new System.Drawing.Point(24, 530)
        };

        public FrmInformes()
            : base("Informes", "Elige un informe. Para stock exagerado define un límite; para menos movimientos selecciona el período.")
        {
            AgregarCampo("Considerar stock alto desde", _numLimiteStock);
            AgregarCampo("Movimientos desde", _fechaDesde);
            AgregarCampo("Movimientos hasta", _fechaHasta);

            AgregarBoton("Stock en cero", MostrarStockEnCero);
            AgregarBoton("Stock negativo", MostrarStockNegativo);
            AgregarBoton("Menos movimientos", MostrarMenosMovimientos);
            AgregarBoton("Stock exagerado", MostrarStockExagerado);

            Controls.Add(_lblResultado);
        }

        private void MostrarStockEnCero(object sender, EventArgs e)
        {
            EjecutarOperacion(() => EjecutarInforme(
                "Productos sin stock",
                "SELECT p.Codigo, p.Nombre, c.Nombre, p.StockActual " +
                "FROM Productos p INNER JOIN Categorias c ON c.Id = p.CategoriaId " +
                "WHERE p.StockActual = 0 ORDER BY p.Nombre;",
                null,
                "Código", "Nombre", "Categoría", "Stock"));
        }

        private void MostrarStockNegativo(object sender, EventArgs e)
        {
            EjecutarOperacion(() => EjecutarInforme(
                "Productos con stock negativo",
                "SELECT p.Codigo, p.Nombre, c.Nombre, p.StockActual " +
                "FROM Productos p INNER JOIN Categorias c ON c.Id = p.CategoriaId " +
                "WHERE p.StockActual < 0 ORDER BY p.Nombre;",
                null,
                "Código", "Nombre", "Categoría", "Stock"));
        }

        private void MostrarMenosMovimientos(object sender, EventArgs e)
        {
            if (_fechaDesde.Value.Date > _fechaHasta.Value.Date)
            {
                MostrarError("La fecha inicial no puede ser posterior a la fecha final.");
                return;
            }

            EjecutarOperacion(() => EjecutarInforme(
                "Productos con menos movimientos",
                "SELECT p.Codigo, p.Nombre, COUNT(m.Id) AS CantidadMovimientos " +
                "FROM Productos p LEFT JOIN MovimientosStock m " +
                "ON m.ProductoId = p.Id " +
                "AND m.Fecha >= @Desde AND m.Fecha <= @Hasta " +
                "GROUP BY p.Id, p.Codigo, p.Nombre " +
                "ORDER BY CantidadMovimientos ASC, p.Nombre ASC;",
                comando =>
                {
                    comando.Parameters.AddWithValue(
                        "@Desde",
                        _fechaDesde.Value.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    comando.Parameters.AddWithValue(
                        "@Hasta",
                        _fechaHasta.Value.Date.AddDays(1).AddSeconds(-1)
                            .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                },
                "Código", "Nombre", "Cantidad de movimientos"));
        }

        private void MostrarStockExagerado(object sender, EventArgs e)
        {
            EjecutarOperacion(() => EjecutarInforme(
                "Productos con stock alto (desde " + _numLimiteStock.Value + " unidades)",
                "SELECT p.Codigo, p.Nombre, c.Nombre, p.StockActual " +
                "FROM Productos p INNER JOIN Categorias c ON c.Id = p.CategoriaId " +
                "WHERE p.StockActual >= @Limite ORDER BY p.StockActual DESC, p.Nombre;",
                comando => comando.Parameters.AddWithValue("@Limite", Decimal.ToInt32(_numLimiteStock.Value)),
                "Código", "Nombre", "Categoría", "Stock"));
        }

        private void EjecutarInforme(
            string titulo,
            string consulta,
            Action<SqliteCommand> agregarParametros,
            params string[] encabezados)
        {
            Tabla.Columns.Clear();
            for (int indice = 0; indice < encabezados.Length; indice++)
            {
                AgregarColumna("Columna" + indice, encabezados[indice],
                    indice == 1 ? 250 : 180);
            }

            Tabla.Rows.Clear();
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = consulta;
                    if (agregarParametros != null)
                    {
                        agregarParametros(comando);
                    }

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            object[] valores = new object[lector.FieldCount];
                            lector.GetValues(valores);
                            AgregarFila(null, valores);
                        }
                    }
                }
            }

            Text = "Informes - " + titulo;
            _lblResultado.Text = Tabla.Rows.Count == 0
                ? "El informe no encontró productos para mostrar."
                : "Resultados: " + Tabla.Rows.Count;
        }
    }
}
