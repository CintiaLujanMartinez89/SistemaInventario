using System;
using System.Configuration;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SistemaInventario.Dao;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Formularios
{
    public class FrmRecuperarAcceso : Form
    {
        private readonly UsuarioDao _usuarioDao = new UsuarioDao();
        private readonly TextBox _txtUsuario = new TextBox();
        private readonly TextBox _txtCodigo = new TextBox();
        private readonly TextBox _txtContrasena = new TextBox();
        private readonly TextBox _txtConfirmarContrasena = new TextBox();
        private readonly Button _btnEnviarCodigo = new Button();

        public FrmRecuperarAcceso()
        {
            Text = "Recuperar acceso de Administrador";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(440, 370);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            AgregarCampo("Usuario Administrador", _txtUsuario, 35);
            AgregarCampo("Código de recuperación", _txtCodigo, 95);
            AgregarCampo("Nueva contraseña (mínimo 8 caracteres)", _txtContrasena, 155);
            AgregarCampo("Confirmar nueva contraseña", _txtConfirmarContrasena, 215);

            _txtCodigo.UseSystemPasswordChar = true;
            _txtContrasena.UseSystemPasswordChar = true;
            _txtConfirmarContrasena.UseSystemPasswordChar = true;

            _btnEnviarCodigo.Text = "Enviar código al correo";
            _btnEnviarCodigo.Left = 32;
            _btnEnviarCodigo.Top = 300;
            _btnEnviarCodigo.Width = 150;
            _btnEnviarCodigo.Height = 32;
            _btnEnviarCodigo.Click += EnviarCodigo;

            Button botonCancelar = new Button
            {
                Text = "Cancelar",
                Left = 190,
                Top = 300,
                Width = 95,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };
            Button botonRestablecer = new Button
            {
                Text = "Restablecer",
                Left = 290,
                Top = 300,
                Width = 115,
                Height = 32
            };
            botonRestablecer.Click += RestablecerContrasena;
            AcceptButton = botonRestablecer;
            CancelButton = botonCancelar;
            Controls.Add(_btnEnviarCodigo);
            Controls.Add(botonCancelar);
            Controls.Add(botonRestablecer);
        }

        private void AgregarCampo(string etiqueta, TextBox campo, int posicionY)
        {
            Label texto = new Label
            {
                Text = etiqueta,
                Left = 32,
                Top = posicionY,
                AutoSize = true
            };
            campo.SetBounds(32, posicionY + 22, 370, 26);
            Controls.Add(texto);
            Controls.Add(campo);
        }

        private void EnviarCodigo(object sender, EventArgs e)
        {
            try
            {
                string correo;
                string codigo = _usuarioDao.SolicitarCodigoRecuperacionAdministrador(_txtUsuario.Text, out correo);
                CorreoElectronico.EnviarCodigoRecuperacion(correo, codigo);
                MessageBox.Show(this,
                    "Si el usuario Administrador tiene un correo configurado, se envió un código que vence en 15 minutos.",
                    "Solicitud enviada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
            }
            catch (ConfigurationErrorsException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SmtpException ex)
            {
                MostrarError("No se pudo enviar el correo. Revisa la configuración SMTP. " + ex.Message);
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
        }

        private void RestablecerContrasena(object sender, EventArgs e)
        {
            if (_txtContrasena.Text != _txtConfirmarContrasena.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                _usuarioDao.RestablecerContrasenaAdministrador(
                    _txtUsuario.Text,
                    _txtCodigo.Text.Trim(),
                    _txtContrasena.Text);

                MessageBox.Show(this,
                    "La contraseña se restableció correctamente. El código enviado ya no puede volver a utilizarse.",
                    "Acceso recuperado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(this, mensaje, "No se pudo recuperar el acceso",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
