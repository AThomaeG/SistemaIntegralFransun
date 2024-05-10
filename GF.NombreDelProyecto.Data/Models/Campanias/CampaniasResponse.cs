using GF.NombreDelProyecto.Data.Models.Campanias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Campanias
{
    public class CampaniasResponse
    {
        public int? Un_Id { get; set; }
        public string? IDSucursal { get; set; }
        public int? no_folio { get; set; }
        public string? Folio { get; set; }
        public string? Campania { get; set; }
        public int? TotalRef { get; set; }
        public int? id_estatus { get; set; }
        public string? estatus { get; set; }
        public string? creadaPor { get; set; }
    }
}
