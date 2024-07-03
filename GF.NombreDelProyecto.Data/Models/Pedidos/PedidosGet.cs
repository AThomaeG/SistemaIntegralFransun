using GF.NombreDelProyecto.Data.Models.Pedidos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Pedidos
{
    public class PedidosGet
    {
        public string? PedidoID { get; set; }
       // public string? ReqID { get; set; }
       // public string? SucursalID { get; set; }
        public DateTime FechaPed { get; set; }
        public string? Tipo { get; set; }
        public string? Estado { get; set; }
        public int? Colocado { get; set; }
        public DateTime FechaColocacion { get; set; }
        public decimal? MontoTotal { get; set; }
        public string? ProveedorId { get; set; }
        public string? ProveedorNombre { get; set; }
        public string? ProveedorAlmacen { get; set; }


    }
}
