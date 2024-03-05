using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.Cotizaciones;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class CotizacionesController : ControllerBase
    {
        readonly DapperContext _context;

        public CotizacionesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Cotizaciones/GetServicios")]
        [HttpGet]
        [HttpPost]
        public DataResult<CotizacionesResponse[]> GetServicios(DateFilter filter)
        {
            CotizacionesResponse[] acciones = null;
            DataResult<CotizacionesResponse[]> response = null;

            try
            {
                acciones = _context.Cotizaciones.GetCotizaciones(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<CotizacionesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Cotizaciones/Save")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse Save(CotizacionesRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Cotizaciones.Save(request);
        }
        
        [Route("api/Cotizaciones/PDF")]
        [HttpGet]
        [HttpPost]
        public CotizacionesResponse PDF(CotizacionesRequest request)
        {
            return _context.Cotizaciones.PDF(request);
        }

        [Route("api/Cotizaciones/SetEstatus")]
        [HttpGet]
        [HttpPost]
        public CotizacionesResponse SetEstatus(CotizacionesRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Cotizaciones.SetEstatus(request);
        }

        [HttpGet]
        public string Approve(int? id)
        {
            CotizacionesRequest request = new CotizacionesRequest();
            request.Un_id     = 2;
            request.folio_cot = id;
            request.statusnew = 6;
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            _context.Cotizaciones.SetEstatus(request);

            return $"La Cotización con Folio {id} fué Aprobada exitosamente.";
        }

        [HttpGet]
        public string Pause(int? id)
        {
            CotizacionesRequest request = new CotizacionesRequest();
            request.Un_id = 2;
            request.folio_cot = id;
            request.statusnew = 7;
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            _context.Cotizaciones.SetEstatus(request);

            return $"La Cotización con Folio {id} fué puesta en Pausa exitosamente.";
        }
    }
}
