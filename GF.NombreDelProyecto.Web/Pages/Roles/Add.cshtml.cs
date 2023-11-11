using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.NombreDelProyecto.Web.Pages.Roles
{
    [Authorize]
    public class AddModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
