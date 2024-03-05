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
        public int? Un_id { get; set; }
        public int? folio_cot { get; set; }
        public int? statusnew { get; set; }
        public string? IDSucursal { get; set; }
        public string? Tipo_Serv_COt { get; set; }
        public string? CodigoUnidad { get; set; }
        public string? Unidad_nombre { get; set; }
        public string? Unidad_noeconomico { get; set; }
        public string? Unidad_vin { get; set; }
        public string? Codigo { get; set; }
        public string? href { get; set; }
        public int? Requiere_factura{ get; set; }
        public string? IDAsesor { get; set; }
        public string? Cliente { get; set; }
        public string? Sucursal { get; set; }
        public string? Unidad { get; set; }
        public string? status { get; set; }
        public int? UserId { get; set; }
    }
}
