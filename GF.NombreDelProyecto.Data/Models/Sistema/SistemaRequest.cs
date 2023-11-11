using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Sistema
{
    public class SistemaRequest
    {
        public int Id_Sistema { get; set; }
        public bool Envio_Correos { get; set; }
        public bool Modo_Productivo { get; set; }
        public bool Sistema_Activo { get; set; }
        public string Nombre_Portal { get; set; }
        public string Perfil_Correo { get; set; }
        public string Url_AccesosApi { get; set; }
        //public string Token_Geolocalizacion { get; set; }
        public string Correo_Programador { get; set; }
        public string Correo_Consultor { get; set; }
        public string Log_Accion { get; set; }
        public string Log_Quien { get; set; }
    }
}
