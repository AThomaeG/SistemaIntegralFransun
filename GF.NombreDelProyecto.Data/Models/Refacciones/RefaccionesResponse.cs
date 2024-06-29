using GF.NombreDelProyecto.Data.Models.Refacciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Refacciones
{
    public class RefaccionesResponse
    {
        public string? IDArticulo { get; set; }
        public string? NombreArticulo { get; set; }
        public string? UM { get; set; }
        public float? CostoUnitario { get; set; }
        public float? precioxhora { get; set; }
        public string? Clasificacion { get; set; }
        public string? ProveedorId { get; set; }
        public string? ProveedorNombre { get; set; }
        public string? ProveedorAlmacen{ get; set; }
    }
}
