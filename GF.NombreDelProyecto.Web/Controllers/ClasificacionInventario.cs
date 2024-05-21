using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.ClasificacionInventario;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.ClasificacionInventario;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    //using GF.NombreDelProyecto.Data.Models.ReposicionAB;

    public class ClasificacionInventarioController : ControllerBase
    {
        readonly DapperContext _context;

        public ClasificacionInventarioController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/ClasificacionInventario/GetClasificacionInventario")]
        [HttpGet]
        [HttpPost]
        public DataResult<ClasificacionInventarioResponse[]> GetClasificacionInventario(DateFilter filter)
        {
        ClasificacionInventarioResponse[] acciones = null;
            DataResult<ClasificacionInventarioResponse[]> response = null;

            try
            {
                acciones = _context.ClasificacionInventario.GetClasificacionInventario(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ClasificacionInventarioResponse[]>(exception);
            }

            return response;
        }

        [Route("api/ClasificacionInventario/Save")]
        [HttpGet]
        [HttpPost]
        public ClasificacionInventarioRequest Save(ClasificacionInventarioRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.ClasificacionInventario.Save(request);
        }

        [Route("api/ClasificacionInventario/SetEstatus")]
        [HttpGet]
        [HttpPost]
        public ClasificacionInventarioResponse SetEstatus(ClasificacionInventarioRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.ClasificacionInventario.SetEstatus(request);
        }
    }
}
