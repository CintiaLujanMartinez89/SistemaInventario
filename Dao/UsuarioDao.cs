using System;
using System.Collections.Generic;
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
                        "Activo INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1))" +
                        ");";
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

        public void CrearAdministradorInicial(string nombreUsuario, string contrasena)
        {
            ValidarDatos(nombreUsuario, contrasena);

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

                    InsertarUsuario(conexion, transaccion, nombreUsuario, contrasena, "Administrador");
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

        public void CrearUsuarioConsulta(string nombreUsuario, string contrasena)
        {
            if (!SesionUsuario.EsAdministrador)
            {
                throw new InvalidOperationException("Solo el administrador puede crear usuarios.");
            }

            ValidarDatos(nombreUsuario, contrasena);
            using (SqliteConnection conexion = ConexionBD.CrearConexion())
            {
                conexion.Open();
                InsertarUsuario(conexion, null, nombreUsuario, contrasena, "Consulta");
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
                        "SELECT Id, NombreUsuario, Rol FROM Usuarios WHERE Activo = 1 ORDER BY NombreUsuario;";
                    using (SqliteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                Id = lector.GetInt32(0),
                                NombreUsuario = lector.GetString(1),
                                Rol = lector.GetString(2)
                            });
                        }
                    }
                }
            }

            return usuarios;
        }

        private static void InsertarUsuario(
            SqliteConnection conexion,
            SqliteTransaction transaccion,
            string nombreUsuario,
            string contrasena,
            string rol)
        {
            string sal;
            string hash = HashContrasena.Crear(contrasena, out sal);

            using (SqliteCommand comando = conexion.CreateCommand())
            {
                comando.Transaction = transaccion;
                comando.CommandText =
                    "INSERT INTO Usuarios (NombreUsuario, Sal, HashContrasena, Rol) " +
                    "VALUES (@NombreUsuario, @Sal, @Hash, @Rol);";
                comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                comando.Parameters.AddWithValue("@Sal", sal);
                comando.Parameters.AddWithValue("@Hash", hash);
                comando.Parameters.AddWithValue("@Rol", rol);
                comando.ExecuteNonQuery();
            }
        }

        private static void ValidarDatos(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || nombreUsuario.Trim().Length < 3)
            {
                throw new ArgumentException("El nombre de usuario debe tener al menos 3 caracteres.");
            }

            if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 8)
            {
                throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
            }
        }
    }
}
