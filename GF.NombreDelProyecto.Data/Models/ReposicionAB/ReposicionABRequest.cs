using GF.NombreDelProyecto.Data.Models.ReposicionAB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.ReposicionAB
{
    public class ReposicionABRequest
    {
        public string? controller { get; set; }
        public string? itemcode { get; set; }
        public string? abccode { get; set; }
        public string? idsucursal { get; set; }
        public decimal? monto_por_pedir { get; set; }
    }
}
