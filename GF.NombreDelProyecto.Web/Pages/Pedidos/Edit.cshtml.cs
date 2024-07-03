using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Pedidos
{
    using GF.NombreDelProyecto.Data.Models.Pedidos;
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
        public string? PedidoID { get; set; }
       // public string? id { get; set; }
        public string? ReqID { get; set; }
      //  public string? SucursalID { get; set; }
        public string? FechaPed { get; set; }
        public string? Estado { get; set; }
        public string? Tipo { get; set; }
        public string? Colocado { get; set; }
        public string? FechaColocacion { get; set; }
        public decimal? MontoTotal { get; set; }
      
        public string? ProveedorId { get; set; }
        public string? ProveedorNombre { get; set; }
        public string? ProveedorAlmacen { get; set; }




        // public string? Fecha_Actualizacion { get; set; }
        // public string? Fecha_Creacion { get; set; }

        //public CotizacionesActividades[]? actividades { get; set; }
        public PedidosRefacciones[]? refaccionesPed { get; set; }
       // public CotizacionesSeguimiento? seguimiento { get; set; }

        public async Task<IActionResult> OnGetAsync(string? PedidoID)
        
        {
            this.Un_id = 2;
            this.PedidoID = PedidoID;
       
            
            var oPedido = new Pedidos();
            var pedidos  = oPedido.Get(this.PedidoID);
            // this.SucursalID = pedidos.SucursalID;
            //this.ReqID = pedidos.ReqID;
            this.FechaPed = pedidos.FechaPed.ToString("yyyy-MM-dd");
            this.Estado = pedidos.Estado; 
            this.Tipo = pedidos.Tipo;
            //this.Cubierto = requerimiento.Cubierto;
            //this.FechaCubierto = requerimiento.FechaCubierto;
            this.MontoTotal = pedidos.MontoTotal;
          
            this.ProveedorId = pedidos.ProveedorId.ToString();

            this.ProveedorNombre = pedidos.ProveedorNombre;

            this.ProveedorAlmacen = pedidos.ProveedorAlmacen;

            /*this.Fecha_Actualizacion = requerimiento.Fecha_Actualizacion;
            this.Fecha_Creacion = requerimiento.Fecha_Creacion;*/
    

           // this.actividades = oCotizacion.GetActividades(this.Un_id, this.Nofolio);
           this.refaccionesPed = oPedido.GetRefaccionesPed(this.Un_id, this.PedidoID);
           // this.seguimiento = oCotizacion.GetSeguimiento(this.Un_id, this.Nofolio);

            return Page();
        }
    }
}
