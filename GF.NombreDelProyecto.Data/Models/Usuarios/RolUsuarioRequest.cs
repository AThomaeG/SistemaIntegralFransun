using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Usuarios
{
    public class RolUsuarioRequest
    {
        public int Id { get; set; }
        public string Id_Usuario { get; set; }
        public string Log_Accion { get; set; }
        public string Log_Quien { get; set; }
    }
}
