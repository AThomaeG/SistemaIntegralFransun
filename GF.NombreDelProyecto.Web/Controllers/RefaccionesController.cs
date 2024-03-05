using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Refacciones;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class RefaccionesController : ControllerBase
    {
        readonly DapperContext _context;

        public RefaccionesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Refacciones/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<RefaccionesResponse[]> GetSearchItems(RefaccionesRequest request)
        {
            RefaccionesResponse[] acciones = null;
            DataResult<RefaccionesResponse[]> response = null;

            try
            {
                acciones = _context.Refacciones.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RefaccionesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Refacciones/Save")]
        [HttpGet]
        [HttpPost]
        public CotizacionesRefacciones Save(RefaccionesSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Refacciones.Save(request);
        }

        [Route("api/Refacciones/Delete")]
        [HttpGet]
        [HttpPost]
        public RefaccionesSave Delete(RefaccionesSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Refacciones.Delete(request);
        }

        [Route("api/Refacciones/Accept")]
        [HttpGet]
        [HttpPost]
        public RefaccionesSave Accept(RefaccionesSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Refacciones.Accept(request);
        }
    }
}
