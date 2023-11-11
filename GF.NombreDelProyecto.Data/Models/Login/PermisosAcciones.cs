using GF.NombreDelProyecto.Data.Models.Acciones;
using GF.NombreDelProyecto.Data.Models.Permisos;

namespace GF.NombreDelProyecto.Data.Models.Login
{
    public class PermisosAcciones
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Controlador { get; set; }
        public int Id_Accion { get; set; }
        public string Nombre_Accion { get; set; }
        public string Elemento_Accion { get; set; }
    }
}