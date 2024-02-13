using System;

namespace GF.NombreDelProyecto.Data.Models.ActividadesRefaccionesServ
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.ActividadesRefaccionesServ;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
    using GF.NombreDelProyecto.Data.Models.Actividades;

    public class ActividadesRefaccionesServ
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public ActividadesRefaccionesServ(SqlConnection connection)
        {
            _connection = connection;
        }

        public ActividadesRefaccionesServ()
        {
            repository = new ComunesRepository();
        }

        public ActividadesRefaccionesServResponse[] GetSearchItems(ActividadesRefaccionesServRequest request)
        {
            ActividadesRefaccionesServResponse[] acciones = null;

            try
            {
                //string query = "SELECT top 50 * " +
                //"FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um = 'SER' " +
                //"and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                // "order by NombreArticulo";

                string query = "EXEC sp_ListadoArticulosxCotizacion '" + request.sLike + "', 'A' , " + request.foliocot;
                acciones = _connection.Query<ActividadesRefaccionesServResponse>(query).ToArray();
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

        public RefaccionesServActividades Save(ActividadesRefaccionesServSave request)
        {
            RefaccionesServActividades resultado = null;
            try
            {
                if (request.Line_Num_Ref == 0)
                {
                    string query_insert = "sp_refacciones_refaccion_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = request.Un_Id,
                        @Folio_Cot = request.Folio_Cot,
                        @Item_id = request.Item_id,
                        @quantity = request.quantity,
                        @unitPrice = request.unitPrice,
                        @notes = request.notes,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<RefaccionesServActividades>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_refacciones_refaccion_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.Un_Id,
                        @Folio_Cot = request.Folio_Cot,
                        @Line_Num_Ref = request.Line_Num_Ref,
                        @Item_id = request.Item_id,
                        @quantity = request.quantity,
                        @unitPrice = request.unitPrice,
                        @notes = request.notes,
                        @UserId = 1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<RefaccionesServActividades>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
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

        public ActividadesRefaccionesServSave Delete(ActividadesRefaccionesServSave request)
        {
            ActividadesRefaccionesServSave resultado = null;
            try
            {
                string query_delete = "sp_refacciones_refaccion_delete";
                var query_values_delete = new
                {
                    @Un_Id = request.Un_Id,
                    @Folio_Cot = request.Folio_Cot,
                    @Line_Num = request.Line_Num,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<ActividadesRefaccionesServSave>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                resultado.Line_Num = request.Line_Num;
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

        public ActividadesRefaccionesServSave Accept(ActividadesRefaccionesServSave request)
        {
            ActividadesRefaccionesServSave resultado = null;
            try
            {
                string query_accept = "sp_refacciones_refaccion_aceptado";
                var query_values_accept = new
                {
                    @Un_Id = request.Un_Id,
                    @Folio_Cot = request.Folio_Cot,
                    @Line_Num = request.Line_Num,
                    @aceptado = request.aceptado,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<ActividadesRefaccionesServSave>(query_accept, query_values_accept, commandType: CommandType.StoredProcedure);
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
