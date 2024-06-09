using GF.NombreDelProyecto.Data.Models.ReposicionAB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.ReposicionAB
{
    public class ReposicionABRepDisponible
    {
        public DateTime fecha { get; set; }
        public string? Almacen { get; set; }
        public string? NombreAlmacen { get; set; }
        public string? itemcode { get; set; }
        public string? itemname { get; set; }
        public string? abccode { get; set; }
        public decimal disponible { get; set; }
        public decimal Especial { get; set; }    
        public decimal CostoUnitario { get; set; }
    }
}
