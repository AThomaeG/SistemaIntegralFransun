using GF.NombreDelProyecto.Data.Models.ClasificacionInventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.ClasificacionInventario
{
    public class ClasificacionInventarioResponse
    {
        public string? id_sucursal { get; set; }
        public string? IDSucursal { get; set; }
        public string? sucursal { get; set; }
        public string? clasificacion { get; set; }
        public string? mesesconsulta { get; set; }
        public int? mesesconsumo { get; set; }
        public float? resurtido { get; set; }
        public int? creationUserId { get; set; }
        public int? LastUpdateUserId { get; set; }
        public int? UserId { get; set; }
    }
}
