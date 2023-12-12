using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.SistemaIntegralFransun.Web.Pages.Cotizaciones
{
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    public class EditModel : PageModel
    {
        public string? Tipo_Serv_COt { get; set; }
        public string? IDSucursal { get; set; }
        public string Id { get; set; }
        public void OnGet(string id)
        {
            Id = id;
            //if (Id == null)
            //{
            //    return RedirectToAction("Index", "Roles");
            //}
            //else
            //{
            //    Id = id;
            //    ViewData["Id"] = Id;
            //}

            //return Page();
        }

        public void OnEdit(string id)
        {
            Id = id;
            //if (Id == null)
            //{
            //    return RedirectToAction("Index", "Roles");
            //}
            //else
            //{
            //    Id = id;
            //    ViewData["Id"] = Id;
            //}

            //return Page();
        }
    }
}
