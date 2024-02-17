using GF.NombreDelProyecto.Data.Models.RefaccionesReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesReq
{
    public class RefaccionesReqResponse
    {
        public string? IDArticulo { get; set; }
        public string? NombreArticulo { get; set; }
        public string? UM { get; set; }
        public float? CostoUnitario { get; set; }
        public float? precioxhora { get; set; }
    }
}
