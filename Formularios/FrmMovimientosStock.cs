using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;

namespace SistemaInventario.Formularios
{
    public class FrmMovimientosStock : FormularioModuloBase
    {
        private readonly MovimientoStockDao _movimientoDao = new MovimientoStockDao();
        private readonly ProductoDao _productoDao = new ProductoDao();
        private readonly ProveedorDao _proveedorDao = new ProveedorDao();
        private readonly ComboBox _cmbProducto = new ComboBox();
        private readonly ComboBox _cmbProveedor = new ComboBox();
        private readonly ComboBox _cmbTipo = new ComboBox();
        private readonly NumericUpDown _numCantidad = new NumericUpDown();
        private readonly DateTimePicker _fecha = new DateTimePicker();
        private readonly TextBox _txtObservacion = new TextBox();
        private List<Producto> _productos = new List<Producto>();
        private List<Proveedor> _proveedores = new List<Proveedor>();
        private readonly Button _btnNuevo;
        private readonly Button _btnEditar;
        private readonly Button _btnGuardar;
        private readonly Button _btnCancelar;
        private readonly Button _btnEliminar;
        private readonly Button _btnActualizar;
        private MovimientoStock _movimientoSeleccionado;
        private bool _modoEdicion;
        private bool _nuevoRegistro;

        public FrmMovimientosStock()
            : base("Movimientos de stock", "Registra entradas y salidas. Editar o eliminar un movimiento también modifica el stock del producto.")
        {
            _cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTipo.Items.AddRange(new object[] { "Entrada", "Salida" });
            _cmbTipo.SelectedIndex = 0;
            _numCantidad.Minimum = 1;
            _numCantidad.Maximum = 999999999;
            _numCantidad.Value = 1;
            _fecha.Format = DateTimePickerFormat.Custom;
            _fecha.CustomFormat = "dd/MM/yyyy HH:mm";
            _fecha.ShowUpDown = true;
            _txtObservacion.Multiline = true;

            AgregarCampo("Producto", _cmbProducto);
            AgregarCampo("Proveedor (opcional)", _cmbProveedor);
            AgregarCampo("Tipo de movimiento", _cmbTipo);
            AgregarCampo("Cantidad", _numCantidad);
            AgregarCampo("Fecha y hora", _fecha);
            AgregarCampo("Observación", _txtObservacion);

            AgregarColumna("Id", "Id", 55);
            AgregarColumna("Producto", "Producto", 175);
            AgregarColumna("Proveedor", "Proveedor", 155);
            AgregarColumna("Tipo", "Tipo", 90);
            AgregarColumna("Cantidad", "Cantidad", 80);
            AgregarColumna("Fecha", "Fecha y hora", 145);
            AgregarColumna("Observacion", "Observación", 200);

            _btnNuevo = AgregarBoton("Nuevo", NuevoMovimiento);
            _btnEditar = AgregarBoton("Editar", IniciarEdicion);
            _btnGuardar = AgregarBoton("Guardar", GuardarMovimiento);
            _btnCancelar = AgregarBoton("Cancelar", CancelarEdicion);
            _btnEliminar = AgregarBoton("Eliminar", EliminarMovimiento);
            _btnActualizar = AgregarBoton("Actualizar lista", ActualizarLista);
            Tabla.CellClick += SeleccionarMovimiento;
            BusquedaCambiada += RestablecerSeleccionAlBuscar;

            EstablecerCamposHabilitados(false);
            AplicarPermisosEdicion(_btnNuevo, _btnEditar, _btnGuardar, _btnCancelar, _btnEliminar);
            EjecutarOperacion(CargarDatos);
            ActualizarEstadoBotones();
        }

        private void CargarDatos()
        {
            _productos = _productoDao.ObtenerTodos();
            _proveedores = _proveedorDao.ObtenerTodos();
            CargarOpciones();
            CargarMovimientos();
        }

        private void CargarOpciones()
        {
            List<OpcionCombo> productos = new List<OpcionCombo>();
            foreach (Producto producto in _productos)
            {
                productos.Add(new OpcionCombo(producto.Id, producto.Nombre + " (" + producto.Codigo + ")"));
            }
            AsignarOpciones(_cmbProducto, productos);

            List<OpcionCombo> proveedores = new List<OpcionCombo>
            {
                new OpcionCombo(null, "(Sin proveedor)")
            };
            foreach (Proveedor proveedor in _proveedores)
            {
                proveedores.Add(new OpcionCombo(proveedor.Id, proveedor.Nombre));
            }
            AsignarOpciones(_cmbProveedor, proveedores);
        }

        private static void AsignarOpciones(ComboBox combo, List<OpcionCombo> opciones)
        {
            combo.DataSource = null;
            combo.DisplayMember = "Texto";
            combo.DataSource = opciones;
            combo.SelectedIndex = opciones.Count == 0 ? -1 : 0;
        }

        private void CargarMovimientos()
        {
            Tabla.Rows.Clear();
            foreach (MovimientoStock movimiento in _movimientoDao.ObtenerTodos())
            {
                AgregarFila(movimiento,
                    movimiento.Id,
                    BuscarNombreProducto(movimiento.ProductoId),
                    BuscarNombreProveedor(movimiento.ProveedorId),
                    movimiento.Tipo,
                    movimiento.Cantidad,
                    movimiento.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    movimiento.Observacion);
            }
        }

        private string BuscarNombreProducto(int id)
        {
            foreach (Producto producto in _productos)
            {
                if (producto.Id == id)
                {
                    return producto.Nombre;
                }
            }
            return "Producto " + id;
        }

        private string BuscarNombreProveedor(int? id)
        {
            if (!id.HasValue)
            {
                return "(Sin proveedor)";
            }

            foreach (Proveedor proveedor in _proveedores)
            {
                if (proveedor.Id == id.Value)
                {
                    return proveedor.Nombre;
                }
            }
            return "Proveedor " + id.Value;
        }

        private void NuevoMovimiento(object sender, EventArgs e)
        {
            _movimientoSeleccionado = null;
            _nuevoRegistro = true;
            _modoEdicion = true;
            LimpiarCamposVisuales();
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _cmbProducto.Focus();
        }

        private void IniciarEdicion(object sender, EventArgs e)
        {
            if (_movimientoSeleccionado == null)
            {
                MostrarInformacion("Primero selecciona un movimiento de la tabla.");
                return;
            }

            _nuevoRegistro = false;
            _modoEdicion = true;
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _cmbProducto.Focus();
        }

        private void GuardarMovimiento(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                return;
            }

            bool esNuevo = _nuevoRegistro;
            if (!esNuevo && MessageBox.Show(this,
                "Al guardar se recalculará el stock del producto. ¿Quieres continuar?",
                "Confirmar modificación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                MovimientoStock movimiento = CrearMovimientoDesdeCampos();
                if (esNuevo)
                {
                    _movimientoDao.Agregar(movimiento);
                }
                else
                {
                    movimiento.Id = _movimientoSeleccionado.Id;
                    if (!_movimientoDao.Actualizar(movimiento))
                    {
                        MostrarInformacion("No se encontró el movimiento para actualizar.");
                        return;
                    }
                }

                CargarDatos();
                LimpiarCampos();
                MostrarInformacion(esNuevo
                    ? "El movimiento se registró y el stock se actualizó correctamente."
                    : "El movimiento se actualizó y el stock fue recalculado.");
            });
        }

        private void CancelarEdicion(object sender, EventArgs e)
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            EstablecerCamposHabilitados(false);
            MostrarMovimientoSeleccionado();
            ActualizarEstadoBotones();
        }

        private void EliminarMovimiento(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                return;
            }

            if (_movimientoSeleccionado == null)
            {
                MostrarInformacion("Selecciona un movimiento de la tabla para eliminarlo.");
                return;
            }

            if (MessageBox.Show(this,
                "Al eliminar este movimiento se revertirá su efecto en el stock. ¿Quieres continuar?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                if (!_movimientoDao.Eliminar(_movimientoSeleccionado.Id))
                {
                    MostrarInformacion("No se encontró el movimiento para eliminar.");
                    return;
                }

                CargarDatos();
                LimpiarCampos();
                MostrarInformacion("El movimiento se eliminó y el stock fue recalculado.");
            });
        }

        private MovimientoStock CrearMovimientoDesdeCampos()
        {
            OpcionCombo producto = _cmbProducto.SelectedItem as OpcionCombo;
            if (producto == null || !producto.Id.HasValue)
            {
                throw new InvalidOperationException("Agrega un producto antes de registrar movimientos.");
            }

            OpcionCombo proveedor = _cmbProveedor.SelectedItem as OpcionCombo;
            if (_cmbTipo.SelectedItem == null)
            {
                throw new InvalidOperationException("Selecciona si el movimiento es una entrada o una salida.");
            }

            return new MovimientoStock
            {
                ProductoId = producto.Id.Value,
                ProveedorId = proveedor == null ? (int?)null : proveedor.Id,
                Tipo = _cmbTipo.SelectedItem.ToString(),
                Cantidad = Decimal.ToInt32(_numCantidad.Value),
                Fecha = _fecha.Value,
                Observacion = string.IsNullOrWhiteSpace(_txtObservacion.Text)
                    ? null
                    : _txtObservacion.Text.Trim()
            };
        }

        private void SeleccionarMovimiento(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_modoEdicion)
            {
                return;
            }

            _movimientoSeleccionado = Tabla.Rows[e.RowIndex].Tag as MovimientoStock;
            MostrarMovimientoSeleccionado();
            ActualizarEstadoBotones();
        }

        private static void SeleccionarOpcion(ComboBox combo, int? id)
        {
            for (int indice = 0; indice < combo.Items.Count; indice++)
            {
                OpcionCombo opcion = combo.Items[indice] as OpcionCombo;
                if (opcion != null && opcion.Id == id)
                {
                    combo.SelectedIndex = indice;
                    return;
                }
            }
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                EjecutarOperacion(CargarDatos);
                _movimientoSeleccionado = null;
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

            _movimientoSeleccionado = null;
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
                _movimientoSeleccionado = null;
                LimpiarCamposVisuales();
                ActualizarEstadoBotones();
            }
        }

        private void LimpiarCampos()
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            _movimientoSeleccionado = null;
            EstablecerCamposHabilitados(false);
            LimpiarCamposVisuales();
            ActualizarEstadoBotones();
        }

        private void LimpiarCamposVisuales()
        {
            _cmbProducto.SelectedIndex = _cmbProducto.Items.Count == 0 ? -1 : 0;
            _cmbProveedor.SelectedIndex = _cmbProveedor.Items.Count == 0 ? -1 : 0;
            _cmbTipo.SelectedIndex = 0;
            _numCantidad.Value = 1;
            _fecha.Value = DateTime.Now;
            _txtObservacion.Clear();
            Tabla.ClearSelection();
        }

        private void MostrarMovimientoSeleccionado()
        {
            if (_movimientoSeleccionado == null)
            {
                LimpiarCamposVisuales();
                return;
            }

            SeleccionarOpcion(_cmbProducto, _movimientoSeleccionado.ProductoId);
            SeleccionarOpcion(_cmbProveedor, _movimientoSeleccionado.ProveedorId);
            _cmbTipo.SelectedItem = _movimientoSeleccionado.Tipo;
            _numCantidad.Value = _movimientoSeleccionado.Cantidad;
            _fecha.Value = _movimientoSeleccionado.Fecha;
            _txtObservacion.Text = _movimientoSeleccionado.Observacion;
        }

        private void ActualizarEstadoBotones()
        {
            _btnNuevo.Enabled = !_modoEdicion;
            _btnEditar.Enabled = !_modoEdicion && _movimientoSeleccionado != null;
            _btnGuardar.Enabled = _modoEdicion;
            _btnCancelar.Enabled = _modoEdicion;
            _btnEliminar.Enabled = !_modoEdicion && _movimientoSeleccionado != null;
            _btnActualizar.Enabled = !_modoEdicion;
        }

        private sealed class OpcionCombo
        {
            public int? Id { get; private set; }
            public string Texto { get; private set; }

            public OpcionCombo(int? id, string texto)
            {
                Id = id;
                Texto = texto;
            }
        }
    }
}
