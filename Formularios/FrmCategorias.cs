using System;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;
using System.Windows.Forms;

namespace SistemaInventario.Formularios
{
    public class FrmCategorias : FormularioModuloBase
    {
        private readonly CategoriaDao _categoriaDao = new CategoriaDao();
        private readonly TextBox _txtNombre = new TextBox();
        private readonly TextBox _txtDescripcion = new TextBox();
        private readonly Button _btnNuevo;
        private readonly Button _btnEditar;
        private readonly Button _btnGuardar;
        private readonly Button _btnCancelar;
        private readonly Button _btnEliminar;
        private readonly Button _btnActualizar;
        private Categoria _categoriaSeleccionada;
        private bool _modoEdicion;
        private bool _nuevoRegistro;

        public FrmCategorias()
            : base("Categorías", "Crea y administra las categorías que organizan tus productos.")
        {
            _txtDescripcion.Multiline = true;
            AgregarCampo("Nombre", _txtNombre);
            AgregarCampo("Descripción", _txtDescripcion);

            AgregarColumna("Id", "Id", 70);
            AgregarColumna("Nombre", "Nombre", 220);
            AgregarColumna("Descripcion", "Descripción", 500);

            _btnNuevo = AgregarBoton("Nuevo", NuevoCategoria);
            _btnEditar = AgregarBoton("Editar", IniciarEdicion);
            _btnGuardar = AgregarBoton("Guardar", GuardarCategoria);
            _btnCancelar = AgregarBoton("Cancelar", CancelarEdicion);
            _btnEliminar = AgregarBoton("Eliminar", EliminarCategoria);
            _btnActualizar = AgregarBoton("Actualizar lista", ActualizarLista);
            Tabla.CellClick += SeleccionarCategoria;
            BusquedaCambiada += RestablecerSeleccionAlBuscar;

            EstablecerCamposHabilitados(false);
            AplicarPermisosEdicion(_btnNuevo, _btnEditar, _btnGuardar, _btnCancelar, _btnEliminar);
            EjecutarOperacion(CargarCategorias);
            ActualizarEstadoBotones();
        }

        private void CargarCategorias()
        {
            Tabla.Rows.Clear();
            foreach (Categoria categoria in _categoriaDao.ObtenerTodas())
            {
                AgregarFila(categoria, categoria.Id, categoria.Nombre, categoria.Descripcion);
            }
        }

        private void NuevoCategoria(object sender, EventArgs e)
        {
            _categoriaSeleccionada = null;
            _nuevoRegistro = true;
            _modoEdicion = true;
            LimpiarCamposVisuales();
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _txtNombre.Focus();
        }

        private void IniciarEdicion(object sender, EventArgs e)
        {
            if (_categoriaSeleccionada == null)
            {
                MostrarInformacion("Primero selecciona una categoría de la tabla.");
                return;
            }

            _nuevoRegistro = false;
            _modoEdicion = true;
            EstablecerCamposHabilitados(true);
            ActualizarEstadoBotones();
            _txtNombre.Focus();
        }

        private void GuardarCategoria(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                return;
            }

            bool esNuevo = _nuevoRegistro;
            EjecutarOperacion(() =>
            {
                Categoria categoria = new Categoria
                {
                    Nombre = _txtNombre.Text,
                    Descripcion = TextoOpcional(_txtDescripcion.Text)
                };

                if (esNuevo)
                {
                    _categoriaDao.Agregar(categoria);
                }
                else
                {
                    categoria.Id = _categoriaSeleccionada.Id;
                    if (!_categoriaDao.Actualizar(categoria))
                    {
                        MostrarInformacion("No se encontró la categoría para actualizar.");
                        return;
                    }
                }

                CargarCategorias();
                LimpiarCampos();
                MostrarInformacion(esNuevo
                    ? "La categoría se agregó correctamente."
                    : "La categoría se actualizó correctamente.");
            });
        }

        private void CancelarEdicion(object sender, EventArgs e)
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            EstablecerCamposHabilitados(false);
            if (_categoriaSeleccionada == null)
            {
                LimpiarCamposVisuales();
            }
            else
            {
                MostrarCategoriaSeleccionada();
            }
            ActualizarEstadoBotones();
        }

        private void EliminarCategoria(object sender, EventArgs e)
        {
            if (_modoEdicion)
            {
                return;
            }

            if (_categoriaSeleccionada == null)
            {
                MostrarInformacion("Selecciona una categoría de la tabla para eliminarla.");
                return;
            }

            if (MessageBox.Show(this, "¿Quieres eliminar la categoría seleccionada?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                if (!_categoriaDao.Eliminar(_categoriaSeleccionada.Id))
                {
                    MostrarInformacion("No se encontró la categoría para eliminar.");
                    return;
                }

                CargarCategorias();
                LimpiarCampos();
                MostrarInformacion("La categoría se eliminó correctamente.");
            });
        }

        private void SeleccionarCategoria(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_modoEdicion)
            {
                return;
            }

            _categoriaSeleccionada = Tabla.Rows[e.RowIndex].Tag as Categoria;
            MostrarCategoriaSeleccionada();
            ActualizarEstadoBotones();
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            if (!_modoEdicion)
            {
                EjecutarOperacion(CargarCategorias);
                _categoriaSeleccionada = null;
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

            _categoriaSeleccionada = null;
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
                _categoriaSeleccionada = null;
                LimpiarCamposVisuales();
                ActualizarEstadoBotones();
            }
        }

        private void LimpiarCampos()
        {
            _modoEdicion = false;
            _nuevoRegistro = false;
            _categoriaSeleccionada = null;
            EstablecerCamposHabilitados(false);
            LimpiarCamposVisuales();
            ActualizarEstadoBotones();
        }

        private void LimpiarCamposVisuales()
        {
            _txtNombre.Clear();
            _txtDescripcion.Clear();
            Tabla.ClearSelection();
        }

        private void MostrarCategoriaSeleccionada()
        {
            _txtNombre.Text = _categoriaSeleccionada == null ? string.Empty : _categoriaSeleccionada.Nombre;
            _txtDescripcion.Text = _categoriaSeleccionada == null ? string.Empty : _categoriaSeleccionada.Descripcion;
        }

        private void ActualizarEstadoBotones()
        {
            _btnNuevo.Enabled = !_modoEdicion;
            _btnEditar.Enabled = !_modoEdicion && _categoriaSeleccionada != null;
            _btnGuardar.Enabled = _modoEdicion;
            _btnCancelar.Enabled = _modoEdicion;
            _btnEliminar.Enabled = !_modoEdicion && _categoriaSeleccionada != null;
            _btnActualizar.Enabled = !_modoEdicion;
        }

        private static string TextoOpcional(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }
    }
}
