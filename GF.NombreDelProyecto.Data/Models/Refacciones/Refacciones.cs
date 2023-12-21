using System;

namespace GF.NombreDelProyecto.Data.Models.Refacciones
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Refacciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class Refacciones
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Refacciones(SqlConnection connection)
        {
            _connection = connection;
        }

        public Refacciones()
        {
            repository = new ComunesRepository();
        }

        public RefaccionesResponse[] GetSearchItems(RefaccionesRequest request)
        {
            RefaccionesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um <> 'SER' " +
                    "and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                    "order by NombreArticulo";
                acciones = _connection.Query<RefaccionesResponse>(query).ToArray();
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

        public CotizacionesRefacciones Save(RefaccionesSave request)
        {
            CotizacionesRefacciones resultado = null;
            try
            {
                if (request.line_num_ref == 0)
                {
                    string query_insert = "sp_servicios_actividad_refa_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = request.un_id,
                        @Folio_Cot = request.Folio_COt,
                        @line_num = request.line_num,
                        @Item_id = request.codigorefaccion,
                        @quantity = request.cantidad,
                        @unitPrice = request.precioxuni,
                        @notes = request.notas,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CotizacionesRefacciones>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_servicios_actividad_refa_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.un_id,
                        @Folio_Cot = request.Folio_COt,
                        @line_num = request.line_num,
                        @line_num_ref = request.line_num_ref,
                        @Item_id = request.codigorefaccion,
                        @quantity = request.cantidad,
                        @unitPrice = request.precioxuni,
                        @notes = request.notas,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<CotizacionesRefacciones>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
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

        public RefaccionesSave Delete(RefaccionesSave request)
        {
            RefaccionesSave resultado = null;
            try
            {
                string query_delete = "sp_servicios_actividad_refa_delete";
                var query_values_delete = new
                {
                    @Un_Id = request.un_id,
                    @Folio_Cot = request.Folio_COt,
                    @line_num = request.line_num,
                    @line_num_ref = request.line_num_ref,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<RefaccionesSave>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                resultado.line_num = request.line_num;
                resultado.line_num_ref = request.line_num_ref;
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

        public RefaccionesSave Accept(RefaccionesSave request)
        {
            RefaccionesSave resultado = null;
            try
            {
                string query_accept = "sp_servicios_actividad_refa_aceptado";
                var query_values_accept = new
                {
                    @Un_Id = request.un_id,
                    @Folio_Cot = request.Folio_COt,
                    @line_num = request.line_num,
                    @line_num_ref = request.line_num_ref,
                    @aceptado = request.aceptado,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<RefaccionesSave>(query_accept, query_values_accept, commandType: CommandType.StoredProcedure);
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
