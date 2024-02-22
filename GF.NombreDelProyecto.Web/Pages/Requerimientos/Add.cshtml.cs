using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Requerimientos
{
    using GF.NombreDelProyecto.Data.Models.Requerimientos;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    public class AddModel : PageModel { 

           
        //public string? Tipo_Serv_COt { get; set; }
        public string? SucursalID { get; set; }
        public string? IDAsesor { get; set; }

        public void OnGet()
        {
        }
    }
}
