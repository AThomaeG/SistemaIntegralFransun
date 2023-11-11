using GF.NombreDelProyecto.Data.Models.Permisos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Roles
{
    public class CategoriasYPermisosResponse
    {
        public int? Id { get; set; }
        public string? Nombre { get; set; }
        public string? Id_Usuario { get; set; }
        public PermisosResponse[]? Permisos { get; set; }
        //public PermisosResponse[] Permisos { get; set; }
        public bool? Log_Activo { get; set; }
    }
}
