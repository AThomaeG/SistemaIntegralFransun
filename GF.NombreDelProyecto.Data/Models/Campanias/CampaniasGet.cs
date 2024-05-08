using GF.NombreDelProyecto.Data.Models.Campanias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Campanias
{
    public class CampaniasGet
    {
        public string? id_sucursal { get; set; }
        public string? IDSucursal { get; set; }
        public string? sucursal { get; set; }
        public int? folio_campania { get; set; }
        public string? foliocampania { get; set; }
        public string? campania { get; set; }
        public int? cantidad { get; set; }
        public int? creationUserId { get; set; }
        public int? UserId { get; set; }
        public int? id_estatus { get; set; }
        public string? Estatus { get; set; }
        public string? creadaPor { get; set; }
        public string? fecha_creacion { get; set; }
        public string? modificadaPor { get; set; }
        public string? fecha_actualizacion { get; set; }
    }
}
