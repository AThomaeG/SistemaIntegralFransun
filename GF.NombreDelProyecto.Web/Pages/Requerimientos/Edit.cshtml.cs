using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Requerimientos
{
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;
    using GF.NombreDelProyecto.Data.Models.Requerimientos;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    using Newtonsoft.Json;
    using System.Globalization;

    public class EditModel : PageModel
    {
        [BindProperty]
      
        public int? Un_id { get; set; }
        public string? id { get; set; }
        public string? ReqID { get; set; }
        public string? SucursalID { get; set; }
        public string? FechaReq { get; set; }
        public string? Estado { get; set; }
        public string? Tipo { get; set; }
        public string? Cubierto { get; set; }
        public string? FechaCubierto { get; set; }
        public decimal? MontoTotal { get; set; }
        public string? PedidoID { get; set; }
        public string? IDAsesor { get; set; }
        public string? Fecha_Actualizacion { get; set; }
        public string? Fecha_Creacion { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public string? Tipopago { get; set; }

        //public CotizacionesActividades[]? actividades { get; set; }
        public RequerimientosRefacciones[]? refaccionesReq { get; set; }
       // public CotizacionesSeguimiento? seguimiento { get; set; }

        public async Task<IActionResult> OnGetAsync(string? ReqID)
        
        {
            this.Un_id = 2;
            this.ReqID = ReqID;
            
            var oRequerimiento = new Requerimientos();
            var requerimiento  = oRequerimiento.Get(this.ReqID);
          //  this.SucursalID = requerimiento.SucursalID;
            this.FechaReq = requerimiento.FechaReq.ToString("yyyy-MM-dd");
            this.Estado = requerimiento.Estado; 
            this.Tipo = requerimiento.Tipo;
            this.Cubierto = requerimiento.Cubierto.ToString();
            this.FechaCubierto = requerimiento.FechaCubierto.ToString("yyyy-MM-dd");
            this.MontoTotal = requerimiento.MontoTotal;
            this.PedidoID = requerimiento.PedidoID;
            this.IDAsesor = requerimiento.IDAsesor;
            /*this.Fecha_Actualizacion = requerimiento.Fecha_Actualizacion;
            this.Fecha_Creacion = requerimiento.Fecha_Creacion;*/
            this.IdCliente = requerimiento.IdCliente;
            this.Cliente = requerimiento.Cliente;
            this.Tipopago = requerimiento.Tipopago;

            // this.actividades = oCotizacion.GetActividades(this.Un_id, this.Nofolio);
            this.refaccionesReq = oRequerimiento.GetRefaccionesReq(this.Un_id, this.ReqID);
           // this.seguimiento = oCotizacion.GetSeguimiento(this.Un_id, this.Nofolio);

            return Page();
        }
    }
}
