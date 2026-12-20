using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace SistemaInventario.Utilidades
{
    public static class CorreoElectronico
    {
        public static void EnviarCodigoRecuperacion(string destinatario, string codigo)
        {
            string servidor = Environment.GetEnvironmentVariable("SISTEMA_INVENTARIO_SMTP_HOST");
            if (string.IsNullOrWhiteSpace(servidor))
            {
                servidor = "smtp.gmail.com";
            }

            string usuario = ObtenerConfiguracion("SISTEMA_INVENTARIO_SMTP_USER");
            string contrasena = ObtenerConfiguracion("SISTEMA_INVENTARIO_SMTP_PASSWORD");
            string remitente = Environment.GetEnvironmentVariable("SISTEMA_INVENTARIO_SMTP_FROM");
            string puertoTexto = Environment.GetEnvironmentVariable("SISTEMA_INVENTARIO_SMTP_PORT");

            if (string.IsNullOrWhiteSpace(remitente))
            {
                remitente = usuario;
            }

            int puerto = 587;
            if (!string.IsNullOrWhiteSpace(puertoTexto) && !int.TryParse(puertoTexto, out puerto))
            {
                throw new ConfigurationErrorsException(
                    "La variable SISTEMA_INVENTARIO_SMTP_PORT debe contener un número de puerto válido.");
            }

            if (puerto < 1 || puerto > 65535)
            {
                throw new ConfigurationErrorsException("El puerto SMTP debe estar entre 1 y 65535.");
            }

            MailAddress direccionRemitente;
            try
            {
                direccionRemitente = new MailAddress(remitente);
            }
            catch (FormatException ex)
            {
                throw new ConfigurationErrorsException(
                    "Configura SISTEMA_INVENTARIO_SMTP_FROM con una dirección de correo válida.", ex);
            }

            MailAddress direccionDestino;
            try
            {
                direccionDestino = new MailAddress(destinatario);
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException(
                    "El correo guardado para esta cuenta no es válido. Actualízalo desde Usuarios.", ex);
            }

            using (MailMessage mensaje = new MailMessage())
            {
                mensaje.From = direccionRemitente;
                mensaje.To.Add(direccionDestino);
                mensaje.Subject = "Código de recuperación - SistemaInventario";
                mensaje.Body =
                    "Tu código de recuperación es: " + codigo + Environment.NewLine + Environment.NewLine +
                    "Este código vence en 15 minutos y solo puede utilizarse una vez. " +
                    "Si no solicitaste recuperar el acceso, ignora este mensaje.";
                mensaje.IsBodyHtml = false;

                using (SmtpClient cliente = new SmtpClient(servidor, puerto))
                {
                    cliente.EnableSsl = true;
                    cliente.UseDefaultCredentials = false;
                    cliente.Credentials = new NetworkCredential(usuario, contrasena);
                    cliente.Timeout = 15000;
                    cliente.Send(mensaje);
                }
            }
        }

        private static string ObtenerConfiguracion(string nombreVariable)
        {
            string valor = Environment.GetEnvironmentVariable(nombreVariable);
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ConfigurationErrorsException(
                    "Configura la variable de entorno " + nombreVariable + " para habilitar el envío de correos.");
            }

            return valor;
        }
    }
}
