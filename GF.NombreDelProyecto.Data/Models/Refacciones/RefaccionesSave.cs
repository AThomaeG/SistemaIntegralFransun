using GF.NombreDelProyecto.Data.Models.Refacciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Refacciones
{
    public class RefaccionesSave
    {
        public int? Folio_COt { get; set; }
        public int? un_id { get; set; }
        public int? line_num { get; set; }
        public int? line_num_ref { get; set; }
        public string? codigorefaccion { get; set; }
        public string? refaccion { get; set; }
        public string? Unity { get; set; }
        public string? notas { get; set; }
        public decimal? cantidad { get; set; }
        public decimal? precioxuni { get; set; }
        public decimal? subtotal { get; set; }
        public decimal? descuento { get; set; }
        public decimal? total { get; set; }
        public int? aceptado { get; set; }
        public decimal? monto_mo { get; set; }
        public decimal? monto_ref { get; set; }
        public decimal? monto_servx { get; set; }
        public decimal? monto_total { get; set; }
        public string? fcestatus_update { get; set; }
        public int? UserId { get; set; }
    }
}
