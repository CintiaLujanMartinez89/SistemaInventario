using System;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;
using System.Windows.Forms;

namespace SistemaInventario.Formularios
{
    public class FrmProveedores : FormularioModuloBase
    {
        private readonly ProveedorDao _proveedorDao = new ProveedorDao();
        private readonly TextBox _txtNombre = new TextBox();
        private readonly TextBox _txtContacto = new TextBox();
        private readonly TextBox _txtTelefono = new TextBox();
        private readonly TextBox _txtCorreo = new TextBox();
        private readonly TextBox _txtDireccion = new TextBox();
        private readonly Button _btnNuevo;
        private readonly Button _btnEditar;
        private readonly Button _btnGuardar;
        private readonly Button _btnCancelar;
        private readonly Button _btnEliminar;
        private readonly Button _btnActualizar;
        private Proveedor _proveedorSeleccionado;
        private bool _modoEdicion;
        private bool _nuevoRegistro;

        public FrmProveedores()
            : base("Proveedores", "Guarda y administra los datos de contacto de quienes suministran tus productos.")
        {
            _txtDireccion.Multiline = true;
            AgregarCampo("Nombre", _txtNombre);
            AgregarCampo("Persona de contacto", _txtContacto);
            AgregarCampo("Teléfono", _txtTelefono);
            AgregarCampo("Correo electrónico", _txtCorreo);
            AgregarCampo("Dirección", _txtDireccion);

            AgregarColumna("Id", "Id", 60);
            AgregarColumna("Nombre", "Nombre", 180);
            AgregarColumna("Contacto", "Contacto", 150);
            AgregarColumna("Telefono", "Teléfono", 120);
            AgregarColumna("Correo", "Correo electrónico", 190);
            AgregarColumna("Direccion", "Dirección", 200);

            _btnNuevo = AgregarBoton("Nuevo", NuevoProveedor);
            _btnEditar = AgregarBoton("Editar", IniciarEdicion);
            _btnGuardar = AgregarBoton("Guardar", GuardarProveedor);
            _btnCancelar = AgregarBoton("Cancelar", CancelarEdicion);
            _btnEliminar = AgregarBoton("Eliminar", EliminarProveedor);
            _btnActualizar = AgregarBoton("Actualizar lista", ActualizarLista);
            Tabla.CellClick += SeleccionarProveedor;
            BusquedaCambiada += RestablecerSeleccionAlBuscar;

            EstablecerCamposHabilitados(false);
            AplicarPermisosEdicion(_btnNuevo, _btnEditar, _btnGuardar, _btnCancelar, _btnEliminar);
            EjecutarOperacion(CargarProveedores);
            ActualizarEstadoBotones();
        }

        private void CargarProveedores()
        {
            Tabla.Rows.Clear();
            foreach (Proveedor proveedor in _proveedorDao.ObtenerTodos())
            {
                AgregarFila(proveedor,
                    proveedor.Id,
                    proveedor.Nombre,
                    proveedor.Contacto,
                    proveedor.Telefono,
                    proveedor.CorreoElectronico,
                    proveedor.Direccion);
            }
        }

        private void NuevoProveedor(object sender, EventArgs e)
        {
            _proveedorSeleccionado = null;
            _nuevoRegistro = true;
            _modoEdicion = true;
            LimpiarCamposVisuales();
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _txtNombre.Focus();
        }

        private void IniciarEdicion(object sender, EventArgs e)
        {
            if (_proveedorSeleccionado == null)
            {
                MostrarInformacion("Primero selecciona un proveedor de la tabla.");
                return;
            }

            _nuevoRegistro = false;
            _modoEdicion = true;
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _txtNombre.Focus();
        }

        private void GuardarProveedor(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                return;
            }

            bool esNuevo = _nuevoRegistro;
            EjecutarOperacion(() =>
            {
                Proveedor proveedor = CrearProveedorDesdeCampos();
                if (esNuevo)
                {
                    _proveedorDao.Agregar(proveedor);
                }
                else
                {
                    proveedor.Id = _proveedorSeleccionado.Id;
                    if (!_proveedorDao.Actualizar(proveedor))
                    {
                        MostrarInformacion("No se encontró el proveedor para actualizar.");
                        return;
                    }
                }

                CargarProveedores();
                LimpiarCampos();
                MostrarInformacion(esNuevo
                    ? "El proveedor se agregó correctamente."
                    : "El proveedor se actualizó correctamente.");
            });
        }

        private void CancelarEdicion(object sender, EventArgs e)
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            EstablecerCamposHabilitados(false);
            MostrarProveedorSeleccionado();
            ActualizarEstadoBotones();
        }

        private void EliminarProveedor(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                return;
            }

            if (_proveedorSeleccionado == null)
            {
                MostrarInformacion("Selecciona un proveedor de la tabla para eliminarlo.");
                return;
            }

            if (MessageBox.Show(this, "¿Quieres eliminar el proveedor seleccionado?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                if (!_proveedorDao.Eliminar(_proveedorSeleccionado.Id))
                {
                    MostrarInformacion("No se encontró el proveedor para eliminar.");
                    return;
                }

                CargarProveedores();
                LimpiarCampos();
                MostrarInformacion("El proveedor se eliminó correctamente.");
            });
        }

        private Proveedor CrearProveedorDesdeCampos()
        {
            return new Proveedor
            {
                Nombre = _txtNombre.Text,
                Contacto = TextoOpcional(_txtContacto.Text),
                Telefono = TextoOpcional(_txtTelefono.Text),
                CorreoElectronico = TextoOpcional(_txtCorreo.Text),
                Direccion = TextoOpcional(_txtDireccion.Text)
            };
        }

        private void SeleccionarProveedor(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_modoEdicion)
            {
                return;
            }

            _proveedorSeleccionado = Tabla.Rows[e.RowIndex].Tag as Proveedor;
            MostrarProveedorSeleccionado();
            ActualizarEstadoBotones();
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                EjecutarOperacion(CargarProveedores);
                _proveedorSeleccionado = null;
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

            _proveedorSeleccionado = null;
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
                _proveedorSeleccionado = null;
                LimpiarCamposVisuales();
                ActualizarEstadoBotones();
            }
        }

        private void LimpiarCampos()
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            _proveedorSeleccionado = null;
            EstablecerCamposHabilitados(false);
            LimpiarCamposVisuales();
            ActualizarEstadoBotones();
        }

        private void LimpiarCamposVisuales()
        {
            _txtNombre.Clear();
            _txtContacto.Clear();
            _txtTelefono.Clear();
            _txtCorreo.Clear();
            _txtDireccion.Clear();
            Tabla.ClearSelection();
        }

        private void MostrarProveedorSeleccionado()
        {
            if (_proveedorSeleccionado == null)
            {
                LimpiarCamposVisuales();
                return;
            }

            _txtNombre.Text = _proveedorSeleccionado.Nombre;
            _txtContacto.Text = _proveedorSeleccionado.Contacto;
            _txtTelefono.Text = _proveedorSeleccionado.Telefono;
            _txtCorreo.Text = _proveedorSeleccionado.CorreoElectronico;
            _txtDireccion.Text = _proveedorSeleccionado.Direccion;
        }

        private void ActualizarEstadoBotones()
        {
            _btnNuevo.Enabled = !_modoEdicion;
            _btnEditar.Enabled = !_modoEdicion && _proveedorSeleccionado != null;
            _btnGuardar.Enabled = _modoEdicion;
            _btnCancelar.Enabled = _modoEdicion;
            _btnEliminar.Enabled = !_modoEdicion && _proveedorSeleccionado != null;
            _btnActualizar.Enabled = !_modoEdicion;
        }

        private static string TextoOpcional(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }
    }
}
