using GF.NombreDelProyecto.Data.Models.AlmxSucursal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.AlmxSucursal
{
    public class AlmxSucursalResponse
    {
        public string? id_sucursal { get; set; }
        public string? IDSucursal { get; set; }
        public string? sucursal { get; set; }
        public string? whse { get; set; }
        public string? name { get; set; }
        public int? consumo { get; set; }
        public int? disponible { get; set; }
        public int? creationUserId { get; set; }
        public int? LastUpdateUserId { get; set; }
        public int? UserId { get; set; }
    }
}
