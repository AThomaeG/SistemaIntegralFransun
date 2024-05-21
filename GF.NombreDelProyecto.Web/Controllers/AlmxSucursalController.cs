using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.AlmxSucursal;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.AlmxSucursal;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using GF.NombreDelProyecto.Data.Models.ReposicionAB;

    public class AlmxSucursalController : ControllerBase
    {
        readonly DapperContext _context;

        public AlmxSucursalController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/AlmxSucursal/GetAlmxSucursal")]
        [HttpGet]
        [HttpPost]
        public DataResult<AlmxSucursalResponse[]> GetAlmxSucursal(DateFilter filter)
        {
            AlmxSucursalResponse[] acciones = null;
            DataResult<AlmxSucursalResponse[]> response = null;

            try
            {
                acciones = _context.AlmxSucursal.GetAlmxSucursal(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<AlmxSucursalResponse[]>(exception);
            }

            return response;
        }

        [Route("api/AlmxSucursal/Save")]
        [HttpGet]
        [HttpPost]
        public AlmxSucursalRequest Save(AlmxSucursalRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.AlmxSucursal.Save(request);
        }

        [Route("api/AlmxSucursal/SetEstatus")]
        [HttpGet]
        [HttpPost]
        public AlmxSucursalResponse SetEstatus(AlmxSucursalRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.AlmxSucursal.SetEstatus(request);
        }
    }
}
