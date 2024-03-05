using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.RefaccionesServ;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class RefaccionesServController : ControllerBase
    {
        readonly DapperContext _context;

        public RefaccionesServController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/RefaccionesServ/GetServicios")]
        [HttpGet]
        [HttpPost]
        public DataResult<RefaccionesServResponse[]> GetServicios(DateFilter filter)
        {
            RefaccionesServResponse[] acciones = null;
            DataResult<RefaccionesServResponse[]> response = null;

            try
            {
                acciones = _context.RefaccionesServ.GetRefaccionesServ(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RefaccionesServResponse[]>(exception);
            }

            return response;
        }

        [Route("api/RefaccionesServ/Save")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse Save(RefaccionesServRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesServ.Save(request);
        }
        
        [Route("api/RefaccionesServ/PDF")]
        [HttpGet]
        [HttpPost]
        public RefaccionesServResponse PDF(RefaccionesServRequest request)
        {
            return _context.RefaccionesServ.PDF(request);
        }

        [Route("api/RefaccionesServ/SetEstatus")]
        [HttpGet]
        [HttpPost]
        public RefaccionesServResponse SetEstatus(RefaccionesServRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.RefaccionesServ.SetEstatus(request);
        }

        [HttpGet]
        public string Approve(int? id)
        {
            RefaccionesServRequest request = new RefaccionesServRequest();
            request.Un_id     = 2;
            request.folio_cot = id;
            request.statusnew = 6;
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            _context.RefaccionesServ.SetEstatus(request);

            return $"La Cotización con Folio {id} fué Aprobada exitosamente.";
        }

        [HttpGet]
        public string Pause(int? id)
        {
            RefaccionesServRequest request = new RefaccionesServRequest();
            request.Un_id = 2;
            request.folio_cot = id;
            request.statusnew = 7;
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            _context.RefaccionesServ.SetEstatus(request);

            return $"La Cotización con Folio {id} fué puesta en Pausa exitosamente.";
        }
    }
}
