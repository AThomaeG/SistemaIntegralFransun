using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.ReposicionAB;
    using Microsoft.AspNetCore.Mvc.Rendering;

    public class ReposicionABController : ControllerBase
    {
        readonly DapperContext _context;

        public ReposicionABController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/ReposicionAB/GetReposicionAB")]
        [HttpGet]
        [HttpPost]
        public DataResult<ReposicionABResponse[]> GetReposicionAB(ReposicionABRequest request)
        {
            ReposicionABResponse[] acciones = null;
            DataResult<ReposicionABResponse[]> response = null;

            try
            {
                acciones = _context.ReposicionAB.GetReposicionAB(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ReposicionABResponse[]>(exception);
            }

            return response;
        }

        [Route("api/ReposicionAB/ActCalculoAB")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse ActCalculoAB()
        {
            return _context.ReposicionAB.ActCalculoAB();
        }

        [Route("api/ReposicionAB/UpdatePorPedir")]
        [HttpGet]
        [HttpPost]
        public ReposicionABResponse UpdatePorPedir(ReposicionABRequest request)
        {
            ReposicionABResponse response = null;

            try
            {
                response = _context.ReposicionAB.UpdatePorPedir(request);
            }
            catch (Exception exception)
            {
            }

            return response;
        }

        [Route("api/ReposicionAB/ReporteDisponible")]
        [HttpGet]
        [HttpPost]
        public ReposicionABRepDisponible[] ReporteDisponible()
        {
            return _context.ReposicionAB.ReporteDisponible();
        }
    }
}
