
namespace GF.NombreDelProyecto.Data.Models.RefaccionesReq
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.RefaccionesReq;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Requerimientos;
    using System.Drawing.Printing;
    using System.Security.Principal;
    using Azure.Core;
    using System.Reflection.Metadata.Ecma335;
    using System.Drawing.Text;
    using System.Data.Common;

   

    public class RefaccionesReq
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public RefaccionesReq(SqlConnection connection)
        {
            _connection = connection;
        }

        public RefaccionesReq()
        {
            repository = new ComunesRepository();
        }

     
        public RefaccionesReqResponse[] GetSearchItems(RefaccionesReqRequest request)
        {
            
            RefaccionesReqResponse[] acciones = null;

            try
            {
                /*
                    string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um <> 'SER' " +
                    "and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                    "order by NombreArticulo";
                  */
                    string query = "EXEC sp_ListadoArticulosxCotizacionSinMargen '" + request.sLike + "', 'A' , 0 " ;
                    acciones = _connection.Query<RefaccionesReqResponse>(query).ToArray();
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

        public RequerimientosRefacciones Save(RefaccionesReqSave request)
        {
            
            RequerimientosRefacciones resultado = null;
            try
            {
                if (request.lineNum == 0)
                {
                    string query_insert = "sp_Req_Suc_DET_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = request.un_id,
                        @ReqID = request.ReqID,
                        @ItemId = request.ItemId,
                        @EsCore = request.EsCore,
                        @Cantidad = request.cantidad,
                        @Unidad = request.Unidad,
                        @PrecioU = request.precioU,
                        @Cubierto = 0,
                        @Clasificacion = request.Clasificacion,
                        @Costo = request.Costo,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen = request.ProveedorAlmacen,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<RequerimientosRefacciones>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                   
                }
                else
                {
                    string query_update = "sp_Req_Suc_DET_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.un_id,
                        @ReqID = request.ReqID,
                        @linenum = request.lineNum,
                        @Itemid = request.ItemId,
                        @EsCore = request.EsCore,
                        @Cantidad = request.cantidad,
                        @Unidad = request.Unidad,
                        @PrecioU = request.precioU,
                        @Costo = request.Costo,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen = request.ProveedorAlmacen,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<RequerimientosRefacciones>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
                   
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

        public RequerimientosRefacciones Delete(RefaccionesReqSave request)
        {
            RequerimientosRefacciones response;
            RequerimientosRefacciones resultado = new RequerimientosRefacciones();
            try
            {
                string query_delete = "sp_Req_Suc_DET_delete";
                var query_values_delete = new
                {
                    @Un_Id = request.un_id,
                    @ReqID = request.ReqID,
                    @lineNum = request.lineNum,
                    @UserId = request.UserId,
                    @Error = 0
                };
               // Console.WriteLine(query_values_delete.ToString());
                resultado = _connection.QueryFirstOrDefault<RequerimientosRefacciones>(query_delete, query_values_delete, commandType: CommandType.StoredProcedure);
                //resultado.lineNum = request.lineNum;
               // Console.WriteLine(resultado.lineNum.ToString()+"<>"+resultado.grantotal.ToString());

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

        /* public RefaccionesReqSave Accept(RefaccionesReqSave request)
         {
             RefaccionesReqSave resultado = null;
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
                     @UserId = request.UserId,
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
         }*/
    }
}
