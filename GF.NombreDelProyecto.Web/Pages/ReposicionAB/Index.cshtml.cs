using Azure;
using GF.NombreDelProyecto.Data.Models.ReposicionAB;
using GF.NombreDelProyecto.Data.Repositories;
using GF.SistemaIntegralFransun.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GF.NombreDelProyecto.Web.Pages.ReposicionAB
{
    [Authorize]
   
    public class IndexModel : PageModel
    {
       
        public List<ReposicionABResponse> Items { get; set; }

    
        public void OnGet()
        {
            
        }

    }



}
