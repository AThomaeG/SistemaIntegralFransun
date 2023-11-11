using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.NombreDelProyecto.Web.Pages.Usuarios
{
    [Authorize]
    public class AddModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
