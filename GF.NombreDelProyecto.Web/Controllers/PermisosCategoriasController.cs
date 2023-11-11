using Microsoft.AspNetCore.Mvc;

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.PermisosCategorias;
    using GF.NombreDelProyecto.Data.Models;

    [ApiController]
    public class PermisosCategoriasController : ControllerBase
    {
        readonly DapperContext _context;

        public PermisosCategoriasController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/PermisosCategorias/GetPermisosCategorias")]
        [HttpGet]
        public DataResult<PermisosCategoriasResponse[]> GetPermisosCategorias()
        {
            PermisosCategoriasResponse[] acciones = null;
            DataResult<PermisosCategoriasResponse[]> response = null;

            try
            {
                acciones = _context.PermisosCategorias.GetPermisosCategorias();
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PermisosCategoriasResponse[]>(exception);
            }

            return response;
        }

        [Route("api/PermisosCategorias/GetPermisoCategoria")]
        [HttpPost]
        public DataResult<PermisosCategoriasResponse> GetPermisoCategoria([FromBody] int Id)
        {

            DataResult<PermisosCategoriasResponse> response = null;
            PermisosCategoriasResponse accion = null;
            try
            {
                accion = _context.PermisosCategorias.GetPermisoCategoria(Id);
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PermisosCategoriasResponse>(exception);
            }

            return response;
        }

        [Route("api/PermisosCategorias/SavePermisoCategoria")]
        [HttpPost]
        public DataResult<Single<bool>> SavePermisoCategoria(PermisosCategoriasRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.PermisosCategorias.SavePermisoCategoria(request);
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
