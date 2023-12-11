using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Cotizaciones
{
    public class CotizacionesRequest
    {
        public string? controller { get; set; }
        public string? IDSucursal { get; set; }
        public string? Tipo_Serv_COt { get; set; }
        public string? CodigoUnidad { get; set; }
        public string? Codigo { get; set; }
        public bool? Requiere_factura{ get; set; }
    }
}
