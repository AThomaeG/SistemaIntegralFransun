using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.NombreDelProyecto.Web.Pages.Roles
{
    [Authorize]
    public class EditModel : PageModel
    {
        public string ? Id { get; set; }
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
    }
}
