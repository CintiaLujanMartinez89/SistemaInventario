using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace SistemaInventario.Entidades
    {
        public class Producto
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public decimal PrecioCompra { get; set; }
            public decimal PrecioVenta { get; set; }
            public int StockActual { get; set; }
            public int StockMinimo { get; set; }
            public int CategoriaId { get; set; }
        }
    }

