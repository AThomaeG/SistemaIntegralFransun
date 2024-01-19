using GF.NombreDelProyecto.Data.Models.Pedidos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Pedidos
{
    public class PedidosRefacciones
    {
        public int? un_id { get; set; }
        public string? PedidoID { get; set; }
        public int? lineNum { get; set; }

        public string? ReqId { get; set; }
        public string? ItemId { get; set; }
        public string? refaccion { get; set; }
        public int? EsCore { get; set; }
        public decimal? cantidad { get; set; }

     
        public string? Unidad { get; set; }
        public decimal? precioU { get; set; }
        public decimal? Total { get; set; }
        public int? Cubierto { get; set; }
        public DateTime FechaCubierto { get; set; }
        public decimal? grantotal { get; set; }
    }
}
