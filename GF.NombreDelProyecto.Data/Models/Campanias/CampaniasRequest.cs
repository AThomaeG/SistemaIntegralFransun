using GF.NombreDelProyecto.Data.Models.Campanias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Campanias
{
    public class CampaniasRequest
    {
        public int? Un_id { get; set; }
        public string? id_sucursal { get; set; }
        public string? IDSucursal { get; set; }
        public string? sucursal { get; set; }
        public int? folio_campania { get; set; }
        public string? foliocampania { get; set; }
        public int? Folio { get; set; }
        public string? campania { get; set; }
        public string? Nombre { get; set; }
        public string? causa { get; set; }
        public int? cantidad { get; set; }
        public int? creationUserId { get; set; }
        public int? UserId { get; set; }
        public int? activo { get; set; }
        public int? Estatus { get; set; }
        public int? estatus { get; set; }
    }
}
