using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.ActividadesRefaccionesServ;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.RefaccionesServ;

    public class ActividadesRefaccionesServController : ControllerBase
    {
        readonly DapperContext _context;

        public ActividadesRefaccionesServController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/ActividadesRefaccionesServ/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<ActividadesRefaccionesServResponse[]> GetSearchItems(ActividadesRefaccionesServRequest request)
        {
            ActividadesRefaccionesServResponse[] acciones = null;
            DataResult<ActividadesRefaccionesServResponse[]> response = null;

            try
            {
                acciones = _context.ActividadesRefaccionesServ.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ActividadesRefaccionesServResponse[]>(exception);
            }

            return response;
        }

        [Route("api/ActividadesRefaccionesServ/Save")]
        [HttpGet]
        [HttpPost]
        public RefaccionesServActividades Save(ActividadesRefaccionesServSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.ActividadesRefaccionesServ.Save(request);
        }

        [Route("api/ActividadesRefaccionesServ/Delete")]
        [HttpGet]
        [HttpPost]
        public ActividadesRefaccionesServSave Delete(ActividadesRefaccionesServSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.ActividadesRefaccionesServ.Delete(request);
        }

        [Route("api/ActividadesRefaccionesServ/Accept")]
        [HttpGet]
        [HttpPost]
        public ActividadesRefaccionesServSave Accept(ActividadesRefaccionesServSave request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.ActividadesRefaccionesServ.Accept(request);
        }
    }
}
