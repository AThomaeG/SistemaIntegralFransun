using System;
using System.Text;
using SelectPdf;

namespace GF.NombreDelProyecto.Data.Models.Pedidos
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Pedidos;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;

    public class Pedidos
    {
      
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public Pedidos(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public Pedidos()
        {
            repository = new ComunesRepository();
        }

        public PedidosResponse[] GetPedidos(DateFilter filter)
        {
            PedidosResponse[] acciones = null;

            try
            {
                //  string query = "select PedidoID, FechaPed , Tipo, Estado, Colocado,fechaColocacion,MontoTotal, T2.nombre as ProveedorNombre , ProveedorAlmacen from Req_Ped_MST T1 Join [USC-SDBM].[SEQUS_App].[dbo].[vw_GF_CatalogoProveedoresQS_CF] T2" +
                //      " on T1.ProveedorID=T2.ProveedorID WHERE Un_Id=2";

                string query = "EXEC sp_req_ped_mst_listado 2"; 
               
                acciones = _connection.Query<PedidosResponse>(query).ToArray();
               
            }
            catch (Exception exception)
            {
                //Console.WriteLine("Fallo el query");
                throw exception;
            }
            finally
            {
               // Console.WriteLine("Finally del query");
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

        public PedidosGet Get(string? PedidoID)
        {
            SqlConnection _connection = this.GetConnection();
            PedidosGet Pedidos = null;

            try
            {
                string query = "EXEC sp_Req_Ped_MST_obtiene 2, '" + PedidoID+"'";
                Pedidos = _connection.Query<PedidosGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return Pedidos;
        }

        
        public ResultadoResponse Save(PedidosRequest request)
        {
            ResultadoResponse resultado = null;
            try
            {
                string FechaPed = "";
                if (request.FechaPed.ToString("yyyyMMdd") != "00010101") {
                    FechaPed = request.FechaPed.ToString("yyyyMMdd");
                }

                if (request.PedidoID == null || (request.PedidoID==""))
                {
                    string query_insert = "sp_Req_Ped_MST_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @FechaPed = FechaPed,
                        @Tipo = request.Tipo,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen =request.ProveedorAlmacen,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string FechaColocacion = "";
                    if (request.FechaColocacion.ToString("yyyyMMdd") != "00010101")
                    {
                        FechaColocacion = request.FechaColocacion.ToString("yyyyMMdd");
                    }

                    string query_update = "sp_Req_Ped_MST_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @PedidoID = request.PedidoID,
                        @FechaPed = FechaPed,
                        @Estado = request.Estado,
                        @Tipo = request.Tipo,
                        @Colocado = request.Colocado,
                        @FechaColocacion = FechaColocacion,
                        @MontoTotal = request.MontoTotal,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen = request.ProveedorAlmacen,
                        @UserId = request.UserId,
                        @Error = 0
                    };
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

        public PedidosRefacciones[] GetRefaccionesPed(int? Un_id, string? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            PedidosRefacciones[] refaccionesPed = null;

            try
            {
                string query = "EXEC sp_Req_Ped_Det_obtiene " + Un_id + ", '" + Nofolio + "'";
                refaccionesPed = _connection.Query<PedidosRefacciones>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refaccionesPed;
        }
        
        public ResultadoResponse GenerarPedidosAutomaticos()
        {
            ResultadoResponse resultado = null;
            try
            {
                string query = "EXEC sp_Req_Ped_AUT_inserta  2, 1106 , 22, 0";
                resultado = _connection.Query<ResultadoResponse>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

        public string[] Reportedepedidos()
        {
            string[] csvResult;

            try
            {
                //var parameters = new { };
                // csvResult = _connection
                //     .Query<string>("SP_reporte_ped_U_P_str", commandType: CommandType.StoredProcedure).ToArray();

                string query = "EXEC SP_reporte_ped_U_P_str 0";
                csvResult = _connection.Query<String>(query).ToArray();

            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 ERROR EN SP:");
                Console.WriteLine(ex.ToString());
                throw; // Puedes lanzar 500, o manejarlo con un mensaje más claro
            }

            return csvResult;
        }

        public PedidosReporte[] GetReportePedido(PedidosGet filter)
        {
            PedidosReporte[] acciones = null;

            try
            {
                string query = "EXEC sp_reporte_pedido_str '" + filter.PedidoID + "', 0";
                acciones = _connection.Query<PedidosReporte>(query).ToArray();

            }
            catch (Exception exception)
            {
                //Console.WriteLine("Fallo el query");
                throw exception;
            }
            finally
            {
                // Console.WriteLine("Finally del query");
                //_connection?.Dispose();
            }

            return acciones;
        }
    }
}
