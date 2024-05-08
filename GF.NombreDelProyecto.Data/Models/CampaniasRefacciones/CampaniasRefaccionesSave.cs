using GF.NombreDelProyecto.Data.Models.CampaniasRefacciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.CampaniasRefacciones
{
    public class CampaniasRefaccionesSave
    {
        public int? Un_Id { get; set; }
        public int? Folio { get; set; }
        public int? line_num { get; set; }
        public int? Line_Num_Ref { get; set; }
        public string? Item_id { get; set; }
        public decimal? quantity { get; set; }
        public decimal? unitPrice { get; set; }
        public decimal? discount { get; set; }
        public string? notes { get; set; }
        public decimal? subtotal { get; set; }
        public decimal? descuento { get; set; }
        public decimal? total { get; set; }
        public int? aceptado { get; set; }
        public decimal? monto_mo { get; set; }
        public decimal? monto_ref { get; set; }
        public decimal? monto_servx { get; set; }
        public decimal? monto_total { get; set; }
        public string? fcestatus_update { get; set; }
        public string? IDSucursal { get; set; }
        public int? UserId { get; set; }
    }
}
