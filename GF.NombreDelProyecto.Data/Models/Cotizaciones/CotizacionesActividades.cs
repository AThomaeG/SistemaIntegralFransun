using GF.NombreDelProyecto.Data.Models.Cotizaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Cotizaciones
{
    public class CotizacionesActividades
    {
        public int? Folio_COt { get; set; }
        public int? un_id { get; set; }
        public int? line_num { get; set; }
        public string? item_id { get; set; }
        public string? codigo { get; set; }
        public string? nombreactividad { get; set; }
        public string? Unity { get; set; }
        public string? notas { get; set; }
        public decimal? ctdhoras { get; set; }
        public decimal? precioxhr { get; set; }
        public decimal? subtotal { get; set; }
        public decimal? descuento { get; set; }
        public decimal? total { get; set; }
        public int? aceptado { get; set; }
    }
}
