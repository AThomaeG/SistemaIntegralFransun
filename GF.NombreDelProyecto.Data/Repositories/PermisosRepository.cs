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
    using NombreDelProyecto.Data.Models.Permisos;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class PermisosRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public PermisosRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public PermisosRepository()
        {
            repository = new ComunesRepository();
        }

        public PermisosResponse[] GetPermisos()
        {
            PermisosResponse[] acciones = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Eprm]";
                acciones = _connection.Query<PermisosResponse>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return acciones;
        }

        public PermisosResponse GetPermiso(int Id)
        {
            PermisosResponse accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Eprm] WHERE Id = @Id";
                accion = _connection.QueryFirstOrDefault<PermisosResponse>(query, new { @Id = Id });
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return accion;
        }

        public ResultadoResponse SavePermiso(PermisosRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "Sp_O_Eprm";
                var query_values = new
                {
                    @Id_Permiso = request.Id,
                    @Id_PermisoCategoria = request.Id_PermisoCategoria,
                    @Nombre_Permiso = request.Nombre,
                    @Descripcion_Permiso = request.Descripcion,
                    @Vista_Permiso = request.Vista,
                    @Controlador_Permiso = request.Controlador,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure);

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
    }
}
