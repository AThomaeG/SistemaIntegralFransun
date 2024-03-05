using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.RefaccionesPed;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Pedidos;

    public class RefaccionesPedController : ControllerBase
    {
        readonly DapperContext _context;

        public RefaccionesPedController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/RefaccionesPed/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<RefaccionesPedResponse[]> GetSearchItems(RefaccionesPedRequest request)
        {
            RefaccionesPedResponse[] acciones = null;
            DataResult<RefaccionesPedResponse[]> response = null;

            try
            {
                acciones = _context.RefaccionesPed.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RefaccionesPedResponse[]>(exception);
            }

            return response;
        }

        [Route("api/RefaccionesPed/Save")]
        [HttpGet]
        [HttpPost]
        public PedidosRefacciones Save(RefaccionesPedSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesPed.Save(request);
        }

        [Route("api/RefaccionesPed/Delete")]
        [HttpGet]
        [HttpPost]
        public PedidosRefacciones Delete(RefaccionesPedSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesPed.Delete(request);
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
