using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Acciones
{
    public class AccionesResponse
    {
        public int Id { get; set; }
        public int? Id_RolPermiso { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Elemento { get; set; }
        public bool Log_Activo { get; set; }
    }
}
