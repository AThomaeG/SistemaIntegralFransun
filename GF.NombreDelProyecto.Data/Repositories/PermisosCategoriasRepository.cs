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
    using NombreDelProyecto.Data.Models.PermisosCategorias;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    public class PermisosCategoriasRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public PermisosCategoriasRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public PermisosCategoriasRepository()
        {
            repository = new ComunesRepository();
        }

        public PermisosCategoriasResponse[] GetPermisosCategorias()
        {
            PermisosCategoriasResponse[] acciones = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_EprmActg]";
                acciones = _connection.Query<PermisosCategoriasResponse>(query).ToArray();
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

        public PermisosCategoriasResponse GetPermisoCategoria(int Id)
        {
            PermisosCategoriasResponse accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_EprmActg] WHERE Id = @Id";
                accion = _connection.Query<PermisosCategoriasResponse>(query, new { @Id = Id }).FirstOrDefault();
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

        public ResultadoResponse SavePermisoCategoria(PermisosCategoriasRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "Sp_O_EprmActg";
                var query_values = new
                {
                    @Id_PermisoCategoria = request.Id,
                    @Nombre_PermisoCategoria = request.Nombre,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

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
