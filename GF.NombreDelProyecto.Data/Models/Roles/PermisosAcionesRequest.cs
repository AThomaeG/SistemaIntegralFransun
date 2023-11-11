using GF.NombreDelProyecto.Data.Models.Acciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Roles
{
    public class PermisosAcionesRequest
    {
        public int Id_Permiso { get; set; }
        public int Id_PermisoAccion { get; set; }
        public string? Nombre { get; set; }
        public string? Controlador { get; set; }
        public bool? Log_Activo { get; set; }
        public AccionesResponse[]? Acciones {get; set;}
    }
}
