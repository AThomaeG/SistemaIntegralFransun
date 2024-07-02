using GF.NombreDelProyecto.Data.Models.Proveedores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Proveedores
{
    public class ProveedoresRequest
    {
        public string? controller { get; set; }
        public string? sLike { get; set; }
        public string? inputId { get; set; }
        public string? inputsSet { get; set; }
        public string? showcols { get; set; }
    }
}
