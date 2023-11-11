using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Login
{
    public class UsuarioResponse
    {
        public int Id { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string Email { get; set; }
        public string Nombre_Inicio { get; set; }

        public PermisoItem[] Permisos { get; set; }
        public CategoriasResponse[] Categorias { get; set; }
        public PermisosAcciones[] PermisosAcciones { get; set; }
    }
}
