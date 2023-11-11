using Microsoft.AspNetCore.Mvc;

namespace GF.CalculoDeComisiones.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Roles;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Acciones;

    [ApiController]
    public class RolesController : ControllerBase
    {
        readonly DapperContext _context;

        public RolesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Roles/GetRoles")]
        [HttpGet]
        public DataResult<RolesResponse[]> GetRoles()
        {
            RolesResponse[] acciones = null;
            DataResult<RolesResponse[]> response = null;

            try
            {
                acciones = _context.Roles.GetRoles();
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RolesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Roles/GetAcciones")]
        [HttpGet]
        public DataResult<AccionesResponse[]> GetAcciones([FromBody] int Id)
        {
            AccionesResponse[] acciones = null;
            DataResult<AccionesResponse[]> response = null;

            try
            {
                acciones = _context.Roles.GetAcciones(Id);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<AccionesResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Roles/GetCategoriasYPermisos")]
        [HttpGet]
        public DataResult<CategoriasYPermisosResponse[]> GetCategoriasYPermisos()
        {
            CategoriasYPermisosResponse[] categoriasYPermisos = null;
            DataResult<CategoriasYPermisosResponse[]> response = null;

            try
            {
                categoriasYPermisos = _context.Roles.GetCategoriasYPermisos();
                response = DataResultHelper.Done(categoriasYPermisos);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<CategoriasYPermisosResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Roles/GetRolesPermisosAcciones")]
        [HttpPost]
        public DataResult<RolesYPermisosResponse> GetRolesPermisosAcciones([FromBody] int Id)
        {
            RolesYPermisosResponse rolpermisosacciones = null;
            DataResult<RolesYPermisosResponse> response = null;

            try
            {
                rolpermisosacciones = _context.Roles.GetRolesPermisosAcciones(Id);
                response = DataResultHelper.Done(rolpermisosacciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RolesYPermisosResponse>(exception);
            }

            return response;
        }

        /*
        [Route("api/Roles/GetRol")]
        [HttpPost]
        public DataResult<AccionesResponse> GetRol([FromBody] int Id)
        {

            DataResult<AccionesResponse> response = null;
            AccionesResponse accion = null;
            try
            {
                accion = _context.Acciones.GetRol(Id);
                response = DataResultHelper.Done(accion);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<AccionesResponse>(exception);
            }

            return response;
        }
        */
        [Route("api/Roles/SaveRol")]
        [HttpPost]
        public DataResult<Single<bool>> SaveRol(RolesYPermisosRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Roles.SaveRol(request);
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

        [Route("api/Roles/DeleteRol")]
        [HttpPost]
        public DataResult<Single<bool>> DeleteRol(RolesRequest request)
        {

            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;
            try
            {
                Resultado = _context.Roles.DeleteRol(request);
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
