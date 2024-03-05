using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.RefaccionesReq;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Requerimientos;

    public class RefaccionesReqController : ControllerBase
    {
        readonly DapperContext _context;

        public RefaccionesReqController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/RefaccionesReq/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<RefaccionesReqResponse[]> GetSearchItems(RefaccionesReqRequest request)
        {
            RefaccionesReqResponse[] acciones = null;
            DataResult<RefaccionesReqResponse[]> response = null;

            try
            {
                acciones = _context.RefaccionesReq.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RefaccionesReqResponse[]>(exception);
            }

            return response;
        }

        [Route("api/RefaccionesReq/Save")]
        [HttpGet]
        [HttpPost]
        public RequerimientosRefacciones Save(RefaccionesReqSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesReq.Save(request);
        }

        [Route("api/RefaccionesReq/Delete")]
        [HttpGet]
        [HttpPost]
        public RequerimientosRefacciones Delete(RefaccionesReqSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesReq.Delete(request);
        }

       /* [Route("api/Refacciones/Accept")]
        [HttpGet]
        [HttpPost]
        public RefaccionesSave Accept(RefaccionesSave request)
        {
            return _context.Refacciones.Accept(request);
        }*/
    }
}
