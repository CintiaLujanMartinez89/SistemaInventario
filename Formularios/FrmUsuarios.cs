using System;
using System.Windows.Forms;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;

namespace SistemaInventario.Formularios
{
    public class FrmUsuarios : FormularioModuloBase
    {
        private readonly UsuarioDao _usuarioDao = new UsuarioDao();
        private readonly TextBox _txtNombreUsuario = new TextBox();
        private readonly TextBox _txtContrasena = new TextBox();
        private readonly Button _btnCrear;

        public FrmUsuarios()
            : base("Usuarios", "Desde aquí el administrador puede crear cuentas que solo consultan la información.")
        {
            _txtContrasena.UseSystemPasswordChar = true;
            AgregarCampo("Nombre de usuario", _txtNombreUsuario);
            AgregarCampo("Contraseña (mínimo 8 caracteres)", _txtContrasena);

            AgregarColumna("Id", "Id", 80);
            AgregarColumna("NombreUsuario", "Usuario", 300);
            AgregarColumna("Rol", "Permiso", 220);

            _btnCrear = AgregarBoton("Crear usuario", CrearUsuario);
            AgregarBoton("Actualizar lista", ActualizarLista);
            EstablecerCamposHabilitados(true);
            EjecutarOperacion(CargarUsuarios);
        }

        private void CrearUsuario(object sender, EventArgs e)
        {
            EjecutarOperacion(() =>
            {
                _usuarioDao.CrearUsuarioConsulta(_txtNombreUsuario.Text, _txtContrasena.Text);
                _txtNombreUsuario.Clear();
                _txtContrasena.Clear();
                CargarUsuarios();
                MostrarInformacion("El usuario de consulta se creó correctamente.");
                _txtNombreUsuario.Focus();
            });
        }

        private void ActualizarLista(object sender, EventArgs e)
        {
            EjecutarOperacion(CargarUsuarios);
        }

        private void CargarUsuarios()
        {
            Tabla.Rows.Clear();
            foreach (Usuario usuario in _usuarioDao.ObtenerTodos())
            {
                AgregarFila(usuario, usuario.Id, usuario.NombreUsuario, usuario.Rol);
            }
        }
    }
}
