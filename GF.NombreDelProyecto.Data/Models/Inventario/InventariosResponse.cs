using GF.NombreDelProyecto.Data.Models.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Inventario
{
    public class InventariosResponse
    {
        public string? IDAlmacen { get; set; }
        public decimal? Existencia { get; set; }

        public string? Ultimov { get; set; }

    }
}
