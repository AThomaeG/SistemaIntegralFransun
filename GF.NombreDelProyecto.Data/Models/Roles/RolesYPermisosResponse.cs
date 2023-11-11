using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Roles
{
    public class RolesYPermisosResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public PermisosAcionesRequest[] Id_Permiso { get; set; }
        public string Log_Accion { get; set; }
        public string Log_Quien { get; set; }
        public bool? Log_Activo { get; set; }
    }
}
