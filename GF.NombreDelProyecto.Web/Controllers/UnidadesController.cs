using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;

    public class UnidadesController : ControllerBase
    {
        readonly DapperContext _context;

        public UnidadesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Unidades/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<UnidadesResponse[]> GetSearchItems(UnidadesRequest request)
        {
            UnidadesResponse[] acciones = null;
            DataResult<UnidadesResponse[]> response = null;

            try
            {
                acciones = _context.Unidades.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<UnidadesResponse[]>(exception);
            }

            return response;
        }
    }
}
