using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Repositories
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Models.Roles;
    using NombreDelProyecto.Data.Models.Acciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Data.Models.PermisosCategorias;

    public class RolesRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public RolesRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public RolesRepository()
        {
            repository = new ComunesRepository();
        }

        #region Obtiene información

        public RolesResponse[] GetRoles()
        {
            RolesResponse[] roles = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Orls]";
                roles = _connection.Query<RolesResponse>(query).ToArray();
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

        public AccionesResponse[] GetAcciones(int Id)
        {
            AccionesResponse[] acciones = null;

            try
            {
                string query = "SELECT A.Id_Accion AS Id, Id_Orls_Eprm AS Id_RolPermiso, B.Nombre_Accion AS Nombre, A.Log_Activo FROM[dbo].[T_Orls_Eprm_Accn] AS A INNER JOIN[dbo].[TC_Accn] AS B ON A.Id_Accion = B.Id_Accion WHERE Id_Orls_Eprm = " + Id + " AND A.Log_Activo = 1 AND B.Log_Activo = 1";
                acciones = _connection.Query<AccionesResponse>(query).ToArray();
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

            return acciones;
        }

        public CategoriasYPermisosResponse[] GetCategoriasYPermisos()
        {
            CategoriasYPermisosResponse[] roles = null;
            int index = 0;

            try
            {
                // Se obtienen categorias
                string query_categorias = "SELECT * FROM [dbo].[V_EprmActg]";
                PermisosCategoriasResponse[] categorias = _connection.Query<PermisosCategoriasResponse>(query_categorias).ToArray();

                // Se obtienen permisos
                string query_permisos = "SELECT * FROM [dbo].[V_Eprm]";
                PermisosResponse[] permisos = _connection.Query<PermisosResponse>(query_permisos).ToArray();

                roles = new CategoriasYPermisosResponse[categorias.Length];
                foreach (var categoria in categorias)
                {
                    PermisosResponse[] permiso = permisos.AsQueryable().Where(a => a.Id_PermisoCategoria == categoria.Id).ToArray();
                    roles[index] = new CategoriasYPermisosResponse
                    {
                        Id = categoria.Id,
                        Nombre = categoria.Nombre,
                        //Permisos = permisos.AsQueryable().Where(a => a.Id == categoria.Id),
                        Permisos = permiso,
                        Log_Activo = true
                    };

                    index++;
                }
                /*
                var sql = "SELECT a.Id, a.Nombre, b.Id, B.Nombre, b.Descripcion, b.Controlador FROM [dbo].[TC_EprmActg] AS a INNER JOIN [dbo].[TC_Eprm] AS b ON a.Id = b.EprmActgId WHERE a.Log_Activo = 1 AND b.Log_Activo = 1";
                products = _connection.Query<CategoriasYPermisosResponse, PermisosResponse, CategoriasYPermisosResponse>(sql,
                (categoria, permiso) => {

                    if (categoria.Permisos == null)
                    {
                        categoria.Permisos = new List<PermisosResponse>();
                    }
                    categoria.Permisos.Add(permiso);
                    return categoria;
                })

                roles = products.ToArray();
                */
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

        public RolesYPermisosResponse GetRolesPermisosAcciones(int Id)
        {
            RolesYPermisosResponse rolpermisosacciones = null;

            try
            {
                // Obtiene la información del rol
                string query_rol = "SELECT * FROM [dbo].[TC_Orls] WHERE Id = " + Id + " AND Log_Activo = 1";
                RolesResponse rol = _connection.Query<RolesResponse>(query_rol).FirstOrDefault();

                // Obtiene la información del permisos asingados al rol
                string query_rolpermisos = "SELECT C.Id AS 'Id_Permiso', A.Id AS 'Id_PermisoAccion', C.Nombre, C.Controlador, A.Log_Activo FROM[dbo].[T_Orls_Eprm] AS A INNER JOIN[dbo].[TC_Orls] AS B ON A.OrlsId = B.Id INNER JOIN[dbo].[TC_Eprm] AS C ON A.EprmId = C.Id WHERE OrlsId = " + Id + " AND A.Log_Activo = 1";
                PermisosAcionesRequest[] rolpermisos = _connection.Query<PermisosAcionesRequest>(query_rolpermisos).ToArray();

                for (int i = 0; i < rolpermisos.Length; i++)
                {

                    int Id_RolPermiso = rolpermisos[i].Id_PermisoAccion;

                    // Obtiene la información de las acciones de los permisos aplicados al rol
                    string query_permisosacciones = "SELECT A.Id_Accion AS 'Id', A.Id_Orls_Eprm AS 'Id_RolPermiso', B.Nombre_Accion AS 'Nombre', B.Descripcion_Accion AS 'Descripcion', B.Elemento_Accion AS 'Elemento', A.Log_Activo FROM [dbo].[T_Orls_Eprm_Accn] AS A INNER JOIN[dbo].[TC_Accn] AS B ON A.Id_Accion = B.Id_Accion WHERE A.Id_Orls_Eprm = " + Id_RolPermiso + " AND A.Log_Activo = 1";
                    AccionesResponse[] permisosacciones = _connection.Query<AccionesResponse>(query_permisosacciones).ToArray();

                    rolpermisos[i].Acciones = permisosacciones;

                }

                rolpermisosacciones = new RolesYPermisosResponse();
                rolpermisosacciones.Id = rol.Id;
                rolpermisosacciones.Nombre = rol.Nombre;
                rolpermisosacciones.Id_Permiso = rolpermisos;
                rolpermisosacciones.Log_Activo = true;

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

            return rolpermisosacciones;
        }

        #endregion

        #region Guarda información
        public ResultadoResponse SaveRol(RolesYPermisosRequest request)
        {
            ResultadoResponse resultado = null;
            Boolean RolPermiso = true;

            try
            {

                string query = "Sp_O_Orls";
                var query_values = new
                {
                    @Id_Rol = request.Id,
                    @Nombre_Rol = request.Nombre,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

                //context.TL_SP.Add(Registro_SP(request));
                //context.SaveChanges();

                int Id_Rol = Int32.Parse(resultado.Mensaje);
                if (resultado.Resultado == 1)
                {
                    if (request.Id_Permiso != null)
                    {
                        for (int i = 0; i < request.Id_Permiso.Length; i++)
                        {
                            ResultadoResponse resultado2 = SaveRolesPermisos(Id_Rol, request.Id_Permiso[i].Id_Permiso, request.Log_Accion, request.Log_Quien, Log_Donde);
                            int Id_RolPermiso = Int32.Parse(resultado2.Mensaje);
                            if (request.Id_Permiso[i].Acciones.Length != 0)
                            {
                                for (int j = 0; j < request.Id_Permiso[i].Acciones.Length; j++)
                                {
                                    ResultadoResponse resultado3 = SaveRolesPermisosAcciones(Id_RolPermiso, request.Id_Permiso[i].Acciones[j].Id, request.Log_Accion, request.Log_Quien, Log_Donde);
                                    if (resultado3.Resultado == 0)
                                    {
                                        RolPermiso = false;
                                    }
                                }
                            }

                            if (resultado2.Resultado == 0)
                            {
                                RolPermiso = false;
                            }
                        }

                        if (!RolPermiso)
                        {
                            resultado.Resultado = 0;
                            resultado.Mensaje = "La información no ha sido guardada completamente.";
                        }
                    }
                    else
                    {
                        var exception = new Exception("Ha ocurrido una anomalía al guardar el permiso del rol.");
                        exception.TryAddInfo(ParameterTypes.Title, "Anomalía detectada.");

                        repository.Exception(_connection, exception);
                        throw exception;
                    }
                }
                else
                {
                    var exception = new Exception("Ha ocurrido una anomalía al guardar el rol.");
                    exception.TryAddInfo(ParameterTypes.Title, "Anomalía detectada.");

                    repository.Exception(_connection, exception);
                    throw exception;
                }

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

            return resultado;
        }

        public ResultadoResponse SaveRolesPermisos(int Id_Rol, int Id_Permiso, string Log_Accion,
            string Log_Quien, string Log_Donde)
        {
            ResultadoResponse resultado = null;

            string query = "Sp_O_Orls_Eprm";
            var query_values = new
            {
                @Id = 0,
                @Id_Rol = Id_Rol,
                @Id_Permiso = Id_Permiso,
                @Log_Accion = Log_Accion,
                @Log_Quien = Log_Quien,
                Log_Donde = Log_Donde
            };
            resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

            return resultado;
        }

        public ResultadoResponse SaveRolesPermisosAcciones(int Id_RolPermiso, int Id_Accion, string Log_Accion,
            string Log_Quien, string Log_Donde)
        {
            ResultadoResponse resultado = null;

            string query = "Sp_O_Orls_Eprm_Accn";
            var query_values = new
            {
                @Id = 0,
                @Id_Orls_Eprm = Id_RolPermiso,
                @Id_Accn = Id_Accion,
                @Log_Accion = Log_Accion,
                @Log_Quien = Log_Quien,
                Log_Donde = Log_Donde
            };
            resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

            //context.TL_SP.Add(Registro_SP2(Id_RolPermiso, Id_Accion, Log_Accion, Log_Quien, Log_Donde));
            //context.SaveChanges();

            return resultado;
        }

        public ResultadoResponse DeleteRol(RolesRequest request)
        {
            ResultadoResponse resultado = null;
            Boolean RolPermiso = true;

            try
            {
                string query = "Sp_O_Orls";
                var query_values = new
                {
                    @Id_Rol = request.Id,
                    @Nombre_Rol = request.Nombre,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

                //context.TL_SP.Add(Registro_SP(request));
                //context.SaveChanges();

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
        #endregion

        #region Registro de procedimientos almacenados en base de datos<
        //public TL_SP Registro_SP(RolesYPermisosRequest request)
        //{
        //    var Registro = new TL_SP()
        //    {
        //        Exec_LogSp = "EXEC [dbo].[Sp_O_Orls] " + request.Id + ", '" + request.Nombre + "', '" + request.Log_Accion + "', '" + request.Log_Quien + "', '" + Log_Donde + "' ",
        //        Log_Quien = request.Log_Quien,
        //        Log_Cuando = DateTime.Now,
        //        Log_Donde = Log_Donde
        //    };
        //    return Registro;
        //}

        //public TL_SP Registro_SP1(int Id_Rol, int Id_Permiso, string Log_Accion, string Log_Quien, string Log_Donde)
        //{
        //    var Registro = new TL_SP()
        //    {
        //        Exec_LogSp = "EXEC [dbo].[Sp_O_Orls_Eprm] 0, " + Id_Rol + ", " + Id_Permiso + ", '" + Log_Accion + "', '" + Log_Quien + "', '" + Log_Donde + "' ",
        //        Log_Quien = Log_Quien,
        //        Log_Cuando = DateTime.Now,
        //        Log_Donde = Log_Donde
        //    };
        //    return Registro;
        //}

        //public TL_SP Registro_SP2(int Id_RolPermiso, int Id_Accion, string Log_Accion, string Log_Quien, string Log_Donde)
        //{
        //    var Registro = new TL_SP()
        //    {
        //        Exec_LogSp = "EXEC [dbo].[Sp_O_Orls_Eprm_Accn] 0, '" + Id_RolPermiso + "', " + Id_Accion + ", '" + Log_Accion + "', '" + Log_Quien + "', '" + Log_Donde + "' ",
        //        Log_Quien = Log_Quien,
        //        Log_Cuando = DateTime.Now,
        //        Log_Donde = Log_Donde
        //    };
        //    return Registro;
        //}
        #endregion
    }
}
