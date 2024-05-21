using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Repositories
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Data.Models.Roles;
    using NombreDelProyecto.Data.Models.Usuarios;
    using Microsoft.Data.SqlClient;
    using Newtonsoft.Json;
    using RestSharp;
    using System.Data;
    using System.Net;
    using GF.TransferUtilities.Api;

    public class UsuariosRepository
    {
        readonly DapperContext _context;
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public UsuariosRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public UsuariosRepository()
        {
            repository = new ComunesRepository();
        }

        public UsuariosResponse[] GetUsuarios(int Id_Sistema)
        {
            UsuariosResponse[] usuarios = null;

            try
            {
                // Obtener usuarios desde DB_LUS a tráves de API
                UsuariosResponse[] DbCentral = null;
                DataResult<UsuariosResponse[]> ResultDbCentral = GetUsuariosBaseCentral(Id_Sistema);

                if (!ResultDbCentral.Success)
                {
                    var excepcion = new Exception("Ha ocurrido una anomalía al obtener los datos de la base central, favor de intentarlo de nuevo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                    throw excepcion;
                }
                else
                {
                    DbCentral = ResultDbCentral.Data;
                }

                // Obtener usuarios desde tabla interna
                string query = "SELECT * FROM [dbo].[V_Usrs]";
                UsuariosResponse[] DbInterna = _connection.Query<UsuariosResponse>(query).ToArray();

                // Agregar usuarios comunes
                usuarios = new UsuariosResponse[DbInterna.Length];
                int k = 0;
                for (int i = 0; i < DbCentral.Length; i++)
                {
                    for (int j = 0; j < DbInterna.Length; j++)
                    {
                        if (DbCentral[i].Usuario == DbInterna[j].Correo)
                        {
                            usuarios[k] = new UsuariosResponse
                            {
                                Id = DbInterna[j].Id,
                                Correo = DbInterna[j].Correo,
                                Nombre = DbCentral[i].Nombre,
                                Activo = DbInterna[j].Activo
                            };
                            k++;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return usuarios;
        }

        public DataResult<UsuariosResponse[]> GetUsuariosBaseCentral(int Id_Sistema)
        {
            DataResult<UsuariosResponse[]> response = new DataResult<UsuariosResponse[]>();

            try
            {
                // Llamada al API
                RestClient restClient = new RestClient("https://inntekweb.com:8916/api/Usuarios/GetUsuariosSistema/");
                restClient.Timeout = -1;
                RestRequest request = new RestRequest(Method.POST);
                IRestResponse result_api = restClient.Execute(request.AddJsonBody(Id_Sistema));

                if (result_api.StatusCode == HttpStatusCode.OK)
                {
                    response = JsonConvert.DeserializeObject<DataResult<UsuariosResponse[]>>(result_api.Content);
                    if (!response.Success)
                    {
                        var excepcion = new Exception("La información de los usuarios no ha sido encontrada, favor de intentarlo de nuevo.");
                        excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                        throw excepcion;
                    }
                }
                else
                {
                    var excepcion = new Exception("Ha ocurrido una anomalía al obtener los datos de la base central, favor de intentarlo de nuevo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                    throw excepcion;
                }

            }
            catch (Exception ex)
            {
                var excepcion = new Exception("Ha ocurrido una anomalía al obtener los datos de la base central, favor de intentarlo de nuevo.");
                excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                throw excepcion;
            }

            return response;
        }

        public UsuariosResponse[] GetUsuariosActivo()
        {
            UsuariosResponse[] usuarios = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Usrs] WHERE Activo = 1";
                usuarios = _connection.Query<UsuariosResponse>(query).ToArray();
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                _connection?.Dispose();
            }

            return usuarios;
        }

        public UsuariosResponse[] GetNuevosUsuarios(int Id_Sistema)
        {
            UsuariosResponse[]? usuarios = null;
            DataResult<UsuariosResponse[]> usuarios_result = null;

            try
            {
                // Obtener usuarios desde DB_LUS a tráves de API
                UsuariosResponse[] DbCentral = null;
                DataResult<UsuariosResponse[]> ResultDbCentral = GetUsuariosBaseCentral(Id_Sistema);

                if (!ResultDbCentral.Success)
                {
                    var excepcion = new Exception("Ha ocurrido una anomalía al obtener los datos de la base central, favor de intentarlo de nuevo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                    throw excepcion;
                }
                else
                {
                    usuarios = ResultDbCentral.Data;
                }
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return usuarios;
        }

        public UsuariosResponse GetUsuario(int Id, int Id_Sistema)
        {
            UsuariosResponse usuario = null;

            try
            {
                // Obtener usuarios desde DB_LUS a tráves de API
                UsuariosResponse[] DbCentral = null;
                DataResult<UsuariosResponse[]> ResultDbCentral = GetUsuariosBaseCentral(Id_Sistema);

                if (!ResultDbCentral.Success)
                {
                    var excepcion = new Exception("Ha ocurrido una anomalía al obtener los datos de la base central, favor de intentarlo de nuevo.");
                    excepcion.TryAddInfo(ParameterTypes.Title, "Atención.");
                    throw excepcion;
                }
                else
                {
                    DbCentral = ResultDbCentral.Data;
                }

                string query = "SELECT * FROM [dbo].[V_Usrs] WHERE Id = " + Id;
                usuario = _connection.Query<UsuariosResponse>(query).FirstOrDefault();
                usuario.RolesYPermisos = GetRolesYPermisos(usuario.Correo);

                for (int i = 0; i < DbCentral.Length; i++)
                {
                    if (DbCentral[i].Usuario == usuario.Correo)
                    {
                        usuario.Nombre = DbCentral[i].Nombre;
                    }
                }
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return usuario;
        }

        private CategoriasYPermisosResponse[] GetRolesYPermisos(string usuario)
        {
            CategoriasYPermisosResponse[] rolesypermisos = null;
            PermisosResponse[] permisos = null;
            string query_permisos = "";

            try
            {
                string query_usuario = "SELECT B.Id, B.Nombre, A.UsrsId, A.Log_Activo FROM T_Usrs_Orls AS A INNER JOIN TC_Orls AS B ON A.OrlsId = B.Id WHERE UsrsId = '" + usuario + "' AND A.Log_Activo = 1";
                rolesypermisos = _connection.Query<CategoriasYPermisosResponse>(query_usuario).ToArray();

                for (int i = 0; i < rolesypermisos.Length; i++)
                {
                    query_permisos = "SELECT * FROM T_Orls_Eprm AS A INNER JOIN TC_Eprm AS B ON A.EprmId = B.Id WHERE OrlsId = " + rolesypermisos[i].Id + " AND A.Log_Activo = 1";
                    permisos = _connection.Query<PermisosResponse>(query_permisos).ToArray();

                    rolesypermisos[i].Permisos = permisos;
                }
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return rolesypermisos;
        }

        public CategoriasYPermisosResponse[] GetRolesDisponibles(string Id)
        {
            CategoriasYPermisosResponse[] roles = null;
            PermisosResponse[] permisos = null;

            try
            {
                string query_roles = "SELECT * FROM [dbo].[TC_Orls] WHERE Log_Activo = 1";
                roles = _connection.Query<CategoriasYPermisosResponse>(query_roles).ToArray();

                for (int i = 0; i < roles.Length; i++)
                {
                    string query_permisos = "SELECT B.Id, B.Nombre, B.Descripcion FROM [dbo].[T_Orls_Eprm] AS A INNER JOIN [dbo].[TC_Eprm] AS B ON A.EprmId = B.Id WHERE OrlsId = " + roles[i].Id + " AND A.Log_Activo = 1";
                    permisos = _connection.Query<PermisosResponse>(query_permisos).ToArray();

                    roles[i].Permisos = permisos;
                }

            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return roles;
        }

        public ResultadoResponse SaveUsuario(UsuariosRequest request)
        {
            ResultadoResponse resultado = null;

            try
            {
                string query = "SP_O_Usrs";
                var query_values = new
                {
                    @Id = request.Id,
                    @Correo = request.Usuario,
                    @Id_Inicio = request.Id_Inicio,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    @Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

                //string insert = "EXEC [dbo].[SP_O_Usrs] " + request.Id + ", '" + request.Usuario + "', " + request.Id_Inicio + ", '" + request.Log_Accion + "', '" + request.Log_Quien + "', '" + Log_Donde + "' ";
                //repository.Insert(_connection, insert, request.Log_Quien, Log_Donde);
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

        public ResultadoResponse SaveRolUsuario(RolUsuarioRequest request)
        {
            ResultadoResponse resultado = null;

            try
            {
                string query = "Sp_O_Usrs_Orls";
                var query_values = new
                {
                    @Id_Rol = request.Id,
                    @Id_Usuario = request.Id_Usuario,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    @Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

                //string insert = "EXEC [dbo].[Sp_O_Usrs_Orls] " + request.Id + ", '" + request.Id_Usuario + "', '" + request.Log_Accion + "', '" + request.Log_Quien + "', '" + Log_Donde + "' ";
                //repository.Insert(_connection, insert, request.Log_Quien, Log_Donde);

            }
            catch (Exception exception)
            {
                //repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

    }
}
