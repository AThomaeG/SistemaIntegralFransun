using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Campanias;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.Campanias;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class CampaniasController : ControllerBase
    {
        readonly DapperContext _context;

        public CampaniasController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Campanias/GetCampanias")]
        [HttpGet]
        [HttpPost]
        public DataResult<CampaniasResponse[]> GetCampanias(DateFilter filter)
        {
            CampaniasResponse[] acciones = null;
            DataResult<CampaniasResponse[]> response = null;

            try
            {
                acciones = _context.Campanias.GetCampanias(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<CampaniasResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Campanias/Save")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse Save(CampaniasRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Campanias.Save(request);
        }

        [Route("api/Campanias/SetEstatus")]
        [HttpGet]
        [HttpPost]
        public CampaniasResponse SetEstatus(CampaniasRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Campanias.SetEstatus(request);
        }
    }
}
