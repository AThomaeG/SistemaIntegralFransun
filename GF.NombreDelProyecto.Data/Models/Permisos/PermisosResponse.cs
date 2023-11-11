using GF.NombreDelProyecto.Data.Models.PermisosCategorias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Permisos
{
    public class PermisosResponse
    {
        public int Id { get; set; }
        public int Id_PermisoCategoria { get; set; }
        public string Nombre_PermisoCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Vista { get; set; }
        public string Controlador { get; set; }
        public bool? Log_Activo { get; set; }
    }
}
