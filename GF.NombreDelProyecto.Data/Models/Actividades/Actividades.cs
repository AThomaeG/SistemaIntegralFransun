using System;

namespace GF.NombreDelProyecto.Data.Models.Actividades
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Actividades;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class Actividades
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Actividades(SqlConnection connection)
        {
            _connection = connection;
        }

        public Actividades()
        {
            repository = new ComunesRepository();
        }

        public ActividadesResponse[] GetSearchItems(ActividadesRequest request)
        {
            ActividadesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um = 'SER' " +
                    "and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                    "order by NombreArticulo";
                acciones = _connection.Query<ActividadesResponse>(query).ToArray();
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

        public CotizacionesActividades Save(ActividadesSave request)
        {
            CotizacionesActividades resultado = null;
            try
            {
                if (request.Line_Num == 0)
                {
                    string query_insert = "sp_servicios_actividad_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = request.Un_Id,
                        @Folio_Cot = request.Folio_Cot,
                        @Item_id = request.Item_id,
                        @quantity = request.quantity,
                        @unitPrice = request.unitPrice,
                        @discount = request.discount,
                        @notes = request.notes,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CotizacionesActividades>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_servicios_actividad_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.Un_Id,
                        @Folio_Cot = request.Folio_Cot,
                        @Line_Num = request.Line_Num,
                        @Item_id = request.Item_id,
                        @quantity = request.quantity,
                        @unitPrice = request.unitPrice,
                        @discount = request.discount,
                        @notes = request.notes,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CotizacionesActividades>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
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

        public ActividadesSave Delete(ActividadesSave request)
        {
            ActividadesSave resultado = null;
            try
            {
                string query_delete = "sp_servicios_actividad_delete";
                var query_values_delete = new
                {
                    @Un_Id = request.Un_Id,
                    @Folio_Cot = request.Folio_Cot,
                    @Line_Num = request.Line_Num,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<ActividadesSave>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                resultado = request;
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

        public ActividadesSave Accept(ActividadesSave request)
        {
            ActividadesSave resultado = null;
            try
            {
                string query_delete = "sp_servicios_actividad_aceptado";
                var query_values_delete = new
                {
                    @Un_Id = request.Un_Id,
                    @Folio_Cot = request.Folio_Cot,
                    @Line_Num = request.Line_Num,
                    @aceptado = request.aceptado,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<ActividadesSave>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                resultado = request;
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
