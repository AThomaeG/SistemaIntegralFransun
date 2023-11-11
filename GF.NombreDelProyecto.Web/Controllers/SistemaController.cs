using Microsoft.AspNetCore.Mvc;

namespace GF.CalculoDeComisiones.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Sistema;
    using GF.NombreDelProyecto.Data.Models;

    [ApiController]
    public class SistemaController : ControllerBase
    {
        readonly DapperContext _context;

        public SistemaController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Sistema/GetSistema")]
        [HttpGet]
        public DataResult<SistemaRequest> GetSistema()
        {

            DataResult<SistemaRequest> response = null;
            SistemaRequest accion = null;
            try
            {
                accion = _context.Sistema.GetSistema();
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<SistemaRequest>(exception);
            }

            return response;
        }

        [Route("api/Sistema/SaveSistema")]
        [HttpPost]
        public DataResult<Single<bool>> SavePermiso(SistemaRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Sistema.SaveSistema(request);
                if (Resultado.Resultado == 1)
                {
                    response = DataResultHelper.DoneValue(true);
                }
                else
                {
                    var excepcion = new Exception(Resultado.Mensaje);
                    excepcion.TryAddInfo(ParameterTypes.Title, "Anomalía detectada.");
                    throw excepcion;
                }
            }
            catch (Exception exception)
            {
                response = DataResultHelper.FailValue<bool>(exception);
            }

            return response;
        }
    }
}
