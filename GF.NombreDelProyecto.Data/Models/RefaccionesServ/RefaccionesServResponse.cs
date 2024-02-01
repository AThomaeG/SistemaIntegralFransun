using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesServ
{
    public class RefaccionesServResponse
    {
        public int? nofolio { get; set; }
        public string? id_sucursal { get; set; }
        public string? Tipo_Serv_COt { get; set; }
        public string? foliocotizacion { get; set; }
        public string? unidad_nombrecorto { get; set; }
        public string? clave_servicio { get; set; }
        public bool? requiere_tot { get; set; }
        public string? cliente { get; set; }
        public float? monto_mo { get; set; }
        public float? monto_ref { get; set; }
        public float? monto_tot { get; set; }
        public float? total { get; set; }
        public int? id_estatus { get; set; }
        public int? statusnew { get; set; }
        public string? estatus { get; set; }
        public string? pdf_path { get; set; }
        public string? error_message { get; set; }
        public string? fecha { get; set; }
        public string? idagente { get; set; }

    }
}
