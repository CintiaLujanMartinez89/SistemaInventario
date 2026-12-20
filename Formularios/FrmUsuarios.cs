using System;
using System.Windows.Forms;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Formularios
{
    public class FrmUsuarios : FormularioModuloBase
    {
        private readonly UsuarioDao _usuarioDao = new UsuarioDao();
        private readonly TextBox _txtNombreUsuario = new TextBox();
        private readonly TextBox _txtCorreo = new TextBox();
        private readonly TextBox _txtContrasena = new TextBox();
        private readonly TextBox _txtConfirmarContrasena = new TextBox();
        private readonly Button _btnCrear;
        private readonly Button _btnCambiarContrasena;
        private readonly Button _btnDesactivar;
        private readonly Button _btnGuardarCorreo;
        private Usuario _usuarioSeleccionado;

        public FrmUsuarios()
            : base("Usuarios", "Crea usuarios de consulta, cambia sus contraseñas o desactiva sus cuentas.")
        {
            _txtContrasena.UseSystemPasswordChar = true;
            _txtConfirmarContrasena.UseSystemPasswordChar = true;
            AgregarCampo("Nombre de usuario", _txtNombreUsuario);
            AgregarCampo("Correo electrónico", _txtCorreo);
            AgregarCampo("Contraseña nueva (mínimo 8 caracteres)", _txtContrasena);
            AgregarCampo("Confirmar contraseña", _txtConfirmarContrasena);

            AgregarColumna("Id", "Id", 60);
            AgregarColumna("NombreUsuario", "Usuario", 180);
            AgregarColumna("Email", "Correo electrónico", 280);
            AgregarColumna("Rol", "Permiso", 110);
            AgregarColumna("Estado", "Estado", 110);

            _btnCrear = AgregarBoton("Crear usuario", CrearUsuario);
            _btnCambiarContrasena = AgregarBoton("Cambiar contraseña", CambiarContrasena);
            _btnDesactivar = AgregarBoton("Desactivar cuenta", DesactivarUsuario);
            _btnGuardarCorreo = AgregarBoton("Guardar correo", ActualizarCorreoSeleccionado);
            Button botonCodigoRecuperacion = AgregarBoton("Enviar código al correo", GenerarCodigoRecuperacion);
            botonCodigoRecuperacion.Width = 160;
            AgregarBoton("Actualizar lista", ActualizarLista);
            Tabla.CellClick += SeleccionarUsuario;
            BusquedaCambiada += RestablecerSeleccionAlBuscar;
            ActualizarEstadoBotones();
            EstablecerCamposHabilitados(true);
            EjecutarOperacion(CargarUsuarios);
        }

        private void CrearUsuario(object sender, EventArgs e)
        {
            if (_txtContrasena.Text != _txtConfirmarContrasena.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            EjecutarOperacion(() =>
            {
                _usuarioDao.CrearUsuarioConsulta(
                    _txtNombreUsuario.Text,
                    _txtCorreo.Text,
                    _txtContrasena.Text);
                LimpiarCamposContrasena();
                _txtNombreUsuario.Clear();
                _txtCorreo.Clear();
                CargarUsuarios();
                MostrarInformacion("El usuario de consulta se creó correctamente.");
                _txtNombreUsuario.Focus();
            });
        }

        private void CambiarContrasena(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null || _usuarioSeleccionado.Rol != "Consulta" || !_usuarioSeleccionado.Activo)
            {
                MostrarInformacion("Selecciona una cuenta de Consulta activa para cambiar su contraseña.");
                return;
            }

            if (_txtContrasena.Text != _txtConfirmarContrasena.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            EjecutarOperacion(() =>
            {
                _usuarioDao.CambiarContrasenaConsulta(_usuarioSeleccionado.Id, _txtContrasena.Text);
                LimpiarCamposContrasena();
                MostrarInformacion("La contraseña se cambió correctamente.");
            });
        }

        private void DesactivarUsuario(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null || _usuarioSeleccionado.Rol != "Consulta" || !_usuarioSeleccionado.Activo)
            {
                MostrarInformacion("Selecciona una cuenta de Consulta activa para desactivarla.");
                return;
            }

            if (MessageBox.Show(this,
                "La cuenta de " + _usuarioSeleccionado.NombreUsuario + " ya no podrá iniciar sesión. ¿Quieres continuar?",
                "Confirmar desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            EjecutarOperacion(() =>
            {
                _usuarioDao.DesactivarUsuarioConsulta(_usuarioSeleccionado.Id);
                _usuarioSeleccionado = null;
                LimpiarCamposContrasena();
                CargarUsuarios();
                ActualizarEstadoBotones();
                MostrarInformacion("La cuenta se desactivó. Su registro se conservó en la base de datos.");
            });
        }

        private void ActualizarCorreoSeleccionado(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null)
            {
                MostrarInformacion("Selecciona un usuario para guardar o actualizar su correo.");
                return;
            }

            EjecutarOperacion(() =>
            {
                _usuarioDao.ActualizarCorreoUsuario(_usuarioSeleccionado.Id, _txtCorreo.Text);
                CargarUsuarios();
                MostrarInformacion("El correo electrónico se guardó correctamente.");
            });
        }

        private void GenerarCodigoRecuperacion(object sender, EventArgs e)
        {
            try
            {
                string correo;
                string codigo = _usuarioDao.GenerarCodigoRecuperacionAdministrador(out correo);
                CorreoElectronico.EnviarCodigoRecuperacion(correo, codigo);
                MostrarInformacion("Enviamos un código de recuperación a tu correo. Vence en 15 minutos.");
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
            }
            catch (System.Configuration.ConfigurationErrorsException ex)
            {
                MostrarError(ex.Message);
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                MostrarError("No se pudo enviar el correo. Revisa la configuración SMTP. " + ex.Message);
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
        }

        private void SeleccionarUsuario(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            _usuarioSeleccionado = Tabla.Rows[e.RowIndex].Tag as Usuario;
            _txtCorreo.Text = _usuarioSeleccionado == null ? string.Empty : _usuarioSeleccionado.CorreoElectronico;
            LimpiarCamposContrasena();
            ActualizarEstadoBotones();
        }

        private void RestablecerSeleccionAlBuscar(object sender, EventArgs e)
        {
            _usuarioSeleccionado = null;
            _txtCorreo.Clear();
            LimpiarCamposContrasena();
            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool hayUsuarioSeleccionado = _usuarioSeleccionado != null;
            bool esConsultaActivaSeleccionada =
                hayUsuarioSeleccionado && _usuarioSeleccionado.Rol == "Consulta" && _usuarioSeleccionado.Activo;
            _btnCambiarContrasena.Enabled = esConsultaActivaSeleccionada;
            _btnDesactivar.Enabled = esConsultaActivaSeleccionada;
            _btnGuardarCorreo.Enabled = hayUsuarioSeleccionado;
        }

        private void LimpiarCamposContrasena()
        {
            _txtContrasena.Clear();
            _txtConfirmarContrasena.Clear();
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            EjecutarOperacion(CargarUsuarios);
        }

        private void CargarUsuarios()
        {
            _usuarioSeleccionado = null;
            _txtCorreo.Clear();
            Tabla.Rows.Clear();
            foreach (Usuario usuario in _usuarioDao.ObtenerTodos())
            {
                AgregarFila(usuario,
                    usuario.Id,
                    usuario.NombreUsuario,
                    usuario.CorreoElectronico,
                    usuario.Rol,
                    usuario.Activo ? "Activo" : "Desactivado");
            }
            ActualizarEstadoBotones();
        }
    }
}
