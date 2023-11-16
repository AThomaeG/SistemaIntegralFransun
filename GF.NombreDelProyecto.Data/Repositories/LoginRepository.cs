using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using GF.NombreDelProyecto.Data.Models.Sistema;
using GF.NombreDelProyecto.Data.Models.Login;
using Newtonsoft.Json;
using RestSharp;
using System.Data;
using System.Net;

namespace GF.NombreDelProyecto.Data.Repositories
{
    using GF.TransferUtilities.Api;
    using Microsoft.Data.SqlClient;

    public class LoginRepository
    {
        string Log_Donde = Dns.GetHostName();
        //private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public LoginRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public UsuarioResponse Login(string Token, bool AccesoApi)
        {

            Token = Token.Trim();
            if (string.IsNullOrEmpty(Token) || string.IsNullOrWhiteSpace(Token))
            {
                var exception = new Exception("La información no ha sido recibida correctamente, favor de intentarlo de nuevo.");
                exception.TryAddInfo(ParameterTypes.Title, "Información vacía");
                throw exception;
            }

            UsuarioResponse usuario = null;
            //DataResult<LoginResponse> response = new DataResult<LoginResponse>();
            DataResult<LoginResponse> response = new DataResult<LoginResponse>();
            try
            {
                // Valida estatus del portal
                string query_estatusportal = "SELECT * FROM [dbo].[T_Ocnf]";
                SistemaRequest sistema = _connection.QueryFirstOrDefault<SistemaRequest>(query_estatusportal);
                if (sistema == null)
                {
                    var excepcion = new Exception("No ha sido posible establecer comunicación con las configuraciones del sistema, favor de contactar al administrador.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                    throw excepcion;
                }

                if (!sistema.Sistema_Activo)
                {
                    var excepcion = new Exception("El sistema no esta activo por el momento, favor de intentarlo más tarde.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                    throw excepcion;
                }

                if (AccesoApi)
                {
                    if (string.IsNullOrEmpty(sistema.Url_AccesosApi) || string.IsNullOrWhiteSpace(sistema.Url_AccesosApi))
                    {
                        var excepcion = new Exception("El sistema no cuenta con la URL de acceso, favor de notificarlo con el administrador.");
                        excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                        throw excepcion;
                    }

                    // Llamada al API
                    string data = Token;
                    var url = sistema.Url_AccesosApi;
                    RestClient restClient = new RestClient(url);
                    restClient.Timeout = -1;
                    RestRequest request = new RestRequest(Method.POST);
                    
                    IRestResponse result_api = restClient.Execute(request.AddJsonBody(data));

                    if (result_api.StatusCode == HttpStatusCode.OK)
                    {
                        response = JsonConvert.DeserializeObject<DataResult<LoginResponse>>(result_api.Content);
                        if (!response.Success)
                        {
                            var excepcion = new Exception("La información del usuario no ha sido encontrada, favor de intentarlo de nuevo.");
                            excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                            throw excepcion;
                        }
                    }
                    else
                    {
                        var excepcion = new Exception("Ha ocurrido una anomalía al obtener la información, favor de intentarlo de nuevo.");
                        excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                        throw excepcion;
                    }
                }
                else
                {
                    // Obtiene información del usuario
                    string query = "SELECT * FROM [DB_LUS].[dbo].[V_UsuariosSesiones] WHERE Token = '" + Token + "'";
                    LoginResponse Iusuario = _connection.QueryFirstOrDefault<LoginResponse>(query);
                    if (response == null)
                    {
                        var excepcion = new Exception("La información del usuario no ha sido encontrada, favor de intentarlo de nuevo.");
                        excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                        throw excepcion;
                    }
                    response = DataResultHelper.Done(Iusuario);
                }

                // Revisa estatus del usuario en el sistema
                // La variable RESPONSE en su propiedad data no conetiene la informacion que requiere para hacer el query.
                // esta info se debe encontrar en otro lado.

                // MOdificacion EDUARDO MENDEZ. 16/11/2023 12:39
                // Esta vista no existe en la base de datos ([DB_LUS].[dbo].[V_UsuariosSesiones])
                const string query_lalo = "SELECT [UserId] FROM [DB_LUS].[dbo].[vw_GF_Sesiones] WHERE Code = @token";
                int userId = _connection.ExecuteScalar<int>(query_lalo, new { token = Token });

                const string query_user_lalo = "SELECT [Cuenta_Correo] FROM [DB_LUS].[dbo].[T_Usuarios] WHERE [Id_Usuario] = @id";
                string cuentaCorreo = _connection.ExecuteScalar<string>(query_user_lalo, new { id = userId });
                // FIN

                string query_estatususuario = "SELECT * FROM [dbo].[T_Usrs] WHERE Correo_Usuario = @email";
                Usuario estatususuario = _connection.QueryFirstOrDefault<Usuario>(query_estatususuario, new { email = cuentaCorreo });

                if (estatususuario == null)
                {
                    var excepcion = new Exception("La información del usuario no ha sido encontrada dentro del sistema, favor de intentarlo de nuevo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                    throw excepcion;
                }

                if (!estatususuario.Activo_Usuario)
                {
                    var excepcion = new Exception("El usuario esta inactivo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Error al iniciar sesión.");
                    throw excepcion;
                }

                // Si por alguna razón el usuario no puede ingresar al sistema, hay que cancelar el token (despues)
                // 
                // 
                // 
                // 

                // Obtiene un listado de los permisos a los que el usuario tiene acceso
                string query_listapermisos = "EXEC [dbo].[SP_EprmUsr1] '" + response.Data.Cuenta_Correo + "' ";
                PermisoItem[] permisos = _connection.Query<PermisoItem>(query_listapermisos).ToArray();

                // Obtiene un listado de las categorias a las que el usuario tiene acceso
                string query_listacategorias = "EXEC [dbo].[SP_EprmActg] '" + response.Data.Cuenta_Correo + "' ";
                CategoriasResponse[] categorias = _connection.Query<CategoriasResponse>(query_listacategorias).ToArray();

                // Obtiene un listado de las acciones que tiene permitido realizar el usuario
                string query_listaacciones = "EXEC [dbo].[Sp_OrlsEprmAccn] '" + response.Data.Cuenta_Correo + "' ";
                PermisosAcciones[] acciones = _connection.Query<PermisosAcciones>(query_listaacciones).ToArray();

                usuario = new UsuarioResponse()
                {
                    Id = response.Data.Id_Usuario,
                    Nombres = response.Data.Nombre,
                    Apellidos = response.Data.Ap_Paterno + ' ' + response.Data.Ap_Materno,
                    Email = response.Data.Cuenta_Correo,
                    Nombre_Inicio = "",
                    Permisos = permisos,
                    Categorias = categorias,
                    PermisosAcciones = acciones
                };

            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection.Dispose();
            }

            return usuario;
        }
    }
}
