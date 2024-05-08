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
        public string? IDSucursal { get; set; }
        public int? Folio { get; set; }
        public int? line_num { get; set; }
        public string? Item_id { get; set; }
        public decimal? quantity { get; set; }
        public int? UserId { get; set; }
    }
}
