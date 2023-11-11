using Microsoft.AspNetCore.Mvc;

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Usuarios;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Roles;
    using GF.NombreDelProyecto.Data.Models.Sistema;

    public class UsuariosController : Controller
    {
        readonly DapperContext _context;

        public UsuariosController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Usuarios/GetUsuarios")]
        [HttpGet]
        public DataResult<UsuariosResponse[]> GetUsuarios()
        {
            UsuariosResponse[] acciones = null;
            DataResult<UsuariosResponse[]> response = null;

            try
            {
                //Obtener Id del sistema
                SistemaRequest sistema = _context.Sistema.GetSistema();

                acciones = _context.Usuarios.GetUsuarios(sistema.Id_Sistema);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<UsuariosResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Usuarios/GetUsuario")]
        [HttpPost]
        public DataResult<UsuariosResponse> GetUsuario([FromBody] int Id)
        {

            DataResult<UsuariosResponse> response = null;
            UsuariosResponse usuario = null;
            try
            {
                // Obtener Id del sistema
                SistemaRequest sistema = _context.Sistema.GetSistema();

                usuario = _context.Usuarios.GetUsuario(Id, sistema.Id_Sistema);
                response = DataResultHelper.Done(usuario);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<UsuariosResponse>(exception);
            }

            return response;
        }

        [Route("api/Usuarios/GetRolesDisponibles")]
        [HttpPost]
        public DataResult<CategoriasYPermisosResponse[]> GetRolesDisponibles([FromBody] string Id)
        {

            DataResult<CategoriasYPermisosResponse[]> response = null;
            CategoriasYPermisosResponse[] usuario = null;
            try
            {
                usuario = _context.Usuarios.GetRolesDisponibles(Id);
                response = DataResultHelper.Done(usuario);
            }
            catch (Exception exception)
            {
                //repository2.Exception(exception);
                response = DataResultHelper.Fail<CategoriasYPermisosResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Usuarios/GetNuevosUsuarios")]
        [HttpGet]
        public DataResult<UsuariosResponse[]> GetNuevosUsuarios()
        {

            DataResult<UsuariosResponse[]> response = null;
            UsuariosResponse[] usuario_nuevos = null;
            UsuariosResponse[] usuarios = null;
            SistemaRequest sistema = null;
            int index = 0;

            try
            {
                sistema = _context.Sistema.GetSistema();
                usuarios = _context.Usuarios.GetNuevosUsuarios(sistema.Id_Sistema);

                response = DataResultHelper.Done(usuarios);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<UsuariosResponse[]>(exception);
            }

            return response;
        }

        [Route("api/Usuarios/SaveUsuario")]
        [HttpPost]
        public DataResult<Single<bool>> SaveUsuario([FromBody] UsuariosRequest request)
        {
            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;

            try
            {
                Resultado = _context.Usuarios.SaveUsuario(request);
                if (Resultado.Resultado == 1)
                {
                    response = DataResultHelper.DoneValue(true);
                }
                else
                {
                    var exception = new Exception(Resultado.Mensaje);
                    exception.TryAddInfo(ParameterTypes.Title, "Anomalía detectada.");
                    response = DataResultHelper.FailValue<bool>(exception);
                    throw exception;
                }
            }
            catch (Exception exception)
            {
                response = DataResultHelper.FailValue<bool>(exception);
            }

            return response;
        }

        [Route("api/Usuarios/SaveRolUsuario")]
        [HttpPost]
        public DataResult<Single<bool>> SaveRolUsuario([FromBody] RolUsuarioRequest request)
        {
            DataResult<Single<bool>> response = null;
            ResultadoResponse Resultado = null;

            try
            {
                Resultado = _context.Usuarios.SaveRolUsuario(request);
                if (Resultado.Resultado == 1)
                {
                    response = DataResultHelper.DoneValue(true);
                }
                else
                {
                    var exception = new Exception(Resultado.Mensaje);
                    exception.TryAddInfo(ParameterTypes.Title, "Anomalía detectada.");
                    response = DataResultHelper.FailValue<bool>(exception);
                    throw exception;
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
