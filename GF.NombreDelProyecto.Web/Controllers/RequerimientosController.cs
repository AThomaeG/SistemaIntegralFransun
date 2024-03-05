using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Requerimientos;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.Requerimientos;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class RequerimientosController : ControllerBase
    {
        readonly DapperContext _context;

        public RequerimientosController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Requerimientos/GetRequerimientos")]
        [HttpGet]
        [HttpPost]
        public DataResult<RequerimientosResponse[]> GetRequerimientos(DateFilter filter)
        {
            RequerimientosResponse[] acciones = null;
            DataResult<RequerimientosResponse[]> response = null;

            try
            {
                acciones = _context.Requerimientos.GetRequerimientos(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RequerimientosResponse[]>(exception);
            }

            return response;
        }

        
        [Route("api/Requerimientos/Save")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse Save(RequerimientosRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Requerimientos.Save(request);
        }
        
      /*  [Route("api/Requerimientos/PDF")]
        [HttpGet]
        [HttpPost]
        public RequerimientosResponse PDF(RequerimientosRequest request)
        {
            return _context.Requerimientos.PDF(request);
        }*/
        
    }
}
