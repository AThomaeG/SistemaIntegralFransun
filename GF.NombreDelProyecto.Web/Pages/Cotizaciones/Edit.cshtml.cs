using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Cotizaciones
{
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;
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
        public string? FolioCotizacion { get; set; }
        public string? Ot_Ref { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public string? ClaveServicio { get; set; }
        public string? Servicio { get; set; }
        public string? Id_Unidad { get; set; }
        public string? Unidad { get; set; }
        public string? Num_Economico { get; set; }
        public string? Vin { get; set; }
        public decimal? Monto_Mo { get; set; }
        public decimal? Monto_Ref { get; set; }
        public decimal? Serv_Ext { get; set; }
        public decimal? Total { get; set; }
        public string? Fecha_Actualizacion { get; set; }
        public string? Fecha_Creacion { get; set; }
        public int? ReqFactura { get; set; }
        public string? Factura { get; set; }
        public string? IDAsesor { get; set; }
        public CotizacionesActividades[]? actividades { get; set; }
        public CotizacionesRefacciones[]? refacciones { get; set; }
        public CotizacionesSeguimiento? seguimiento { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            this.Un_id = 2;
            this.Nofolio = id;
            var oCotizacion = new Cotizaciones();
            var cotizacion  = oCotizacion.Get(this.Un_id, this.Nofolio);
            this.Tipo_Serv_COt = cotizacion.Clave_Servicio;
            this.IDSucursal = cotizacion.ID_Sucursal;
            this.Sucursal = cotizacion.Sucursal;
            this.FolioCotizacion = cotizacion.FolioCotizacion;
            this.Ot_Ref = cotizacion.Ot_Ref;
            this.IdCliente = cotizacion.IdCliente;
            this.Cliente = cotizacion.Cliente;
            this.ClaveServicio = cotizacion.Clave_Servicio;
            this.Servicio = cotizacion.Servicio;
            this.Id_Unidad = cotizacion.Id_Unidad;
            this.Unidad = cotizacion.Unidad_NombreCorto;
            this.Num_Economico = cotizacion.Num_Economico;
            this.Vin = cotizacion.Vin;
            this.Monto_Mo = cotizacion.Monto_Mo;
            this.Monto_Ref = cotizacion.Monto_Ref;
            this.Serv_Ext = cotizacion.Serv_Ext;
            this.Total = cotizacion.Total;
            this.Fecha_Actualizacion = cotizacion.Fecha_Actualizacion;
            this.Fecha_Creacion = cotizacion.Fecha_Creacion;
            this.ReqFactura = cotizacion.ReqFactura;
            this.Factura = cotizacion.Factura;
            this.id_estatus = cotizacion.id_estatus;
            this.IDAsesor = cotizacion.id_agente;

            this.actividades = oCotizacion.GetActividades(this.Un_id, this.Nofolio);
            this.refacciones = oCotizacion.GetRefacciones(this.Un_id, this.Nofolio);
            this.seguimiento = oCotizacion.GetSeguimiento(this.Un_id, this.Nofolio);

            return Page();
        }
    }
}
