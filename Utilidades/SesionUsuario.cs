using SistemaInventario.Entidades;

namespace SistemaInventario.Utilidades
{
    public static class SesionUsuario
    {
        public static Usuario UsuarioActual { get; private set; }

        public static bool EsAdministrador
        {
            get
            {
                return UsuarioActual != null && UsuarioActual.Rol == "Administrador";
            }
        }

        public static void Iniciar(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        public static void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}
