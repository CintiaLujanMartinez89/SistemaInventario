using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SistemaInventario.Dao;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Formularios
{
    public class FrmAcceso : Form
    {
        private readonly UsuarioDao _usuarioDao = new UsuarioDao();
        private readonly TextBox _txtUsuario = new TextBox();
        private readonly TextBox _txtCorreo = new TextBox();
        private readonly TextBox _txtContrasena = new TextBox();
        private readonly TextBox _txtConfirmarContrasena = new TextBox();
        private readonly Label _lblTitulo = new Label();
        private readonly Label _lblAyuda = new Label();
        private readonly Label _lblCorreo = new Label();
        private readonly Label _lblContrasena = new Label();
        private readonly Label _lblConfirmar = new Label();
        private readonly Button _btnAccion = new Button();
        private readonly Button _btnRecuperar = new Button();
        private bool _configurandoAdministrador;

        public FrmAcceso()
        {
            Text = "Acceso - Sistema de Inventario";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(420, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _lblTitulo.SetBounds(30, 20, 360, 32);
            _lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);

            Label lblUsuario = new Label { Text = "Usuario", Left = 32, Top = 70, AutoSize = true };
            _txtUsuario.SetBounds(32, 92, 350, 28);

            _lblCorreo.Text = "Correo electrónico";
            _lblCorreo.SetBounds(32, 120, 350, 20);
            _txtCorreo.SetBounds(32, 142, 350, 28);

            _lblContrasena.Text = "Contraseña";
            _lblContrasena.SetBounds(32, 170, 350, 20);
            _txtContrasena.SetBounds(32, 192, 350, 28);
            _txtContrasena.UseSystemPasswordChar = true;

            _lblConfirmar.Text = "Confirmar contraseña";
            _lblConfirmar.SetBounds(32, 220, 350, 20);
            _txtConfirmarContrasena.SetBounds(32, 242, 350, 28);
            _txtConfirmarContrasena.UseSystemPasswordChar = true;

            _lblAyuda.SetBounds(32, 280, 350, 34);
            _lblAyuda.ForeColor = Color.DimGray;

            _btnAccion.SetBounds(257, 345, 125, 32);
            _btnAccion.Click += AccionSolicitada;
            _btnRecuperar.Text = "Olvidé contraseña";
            _btnRecuperar.SetBounds(32, 235, 155, 32);
            _btnRecuperar.Click += RecuperarContrasena;
            AcceptButton = _btnAccion;

            Controls.AddRange(new Control[]
            {
                _lblTitulo, lblUsuario, _txtUsuario, _lblCorreo, _txtCorreo,
                _lblContrasena, _txtContrasena, _lblConfirmar, _txtConfirmarContrasena,
                _lblAyuda, _btnAccion, _btnRecuperar
            });

            ActualizarPantalla();
        }

        private void ActualizarPantalla()
        {
            try
            {
                _configurandoAdministrador = !_usuarioDao.HayUsuarios();
                _lblTitulo.Text = _configurandoAdministrador ? "Crear administrador" : "Iniciar sesión";
                _lblAyuda.Text = _configurandoAdministrador
                    ? "Crea el primer usuario. La contraseña debe tener al menos 8 caracteres."
                    : "Ingresa tus credenciales para continuar.";
                _lblCorreo.Visible = _configurandoAdministrador;
                _txtCorreo.Visible = _configurandoAdministrador;
                _lblConfirmar.Visible = _configurandoAdministrador;
                _txtConfirmarContrasena.Visible = _configurandoAdministrador;
                _lblContrasena.Top = _configurandoAdministrador ? 170 : 130;
                _txtContrasena.Top = _configurandoAdministrador ? 192 : 152;
                _lblAyuda.Top = _configurandoAdministrador ? 280 : 195;
                _btnRecuperar.Visible = !_configurandoAdministrador;
                _btnAccion.Text = _configurandoAdministrador ? "Crear y entrar" : "Ingresar";
                ClientSize = new Size(420, _configurandoAdministrador ? 400 : 285);
                _btnAccion.Top = ClientSize.Height - 45;
                _btnRecuperar.Top = ClientSize.Height - 45;
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
                _btnAccion.Enabled = false;
            }
            catch (IOException ex)
            {
                MostrarError("No se pudo encontrar o abrir la base de datos. " + ex.Message);
                _btnAccion.Enabled = false;
            }
            catch (ConfigurationErrorsException ex)
            {
                MostrarError("La configuración de la aplicación no es válida. " + ex.Message);
                _btnAccion.Enabled = false;
            }
        }

        private void AccionSolicitada(object sender, EventArgs e)
        {
            if (_configurandoAdministrador)
            {
                CrearAdministradorInicial();
            }
            else
            {
                IniciarSesion();
            }
        }

        private void CrearAdministradorInicial()
        {
            if (_txtContrasena.Text != _txtConfirmarContrasena.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                _usuarioDao.CrearAdministradorInicial(
                    _txtUsuario.Text,
                    _txtCorreo.Text,
                    _txtContrasena.Text);
                Usuario administrador = _usuarioDao.IniciarSesion(_txtUsuario.Text, _txtContrasena.Text);
                Entrar(administrador);
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
                ActualizarPantalla();
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
        }

        private void RecuperarContrasena(object sender, EventArgs e)
        {
            using (FrmRecuperarAcceso formulario = new FrmRecuperarAcceso())
            {
                formulario.ShowDialog(this);
            }
        }

        private void IniciarSesion()
        {
            try
            {
                Usuario usuario = _usuarioDao.IniciarSesion(_txtUsuario.Text, _txtContrasena.Text);
                if (usuario == null)
                {
                    MostrarError("Usuario o contraseña incorrectos.");
                    _txtContrasena.Clear();
                    _txtContrasena.Focus();
                    return;
                }

                Entrar(usuario);
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
        }

        private void Entrar(Usuario usuario)
        {
            if (usuario == null)
            {
                MostrarError("No se pudo iniciar la sesión del usuario.");
                return;
            }

            SesionUsuario.Iniciar(usuario);
            Hide();
            using (FrmPrincipal principal = new FrmPrincipal())
            {
                principal.ShowDialog();
            }
            SesionUsuario.Cerrar();
            _txtContrasena.Clear();
            _txtConfirmarContrasena.Clear();
            Show();
            ActualizarPantalla();
            _txtUsuario.Focus();
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(this, mensaje, "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
