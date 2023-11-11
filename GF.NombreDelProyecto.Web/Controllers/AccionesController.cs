using Microsoft.AspNetCore.Mvc;

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Acciones;
    using GF.NombreDelProyecto.Data.Models;

    [ApiController]
    public class AccionesController : ControllerBase
    {
        readonly DapperContext _context;

        public AccionesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Acciones/GetAcciones")]
        [HttpGet]
        public DataResult<AccionesResponse[]> GetAcciones()
        {
            AccionesResponse[] acciones = null;
            DataResult<AccionesResponse[]> response = null;

            try
            {
                acciones = _context.Acciones.GetAcciones();
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<AccionesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Acciones/GetAcciones")]
        [HttpPost]
        public DataResult<AccionesResponse> GetAccion([FromBody] int Id)
        {

            DataResult<AccionesResponse> response = null;
            AccionesResponse accion = null;
            try
            {
                accion = _context.Acciones.GetAccion(Id);
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<AccionesResponse>(exception);
            }

            return response;
        }

        [Route("api/Acciones/SaveAccion")]
        [HttpPost]
        public DataResult<Single<bool>> SaveAccion(AccionesRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Acciones.SaveAccion(request);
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
