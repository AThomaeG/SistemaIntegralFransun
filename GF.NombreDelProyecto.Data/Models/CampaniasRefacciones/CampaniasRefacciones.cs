using System;

namespace GF.NombreDelProyecto.Data.Models.CampaniasRefacciones
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.CampaniasRefacciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Campanias;

    public class CampaniasRefacciones
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public CampaniasRefacciones(SqlConnection connection)
        {
            _connection = connection;
        }

        public CampaniasRefacciones()
        {
            repository = new ComunesRepository();
        }

        public CampaniasRefaccionesResponse[] GetSearchItems(CampaniasRefaccionesRequest request)
        {
            CampaniasRefaccionesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um = 'SER' " +
                    "and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                    "order by NombreArticulo";
                acciones = _connection.Query<CampaniasRefaccionesResponse>(query).ToArray();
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

        public CampaniasActividades Save(CampaniasRefaccionesSave request)
        {
            CampaniasActividades resultado = null;
            try
            {
                if (request.line_num == 0)
                {
                    string query_insert = "sp_campanias_refaccion_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = request.Un_Id,
                        @IDSucursal = request.IDSucursal,
                        @Folio = request.Folio,
                        @Item_id = request.Item_id,
                        @Disponible = request.quantity,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CampaniasActividades>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_campanias_refaccion_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.Un_Id,
                        @IDSucursal = request.IDSucursal,
                        @idFolio = request.Folio,
                        @line_num = request.line_num,
                        @Item_id = request.Item_id,
                        @Disponible = request.quantity,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CampaniasActividades>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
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

            return resultado;
        }

        public CampaniasRefaccionesSave Delete(CampaniasRefaccionesSave request)
        {
            CampaniasRefaccionesSave resultado = null;
            try
            {
                string query_delete = "sp_campanias_refaccion_delete";
                var query_values_delete = new
                {
                    @Un_Id = request.Un_Id,
                    @IDSucursal = request.IDSucursal,
                    @idFolio = request.Folio,
                    @line_num = request.line_num,
                    @UserId = request.UserId,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<CampaniasRefaccionesSave>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                resultado.line_num = request.line_num;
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
