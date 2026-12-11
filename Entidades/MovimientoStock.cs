using System;

namespace SistemaInventario.Entidades
{
    public class MovimientoStock
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int? ProveedorId { get; set; }
        public string Tipo { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public string Observacion { get; set; }
    }
}
