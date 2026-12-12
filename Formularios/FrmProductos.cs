using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;

namespace SistemaInventario.Formularios
{
    public class FrmProductos : FormularioModuloBase
    {
        private readonly ProductoDao _productoDao = new ProductoDao();
        private readonly CategoriaDao _categoriaDao = new CategoriaDao();
        private readonly TextBox _txtCodigo = new TextBox();
        private readonly TextBox _txtNombre = new TextBox();
        private readonly TextBox _txtDescripcion = new TextBox();
        private readonly NumericUpDown _numPrecioCompra = CrearNumero(2);
        private readonly NumericUpDown _numPrecioVenta = CrearNumero(2);
        private readonly NumericUpDown _numStockActual = CrearNumero(0);
        private readonly NumericUpDown _numStockMinimo = CrearNumero(0);
        private readonly ComboBox _cmbCategoria = new ComboBox();
        private readonly Button _btnNuevo;
        private readonly Button _btnEditar;
        private readonly Button _btnGuardar;
        private readonly Button _btnCancelar;
        private readonly Button _btnEliminar;
        private readonly Button _btnActualizar;
        private Producto _productoSeleccionado;
        private bool _modoEdicion;
        private bool _nuevoRegistro;

        public FrmProductos()
            : base("Productos", "Administra los productos. El stock inicial se define al crear el producto; los cambios posteriores se registran como movimientos.")
        {
            _txtDescripcion.Multiline = true;
            _cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

            AgregarCampo("Código", _txtCodigo);
            AgregarCampo("Nombre", _txtNombre);
            AgregarCampo("Descripción", _txtDescripcion);
            AgregarCampo("Precio de compra", _numPrecioCompra);
            AgregarCampo("Precio de venta", _numPrecioVenta);
            AgregarCampo("Stock actual / inicial", _numStockActual);
            AgregarCampo("Stock mínimo", _numStockMinimo);
            AgregarCampo("Categoría", _cmbCategoria);

            AgregarColumna("Id", "Id", 55);
            AgregarColumna("Codigo", "Código", 100);
            AgregarColumna("Nombre", "Nombre", 160);
            AgregarColumna("Categoria", "Categoría (Id)", 105);
            AgregarColumna("PrecioCompra", "Compra", 90);
            AgregarColumna("PrecioVenta", "Venta", 90);
            AgregarColumna("StockActual", "Stock", 70);
            AgregarColumna("StockMinimo", "Mínimo", 75);

            _btnNuevo = AgregarBoton("Nuevo", NuevoProducto);
            _btnEditar = AgregarBoton("Editar", IniciarEdicion);
            _btnGuardar = AgregarBoton("Guardar", GuardarProducto);
            _btnCancelar = AgregarBoton("Cancelar", CancelarEdicion);
            _btnEliminar = AgregarBoton("Eliminar", EliminarProducto);
            _btnActualizar = AgregarBoton("Actualizar lista", ActualizarLista);
            Tabla.CellClick += SeleccionarProducto;
            BusquedaCambiada += RestablecerSeleccionAlBuscar;

            EstablecerCamposHabilitados(false);
            AplicarPermisosEdicion(_btnNuevo, _btnEditar, _btnGuardar, _btnCancelar, _btnEliminar);
            EjecutarOperacion(CargarDatos);
            ActualizarEstadoBotones();
        }

        private static NumericUpDown CrearNumero(int decimales)
        {
            return new NumericUpDown
            {
                DecimalPlaces = decimales,
                Minimum = 0,
                Maximum = 999999999,
                ThousandsSeparator = true
            };
        }

        private void CargarDatos()
        {
            CargarCategorias();
            CargarProductos();
        }

        private void CargarCategorias()
        {
            List<OpcionCombo> opciones = new List<OpcionCombo>();
            foreach (Categoria categoria in _categoriaDao.ObtenerTodas())
            {
                opciones.Add(new OpcionCombo(categoria.Id, categoria.Nombre));
            }

            _cmbCategoria.DataSource = null;
            _cmbCategoria.DisplayMember = "Texto";
            _cmbCategoria.ValueMember = "Id";
            _cmbCategoria.DataSource = opciones;
            _cmbCategoria.SelectedIndex = opciones.Count == 0 ? -1 : 0;
        }

        private void CargarProductos()
        {
            Tabla.Rows.Clear();
            foreach (Producto producto in _productoDao.ObtenerTodos())
            {
                AgregarFila(producto,
                    producto.Id,
                    producto.Codigo,
                    producto.Nombre,
                    producto.CategoriaId,
                    producto.PrecioCompra.ToString("0.00"),
                    producto.PrecioVenta.ToString("0.00"),
                    producto.StockActual,
                    producto.StockMinimo);
            }
        }

        private void NuevoProducto(object sender, EventArgs e)
        {
            _productoSeleccionado = null;
            _nuevoRegistro = true;
            _modoEdicion = true;
            LimpiarCamposVisuales();
            EstablecerCamposHabilitados(true);
            _numStockActual.Enabled = true;
            ActualizarEstadoBotones();
            _txtCodigo.Focus();
        }

        private void IniciarEdicion(object sender, EventArgs e)
        {
            if (_productoSeleccionado == null)
            {
                MostrarInformacion("Primero selecciona un producto de la tabla.");
                return;
            }

            _nuevoRegistro = false;
            _modoEdicion = true;
            EstablecerCamposHabilitados(true);
            _numStockActual.Enabled = false;
            ActualizarEstadoBotones();
            _txtCodigo.Focus();
        }

        private void GuardarProducto(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                return;
            }

            bool esNuevo = _nuevoRegistro;
            EjecutarOperacion(() =>
            {
                Producto producto = CrearProductoDesdeCampos();
                if (esNuevo)
                {
                    _productoDao.Agregar(producto);
                }
                else
                {
                    producto.Id = _productoSeleccionado.Id;
                    producto.StockActual = _productoSeleccionado.StockActual;
                    if (!_productoDao.Actualizar(producto))
                    {
                        MostrarInformacion("No se encontró el producto para actualizar.");
                        return;
                    }
                }

                CargarDatos();
                LimpiarCampos();
                MostrarInformacion(esNuevo
                    ? "El producto se agregó correctamente."
                    : "El producto se actualizó correctamente.");
            });
        }

        private void CancelarEdicion(object sender, EventArgs e)
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            EstablecerCamposHabilitados(false);
            _numStockActual.Enabled = false;
            MostrarProductoSeleccionado();
            ActualizarEstadoBotones();
        }

        private void EliminarProducto(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                return;
            }

            if (_productoSeleccionado == null)
            {
                MostrarInformacion("Selecciona un producto de la tabla para eliminarlo.");
                return;
            }

            if (MessageBox.Show(this, "¿Quieres eliminar el producto seleccionado?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                if (!_productoDao.Eliminar(_productoSeleccionado.Id))
                {
                    MostrarInformacion("No se encontró el producto para eliminar.");
                    return;
                }

                CargarProductos();
                LimpiarCampos();
                MostrarInformacion("El producto se eliminó correctamente.");
            });
        }

        private Producto CrearProductoDesdeCampos()
        {
            OpcionCombo categoria = _cmbCategoria.SelectedItem as OpcionCombo;
            if (categoria == null)
            {
                throw new InvalidOperationException("Crea una categoría antes de agregar productos y selecciónala.");
            }

            return new Producto
            {
                Codigo = _txtCodigo.Text,
                Nombre = _txtNombre.Text,
                Descripcion = TextoOpcional(_txtDescripcion.Text),
                PrecioCompra = _numPrecioCompra.Value,
                PrecioVenta = _numPrecioVenta.Value,
                StockActual = _productoSeleccionado == null
                    ? Decimal.ToInt32(_numStockActual.Value)
                    : _productoSeleccionado.StockActual,
                StockMinimo = Decimal.ToInt32(_numStockMinimo.Value),
                CategoriaId = categoria.Id
            };
        }

        private void SeleccionarProducto(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_modoEdicion)
            {
                return;
            }

            _productoSeleccionado = Tabla.Rows[e.RowIndex].Tag as Producto;
            MostrarProductoSeleccionado();
            ActualizarEstadoBotones();
        }

        private void SeleccionarCategoria(int id)
        {
            for (int indice = 0; indice < _cmbCategoria.Items.Count; indice++)
            {
                OpcionCombo opcion = _cmbCategoria.Items[indice] as OpcionCombo;
                if (opcion != null && opcion.Id == id)
                {
                    _cmbCategoria.SelectedIndex = indice;
                    return;
                }
            }
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                EjecutarOperacion(CargarDatos);
                _productoSeleccionado = null;
                LimpiarCamposVisuales();
                ActualizarEstadoBotones();
            }
        }

        private void RestablecerSeleccionAlBuscar(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                return;
            }

            _productoSeleccionado = null;
            LimpiarCamposVisuales();
            ActualizarEstadoBotones();
        }

        private void LimpiarCampos(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                CancelarEdicion(sender, e);
            }
            else
            {
                _productoSeleccionado = null;
                LimpiarCamposVisuales();
                ActualizarEstadoBotones();
            }
        }

        private void LimpiarCampos()
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            _productoSeleccionado = null;
            EstablecerCamposHabilitados(false);
            _numStockActual.Enabled = false;
            LimpiarCamposVisuales();
            ActualizarEstadoBotones();
        }

        private void LimpiarCamposVisuales()
        {
            _txtCodigo.Clear();
            _txtNombre.Clear();
            _txtDescripcion.Clear();
            _numPrecioCompra.Value = 0;
            _numPrecioVenta.Value = 0;
            _numStockActual.Value = 0;
            _numStockMinimo.Value = 0;
            _cmbCategoria.SelectedIndex = _cmbCategoria.Items.Count == 0 ? -1 : 0;
            Tabla.ClearSelection();
        }

        private void MostrarProductoSeleccionado()
        {
            if (_productoSeleccionado == null)
            {
                LimpiarCamposVisuales();
                return;
            }

            _txtCodigo.Text = _productoSeleccionado.Codigo;
            _txtNombre.Text = _productoSeleccionado.Nombre;
            _txtDescripcion.Text = _productoSeleccionado.Descripcion;
            _numPrecioCompra.Value = _productoSeleccionado.PrecioCompra;
            _numPrecioVenta.Value = _productoSeleccionado.PrecioVenta;
            _numStockActual.Value = _productoSeleccionado.StockActual;
            _numStockMinimo.Value = _productoSeleccionado.StockMinimo;
            SeleccionarCategoria(_productoSeleccionado.CategoriaId);
        }

        private void ActualizarEstadoBotones()
        {
            _btnNuevo.Enabled = !_modoEdicion;
            _btnEditar.Enabled = !_modoEdicion && _productoSeleccionado != null;
            _btnGuardar.Enabled = _modoEdicion;
            _btnCancelar.Enabled = _modoEdicion;
            _btnEliminar.Enabled = !_modoEdicion && _productoSeleccionado != null;
            _btnActualizar.Enabled = !_modoEdicion;
        }

        private static string TextoOpcional(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }

        private sealed class OpcionCombo
        {
            public int Id { get; private set; }
            public string Texto { get; private set; }

            public OpcionCombo(int id, string texto)
            {
                Id = id;
                Texto = texto;
            }
        }
    }
}
