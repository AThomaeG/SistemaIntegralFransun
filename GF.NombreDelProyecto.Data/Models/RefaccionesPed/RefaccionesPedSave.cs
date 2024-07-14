using GF.NombreDelProyecto.Data.Models.RefaccionesPed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesPed
{
    public class RefaccionesPedSave
    {
        public int? un_id { get; set; }
        public string? PedidoID { get; set; }
        public string? ReqID { get; set; }
        public int? lineNum { get; set; }
        public string? ItemId { get; set; }
        public string? refaccion { get; set; }
        public int? EsCore { get; set; }
        public decimal? cantidad { get; set; }

        
        public string? Unidad { get; set; }
        public decimal? precioU { get; set; }
        public decimal? Total { get; set; }

        public decimal? grantotal { get; set; }
        public int? UserId { get; set; }

        public string? clasificacion { get; set; }
        public decimal? costo { get; set; }
        public string? IDCliente { get; set; }
        public string? Tipopago { get; set; }
    }
}
