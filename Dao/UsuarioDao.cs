using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Mail;
using Microsoft.Data.Sqlite;
using SistemaInventario.Entidades;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Dao
{
    public class UsuarioDao
    {
        public void CrearTablaSiNoExiste()
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "CREATE TABLE IF NOT EXISTS Usuarios (" +
                        "Id INTEGER PRIMARY KEY, " +
                        "NombreUsuario TEXT NOT NULL COLLATE NOCASE UNIQUE, " +
                        "Sal TEXT NOT NULL, " +
                        "HashContrasena TEXT NOT NULL, " +
                        "Rol TEXT NOT NULL CHECK (Rol IN ('Administrador', 'Consulta')), " +
                        "Activo INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)), " +
                        "Email TEXT NULL, " +
                        "RecoverySal TEXT NULL, " +
                        "RecoveryHash TEXT NULL, " +
                        "RecoveryExpiresAt TEXT NULL" +
                        ");";
                    comando.ExecuteNonQuery();
                }

                AsegurarColumnaRecuperacion(conexion, "Email");
                AsegurarColumnaRecuperacion(conexion, "RecoverySal");
                AsegurarColumnaRecuperacion(conexion, "RecoveryHash");
                AsegurarColumnaRecuperacion(conexion, "RecoveryExpiresAt");
            }
        }

        private static void AsegurarColumnaRecuperacion(SqliteConnection conexion, string nombreColumna)
        {
            bool existe = false;
            using (SqliteCommand comando = conexion.CreateCommand())
            {
                comando.CommandText = "PRAGMA table_info(Usuarios);";
                using (SqliteDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        if (lector.GetString(1) == nombreColumna)
                        {
                            existe = true;
                            break;
                        }
                    }
                }
            }

            if (!existe)
            {
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "ALTER TABLE Usuarios ADD COLUMN " + nombreColumna + " TEXT NULL;";
                    comando.ExecuteNonQuery();
                }
            }
        }

        public bool HayUsuarios()
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT EXISTS(SELECT 1 FROM Usuarios WHERE Activo = 1);";
                    return Convert.ToInt32(comando.ExecuteScalar()) == 1;
                }
            }
        }

        public void CrearAdministradorInicial(string nombreUsuario, string correoElectronico, string contrasena)
        {
            ValidarDatos(nombreUsuario, correoElectronico, contrasena);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    using (SqliteCommand comprobar = conexion.CreateCommand())
                    {
                        comprobar.Transaction = transaccion;
                        comprobar.CommandText = "SELECT COUNT(*) FROM Usuarios;";
                        if (Convert.ToInt32(comprobar.ExecuteScalar()) != 0)
                        {
                            throw new InvalidOperationException(
                                "Ya existe un usuario. Inicia sesión para continuar.");
                        }
                    }

                    InsertarUsuario(
                        conexion,
                        transaccion,
                        nombreUsuario,
                        correoElectronico,
                        contrasena,
                        "Administrador");
                    transaccion.Commit();
                }
            }
        }

        public Usuario IniciarSesion(string nombreUsuario, string contrasena)
        {
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, NombreUsuario, Sal, HashContrasena, Rol " +
                        "FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND Activo = 1;";
                    comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());

                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        string sal = lector.GetString(2);
                        string hash = lector.GetString(3);
                        if (!HashContrasena.Verificar(contrasena, sal, hash))
                        {
                            return null;
                        }

                        return new Usuario
                        {
                            Id = lector.GetInt32(0),
                            NombreUsuario = lector.GetString(1),
                            Rol = lector.GetString(4)
                        };
                    }
                }
            }
        }

        public void CrearUsuarioConsulta(string nombreUsuario, string correoElectronico, string contrasena)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede crear usuarios.");
            }

            ValidarDatos(nombreUsuario, correoElectronico, contrasena);
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                InsertarUsuario(conexion, null, nombreUsuario, correoElectronico, contrasena, "Consulta");
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede consultar la administración de usuarios.");
            }

            List<Usuario> usuarios = new List<Usuario>();
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "SELECT Id, NombreUsuario, Email, Rol, Activo FROM Usuarios " +
                        "ORDER BY Activo DESC, NombreUsuario;";
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                Id = lector.GetInt32(0),
                                NombreUsuario = lector.GetString(1),
                                CorreoElectronico = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                                Rol = lector.GetString(3),
                                Activo = lector.GetInt32(4) == 1
                            });
                        }
                    }
                }
            }

            return usuarios;
        }

        public void ActualizarCorreoUsuario(int usuarioId, string correoElectronico)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede actualizar correos electrónicos.");
            }

            ValidarCorreo(correoElectronico);
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Usuarios SET Email = @Email, RecoverySal = NULL, RecoveryHash = NULL, " +
                        "RecoveryExpiresAt = NULL WHERE Id = @Id;";
                    comando.Parameters.AddWithValue("@Email", correoElectronico.Trim());
                    comando.Parameters.AddWithValue("@Id", usuarioId);
                    if (comando.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException("No se encontró el usuario seleccionado.");
                    }
                }
            }
        }

        public void CambiarContrasenaConsulta(int usuarioId, string nuevaContrasena)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede cambiar contraseñas de usuarios.");
            }

            ValidarContrasena(nuevaContrasena);

            string sal;
            string hash = HashContrasena.Crear(nuevaContrasena, out sal);
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Usuarios SET Sal = @Sal, HashContrasena = @Hash " +
                        "WHERE Id = @Id AND Rol = 'Consulta';";
                    comando.Parameters.AddWithValue("@Sal", sal);
                    comando.Parameters.AddWithValue("@Hash", hash);
                    comando.Parameters.AddWithValue("@Id", usuarioId);

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException("No se encontró una cuenta de Consulta para cambiarle la contraseña.");
                    }
                }
            }
        }

        public void DesactivarUsuarioConsulta(int usuarioId)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede desactivar usuarios.");
            }

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText =
                        "UPDATE Usuarios SET Activo = 0 " +
                        "WHERE Id = @Id AND Rol = 'Consulta' AND Activo = 1;";
                    comando.Parameters.AddWithValue("@Id", usuarioId);

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        throw new InvalidOperationException("No se encontró una cuenta de Consulta activa para desactivar.");
                    }
                }
            }
        }

        public string GenerarCodigoRecuperacionAdministrador(out string correoElectronico)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador conectado puede solicitar su código de recuperación.");
            }

            return SolicitarCodigoRecuperacionAdministrador(
                SesionUsuario.UsuarioActual.NombreUsuario,
                out correoElectronico);
        }

        public string SolicitarCodigoRecuperacionAdministrador(string nombreUsuario, out string correoElectronico)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                throw new ArgumentException("Escribe el nombre de usuario Administrador.");
            }

            string codigo = CrearCodigoRecuperacion();
            string sal;
            string hash = HashContrasena.Crear(codigo, out sal);
            string vence = DateTime.UtcNow.AddMinutes(15).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    int usuarioId;
                    using (SqliteCommand buscar = conexion.CreateCommand())
                    {
                        buscar.Transaction = transaccion;
                        buscar.CommandText =
                            "SELECT Id, Email FROM Usuarios " +
                            "WHERE NombreUsuario = @NombreUsuario AND Rol = 'Administrador' AND Activo = 1;";
                        buscar.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                        using (SqliteDataReader lector = buscar.ExecuteReader())
                        {
                            if (!lector.Read() || lector.IsDBNull(1) || string.IsNullOrWhiteSpace(lector.GetString(1)))
                            {
                                throw new InvalidOperationException(
                                    "No se encontró un correo configurado para esa cuenta Administradora.");
                            }

                            usuarioId = lector.GetInt32(0);
                            correoElectronico = lector.GetString(1);
                        }
                    }

                    using (SqliteCommand guardar = conexion.CreateCommand())
                    {
                        guardar.Transaction = transaccion;
                        guardar.CommandText =
                            "UPDATE Usuarios SET RecoverySal = @Sal, RecoveryHash = @Hash, RecoveryExpiresAt = @Vence " +
                            "WHERE Id = @Id AND Activo = 1;";
                        guardar.Parameters.AddWithValue("@Sal", sal);
                        guardar.Parameters.AddWithValue("@Hash", hash);
                        guardar.Parameters.AddWithValue("@Vence", vence);
                        guardar.Parameters.AddWithValue("@Id", usuarioId);
                        guardar.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                }
            }

            return codigo;
        }

        public void RestablecerContrasenaAdministrador(
            string nombreUsuario,
            string codigoRecuperacion,
            string nuevaContrasena)
        {
            ValidarContrasena(nuevaContrasena);
            if (string.IsNullOrWhiteSpace(codigoRecuperacion))
            {
                throw new ArgumentException("Escribe el código recibido por correo electrónico.");
            }

            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                using (SqliteTransaction transaccion = conexion.BeginTransaction())
                {
                    int usuarioId;
                    string salCodigoGuardado;
                    string hashCodigoGuardado;
                    string vence;
                    using (SqliteCommand buscar = conexion.CreateCommand())
                    {
                        buscar.Transaction = transaccion;
                        buscar.CommandText =
                            "SELECT Id, RecoverySal, RecoveryHash, RecoveryExpiresAt FROM Usuarios " +
                            "WHERE NombreUsuario = @NombreUsuario AND Rol = 'Administrador' AND Activo = 1;";
                        buscar.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                        using (SqliteDataReader lector = buscar.ExecuteReader())
                        {
                            if (!lector.Read() || lector.IsDBNull(1) || lector.IsDBNull(2) || lector.IsDBNull(3))
                            {
                                throw new InvalidOperationException(
                                    "No se pudo validar el código. Solicita uno nuevo e inténtalo otra vez.");
                            }

                            usuarioId = lector.GetInt32(0);
                            salCodigoGuardado = lector.GetString(1);
                            hashCodigoGuardado = lector.GetString(2);
                            vence = lector.GetString(3);
                        }
                    }

                    DateTime fechaVencimiento;
                    if (!DateTime.TryParseExact(
                        vence,
                        "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                        out fechaVencimiento) || DateTime.UtcNow > fechaVencimiento ||
                        !HashContrasena.Verificar(codigoRecuperacion.Trim(), salCodigoGuardado, hashCodigoGuardado))
                    {
                        throw new InvalidOperationException(
                            "El código es incorrecto o venció. Solicita uno nuevo e inténtalo otra vez.");
                    }

                    string salContrasena;
                    string hashContrasena = HashContrasena.Crear(nuevaContrasena, out salContrasena);
                    using (SqliteCommand actualizar = conexion.CreateCommand())
                    {
                        actualizar.Transaction = transaccion;
                        actualizar.CommandText =
                            "UPDATE Usuarios SET Sal = @Sal, HashContrasena = @Hash, " +
                            "RecoverySal = NULL, RecoveryHash = NULL, RecoveryExpiresAt = NULL " +
                            "WHERE Id = @Id AND Rol = 'Administrador' AND Activo = 1;";
                        actualizar.Parameters.AddWithValue("@Sal", salContrasena);
                        actualizar.Parameters.AddWithValue("@Hash", hashContrasena);
                        actualizar.Parameters.AddWithValue("@Id", usuarioId);
                        if (actualizar.ExecuteNonQuery() == 0)
                        {
                            throw new InvalidOperationException("No se pudo actualizar la cuenta Administradora.");
                        }
                    }

                    transaccion.Commit();
                }
            }
        }

        private static string CrearCodigoRecuperacion()
        {
            byte[] bytes = new byte[10];
            using (System.Security.Cryptography.RandomNumberGenerator generador =
                System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                generador.GetBytes(bytes);
            }

            char[] digitos = new char[bytes.Length];
            for (int indice = 0; indice < bytes.Length; indice++)
            {
                digitos[indice] = (char)('0' + bytes[indice] % 10);
            }

            return new string(digitos);
        }

        private static void InsertarUsuario(
            SqliteConnection conexion,
            SqliteTransaction transaccion,
            string nombreUsuario,
            string correoElectronico,
            string contrasena,
            string rol)
        {
            string sal;
            string hash = HashContrasena.Crear(contrasena, out sal);

            using (SqliteCommand comando = conexion.CreateCommand())
            {
                comando.Transaction = transaccion;
                comando.CommandText =
                    "INSERT INTO Usuarios (NombreUsuario, Email, Sal, HashContrasena, Rol) " +
                    "VALUES (@NombreUsuario, @Email, @Sal, @Hash, @Rol);";
                comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                comando.Parameters.AddWithValue("@Email", correoElectronico.Trim());
                comando.Parameters.AddWithValue("@Sal", sal);
                comando.Parameters.AddWithValue("@Hash", hash);
                comando.Parameters.AddWithValue("@Rol", rol);
                comando.ExecuteNonQuery();
            }
        }

        private static void ValidarDatos(string nombreUsuario, string correoElectronico, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || nombreUsuario.Trim().Length < 3)
            {
                throw new ArgumentException("El nombre de usuario debe tener al menos 3 caracteres.");
            }

            ValidarCorreo(correoElectronico);
            ValidarContrasena(contrasena);
        }

        private static void ValidarCorreo(string correoElectronico)
        {
            if (string.IsNullOrWhiteSpace(correoElectronico))
            {
                throw new ArgumentException("Escribe una dirección de correo electrónico.");
            }

            try
            {
                MailAddress direccion = new MailAddress(correoElectronico.Trim());
                if (direccion.Address != correoElectronico.Trim())
                {
                    throw new ArgumentException("Escribe una dirección de correo electrónico válida.");
                }
            }
            catch (FormatException)
            {
                throw new ArgumentException("Escribe una dirección de correo electrónico válida.");
            }
        }

        private static void ValidarContrasena(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 8)
            {
                throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
            }
        }
    }
}
