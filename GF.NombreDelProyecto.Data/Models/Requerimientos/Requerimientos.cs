using System;
using System.Text;
using SelectPdf;



namespace GF.NombreDelProyecto.Data.Models.Requerimientos
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Requerimientos;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;
    using System.Security.Claims;

  

    public class Requerimientos
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

         
        public Requerimientos(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public Requerimientos()
        {
            repository = new ComunesRepository();
        }

        //convert(varchar, FechaReq, 103)

        public RequerimientosResponse[] GetRequerimientos(DateFilter filter)
        {
            RequerimientosResponse[] acciones = null;

            try
            {
                string query = "Exec sp_req_suc_mst_listado 2";
                acciones = _connection.Query<RequerimientosResponse>(query).ToArray();
                
                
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

        private SqlConnection GetConnection()
        {
            if (pConnection == null)
            {
                pConnection = new SqlConnection("Data Source=ITFSERWEBPROD1\\SQLPROD22;Initial Catalog=DB_SUNITGF;User ID=desarrolloext;Password=D12345E;TrustServerCertificate=True;");

                if (pConnection.State != System.Data.ConnectionState.Open)
                {
                    pConnection.Open();
                }
            }

            return pConnection;
        }

        public RequerimientosGet Get(string? ReqID)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosGet requerimiento = null;

            try
            {
                string query = "EXEC sp_req_suc_mst_obtiene 2, '" + ReqID+"'";
                requerimiento = _connection.Query<RequerimientosGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return requerimiento;
        }

        
        public ResultadoResponse Save(RequerimientosRequest request)
        {
            ResultadoResponse resultado = null;
            try
            {
              

                if (request.ReqID == null || (request.ReqID==""))
                {
                    string query_insert = "sp_Req_Suc_MST_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @SucursalID = request.SucursalID,
                        @FechaReq = request.FechaReq.ToString("yyyyMMdd") ?? null,
                        @Tipo = request.Tipo,
                        @IDCliente = request.Codigo,
                        @AsesorID = request.IDAsesor,
                        @Tipopago = request.Tipopago,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    Console.WriteLine("Insertando: " + query_values_insert.ToString()) ;
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_Req_Suc_MST_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @ReqID = request.ReqID,
                        @FechaReq = request.FechaReq.ToString("yyyyMMdd") ?? null,
                        @Tipo = request.Tipo,
                        @IDCliente = request.Codigo,
                        @Tipopago= request.Tipopago,
                        @AsesorID = request.IDAsesor,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                   /* Console.WriteLine(query_values_update.ToString());*/
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
                   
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

        public RequerimientosRefacciones[] GetRefaccionesReq(int? Un_id, string? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosRefacciones[] refaccionesReq = null;

            try
            {
                string query = "EXEC sp_Req_Suc_Det_obtiene " + Un_id + ", '" + Nofolio + "'";
                refaccionesReq = _connection.Query<RequerimientosRefacciones>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refaccionesReq;
        }
    }
}
