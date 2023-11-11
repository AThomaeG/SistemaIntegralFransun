using Microsoft.AspNetCore.Mvc;

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Inicio;
    using GF.NombreDelProyecto.Data.Models;

    [ApiController]
    public class InicioController : ControllerBase
    {
        readonly DapperContext _context;

        public InicioController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Inicio/GetInicios")]
        [HttpGet]
        public DataResult<InicioResponse[]> GetInicios()
        {
            InicioResponse[] acciones = null;
            DataResult<InicioResponse[]> response = null;

            try
            {
                acciones = _context.Inicios.GetInicios();
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<InicioResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Inicio/GetInicio")]
        [HttpPost]
        public DataResult<InicioResponse> GetInicio([FromBody] int Id)
        {

            DataResult<InicioResponse> response = null;
            InicioResponse accion = null;
            try
            {
                accion = _context.Inicios.GetInicio(Id);
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<InicioResponse>(exception);
            }

            return response;
        }

        [Route("api/Inicio/SaveInicio")]
        [HttpPost]
        public DataResult<Single<bool>> SaveInicio(InicioRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Inicios.SaveInicio(request);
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
