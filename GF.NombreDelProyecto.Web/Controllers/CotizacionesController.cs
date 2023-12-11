using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;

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
            return _context.Cotizaciones.Save(request);
        }
    }
}
