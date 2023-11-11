using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Login
{
    public class Usuario
    {
        public int Id_Usuario { get; set; }
        public string Correo_Usuario { get; set; }
        public bool Activo_Usuario { get; set; }
        public int Id_Inicio { get; set; }
    }
}
