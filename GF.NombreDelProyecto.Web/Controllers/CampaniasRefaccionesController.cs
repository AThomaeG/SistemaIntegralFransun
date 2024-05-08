using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.CampaniasRefacciones;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Campanias;

    public class CampaniasRefaccionesController : ControllerBase
    {
        readonly DapperContext _context;

        public CampaniasRefaccionesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/CampaniasRefacciones/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<CampaniasRefaccionesResponse[]> GetSearchItems(CampaniasRefaccionesRequest request)
        {
            CampaniasRefaccionesResponse[] acciones = null;
            DataResult<CampaniasRefaccionesResponse[]> response = null;

            try
            {
                acciones = _context.CampaniasRefacciones.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<CampaniasRefaccionesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/CampaniasRefacciones/Save")]
        [HttpGet]
        [HttpPost]
        public CampaniasActividades Save(CampaniasRefaccionesSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.CampaniasRefacciones.Save(request);
        }

        [Route("api/CampaniasRefacciones/Delete")]
        [HttpGet]
        [HttpPost]
        public CampaniasRefaccionesSave Delete(CampaniasRefaccionesSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.CampaniasRefacciones.Delete(request);
        }
    }
}
