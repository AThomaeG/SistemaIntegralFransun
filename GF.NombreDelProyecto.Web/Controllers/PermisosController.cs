using Microsoft.AspNetCore.Mvc;

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Data.Models;

    [ApiController]
    public class PermisosController : ControllerBase
    {
        readonly DapperContext _context;

        public PermisosController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Permisos/GetPermisos")]
        [HttpGet]
        public DataResult<PermisosResponse[]> GetPermisos()
        {
            PermisosResponse[] acciones = null;
            DataResult<PermisosResponse[]> response = null;

            try
            {
                acciones = _context.Permisos.GetPermisos();
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PermisosResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Permisos/GetPermiso")]
        [HttpPost]
        public DataResult<PermisosResponse> GetPermiso([FromBody] int Id)
        {

            DataResult<PermisosResponse> response = null;
            PermisosResponse accion = null;
            try
            {
                accion = _context.Permisos.GetPermiso(Id);
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PermisosResponse>(exception);
            }

            return response;
        }

        [Route("api/Permisos/SavePermiso")]
        [HttpPost]
        public DataResult<Single<bool>> SavePermiso(PermisosRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Permisos.SavePermiso(request);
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
