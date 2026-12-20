namespace SistemaInventario.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public string CorreoElectronico { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
    }
}
