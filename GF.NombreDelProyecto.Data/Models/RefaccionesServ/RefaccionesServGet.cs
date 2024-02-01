using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesServ
{
    public class RefaccionesServGet
    {
        public int? Nofolio { get; set; }
        public int? Un_id { get; set; }
        public int? id_estatus { get; set; }
        public string? Tipo_Serv_COt { get; set; }
        public string? ID_Sucursal { get; set; }
        public string? Sucursal { get; set; }
        public string? FolioCotizacion { get; set; }
        public string? Ot_Ref { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public string? Clave_Servicio { get; set; }
        public string? Servicio { get; set; }
        public string? Id_Unidad { get; set; }
        public string? Unidad_NombreCorto { get; set; }
        public string? Num_Economico { get; set; }
        public string? Vin { get; set; }
        public decimal? Monto_Mo { get; set; }
        public decimal? Monto_Ref { get; set; }
        public decimal? Serv_Ext{ get; set; }
        public decimal? Total { get; set; }
        public string? Fecha_Actualizacion { get; set; }
        public string? Fecha_Creacion { get; set; }
        public int? ReqFactura { get; set; }
        public string? Factura { get; set; }
        public string? fecha { get; set; }
        public string? idagente { get; set; }

    }
}
