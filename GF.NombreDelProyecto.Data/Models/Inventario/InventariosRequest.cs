using GF.NombreDelProyecto.Data.Models.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Inventario
{
    public class InventariosRequest
    {
        public string? controller { get; set; }
        public string? ItemId { get; set; }
     
    }
}
