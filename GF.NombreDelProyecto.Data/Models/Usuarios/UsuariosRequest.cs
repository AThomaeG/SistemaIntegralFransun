using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Usuarios
{
    public class UsuariosRequest
    {
        public int Id { get; set; }
        public string? Usuario { get; set; }
        public int? Id_Inicio { get; set; }
        public bool? Activo { get; set; }
        public string Log_Accion { get; set; }
        public string Log_Quien { get; set; }
    }
}
