using GF.NombreDelProyecto.Data.Models.Requerimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Requerimientos
{
    public class RequerimientosGet
    {
        public string? ReqID { get; set; }
        public string? SucursalID { get; set; }
        public DateTime FechaReq { get; set; }
        public string? Tipo { get; set; }
        public string? Estado { get; set; }
        public Boolean? Cubierto { get; set; }
        public DateTime FechaCubierto { get; set; }
        public decimal? MontoTotal { get; set; }
        public string? PedidoID { get; set; }
        public string? IDAsesor { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public string? Tipopago { get; set; }
    }
}
