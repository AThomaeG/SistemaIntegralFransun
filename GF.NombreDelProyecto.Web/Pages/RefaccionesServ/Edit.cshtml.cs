using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.RefaccionesServ
{
    using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
    using GF.NombreDelProyecto.Data.Models.Agentes;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    using Newtonsoft.Json;

    public class EditModel : PageModel
    {
        [BindProperty]
        public int? Nofolio { get; set; }
        public int? Un_id { get; set; }
        public int? id_estatus { get; set; }
        public string? Tipo_Serv_COt { get; set; }
        public string? IDSucursal { get; set; }
        public string? Sucursal { get; set; }
        public string? IDAgente { get; set; }
        public string? Agente { get; set; }
        public string? FolioCotizacion { get; set; }
        public string? Ot_Ref { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public string? ClaveServicio { get; set; }
        public string? Servicio { get; set; }
        public decimal? Monto_Descto { get; set; }
        public decimal? Total { get; set; }
        public string? Fecha_Actualizacion { get; set; }
        public string? Fecha_Creacion { get; set; }
        public int? ReqFactura { get; set; }
        public string? Factura { get; set; }
        public RefaccionesServActividades[]? actividades { get; set; } 
        public RefaccionesServSeguimiento? seguimiento { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            this.Un_id = 2;
            this.Nofolio = id;
            var oCotizacion = new RefaccionesServ();
            var cotizacion          = oCotizacion.Get(this.Un_id, this.Nofolio);
            this.IDSucursal         = cotizacion.ID_Sucursal;
            this.Sucursal           = cotizacion.Sucursal;
            this.IDAgente           = cotizacion.id_agente;
            this.Agente             = cotizacion.id_agente;
            this.FolioCotizacion    = cotizacion.FolioCotizacion;
            this.Ot_Ref             = cotizacion.Ot_Ref;
            this.IdCliente          = cotizacion.IdCliente;
            this.Cliente            = cotizacion.Cliente;
            this.Monto_Descto       = cotizacion.Monto_Descto;
            this.Total              = cotizacion.Total;
            this.Fecha_Actualizacion    = cotizacion.Fecha_Actualizacion;
            this.Fecha_Creacion         = cotizacion.Fecha_Creacion;
            this.ReqFactura             = cotizacion.ReqFactura;
            this.Factura                = cotizacion.Factura;
            this.id_estatus             = cotizacion.id_estatus;

            this.actividades = oCotizacion.GetActividades(this.Un_id, this.Nofolio);
            this.seguimiento = oCotizacion.GetSeguimiento(this.Un_id, this.Nofolio);

            return Page();
        }
    }
}
