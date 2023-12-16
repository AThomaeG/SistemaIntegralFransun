using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Actividades;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class ActividadesController : ControllerBase
    {
        readonly DapperContext _context;

        public ActividadesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Actividades/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<ActividadesResponse[]> GetSearchItems(ActividadesRequest request)
        {
            ActividadesResponse[] acciones = null;
            DataResult<ActividadesResponse[]> response = null;

            try
            {
                acciones = _context.Actividades.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ActividadesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Actividades/Save")]
        [HttpGet]
        [HttpPost]
        public CotizacionesActividades Save(ActividadesSave request)
        {
            return _context.Actividades.Save(request);
        }

        [Route("api/Actividades/Delete")]
        [HttpGet]
        [HttpPost]
        public ActividadesSave Delete(ActividadesSave request)
        {
            return _context.Actividades.Delete(request);
        }

        [Route("api/Actividades/Accept")]
        [HttpGet]
        [HttpPost]
        public ActividadesSave Accept(ActividadesSave request)
        {
            return _context.Actividades.Accept(request);
        }
    }
}
