using GF.NombreDelProyecto.Data.Models.PermisosCategorias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Permisos
{
    public class PermisosRequest
    {
        public int Id { get; set; }
        public int? Id_PermisoCategoria { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Vista { get; set; }
        public string? Controlador { get; set; }
        public string Log_Accion { get; set; }
        public string Log_Quien { get; set; }
    }
}
