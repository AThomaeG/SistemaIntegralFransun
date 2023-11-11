using GF.NombreDelProyecto.Data.Models.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Usuarios
{
    public class UsuariosResponse
    {
        public int Id { get; set; }
        public string? Correo { get; set; }
        public string Nombre { get; set; }
        public int? Id_Inicio { get; set; }
        public string? Usuario { get; set; }
        public bool? Activo { get; set; }
        public CategoriasYPermisosResponse[]? RolesYPermisos { get; set; }
    }
}
