using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.RefaccionesServ
{
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    public class AddModel : PageModel
    {
        public string? Tipo_Serv_COt { get; set; }
        public string? IDSucursal { get; set; }
        public string? IDAgente { get; set; }
        public void OnGet()
        {
        }
    }
}
