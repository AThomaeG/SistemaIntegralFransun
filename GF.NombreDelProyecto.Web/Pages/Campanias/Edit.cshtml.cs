using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Campanias
{
    using GF.NombreDelProyecto.Data.Models.Campanias;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class EditModel : PageModel
    {
        [BindProperty]
        public int? Nofolio { get; set; }
        public int? Un_id { get; set; }
        public int? id_estatus { get; set; }
        public int? Estatus { get; set; }
        public string? IDSucursal { get; set; }
        public string? Sucursal { get; set; }
        public string? Nombre { get; set; }
        public string? creadaPor { get; set; }
        public string? fecha_creacion { get; set; }
        public string? modificadaPor { get; set; }
        public string? fecha_actualizacion { get; set; }
        public CampaniasActividades[]? actividades { get; set; } 
        //public RefaccionesServSeguimiento? seguimiento { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            this.Un_id = 2;
            this.Nofolio = id;
            var oCampania         = new Campanias();
            var campania          = oCampania.Get(this.Un_id, this.Nofolio);
            this.IDSucursal       = campania.IDSucursal;
            this.id_estatus       = campania.id_estatus;
            this.Nombre           = campania.campania;
            this.creadaPor        = campania.creadaPor;
            this.fecha_creacion   = campania.fecha_creacion;
            this.modificadaPor    = campania.modificadaPor;
            this.fecha_actualizacion = campania.fecha_actualizacion;
            
            this.actividades      = oCampania.GetActividades(this.Un_id, this.Nofolio);

            return Page();
        }
    }
}
