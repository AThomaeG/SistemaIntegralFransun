using System;

namespace GF.NombreDelProyecto.Data.Models.Campanias
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Campanias;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;
    
    public class Campanias
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Campanias(SqlConnection connection)
        {
            _connection = connection;
        }
        public Campanias()
        {
            repository = new ComunesRepository();
        }

        private SqlConnection GetConnection()
        {
            var connection = new SqlConnection("Data Source=ITFSERWEBPROD1\\SQLPROD22;Initial Catalog=DB_SUNITGF;User ID=desarrolloext;Password=D12345E;TrustServerCertificate=True;");

            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
            }

            return connection;
        }

        public CampaniasResponse[] GetCampanias(DateFilter filter)
        {
            SqlConnection _connection = GetConnection();
            CampaniasResponse[] campanias = null;

            string query = "EXEC sp_campanias_listado 2, 0, '', '" + filter.StartDate + "', '" + filter.EndDate + "', 2";
            campanias = _connection.Query<CampaniasResponse>(query).ToArray();

            return campanias;
        }

        public ResultadoResponse Save(CampaniasRequest request)
        {
            ResultadoResponse resultado = null;
            /*
            try
            {
                if (request.folio_cot == null || request.folio_cot <= 0)
                {
                    string query_insert = "sp_servicios_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @IDSucursal = request.IDSucursal,
                        @Tipo_Item = "S",
                        @Tipo_Serv_COt = request.Tipo_Serv_COt,
                        @IDCliente = request.Codigo,
                        @id_unidad = request.CodigoUnidad,
                        @Unidad_nombre = request.Unidad_nombre,
                        @Unidad_noeconomico = request.Unidad_noeconomico,
                        @Unidad_vin = request.Unidad_vin,
                        @Status_COt = 1,
                        @Depto = "",
                        @OT_Ref = "",
                        @ReqTOT = 0,
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = request.UserId,
                        @AgentId = request.IDAsesor,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_servicios_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.Un_id,
                        @folio_cot = request.folio_cot,
                        @IDSucursal = request.IDSucursal,
                        @Tipo_Item = "S",
                        @Tipo_Serv_COt = request.Tipo_Serv_COt,
                        @IDCliente = request.Codigo,
                        @id_unidad = request.CodigoUnidad,
                        @Unidad_nombre = request.Unidad_nombre,
                        @Unidad_noeconomico = request.Unidad_noeconomico,
                        @Unidad_vin = request.Unidad_vin,
                        @Depto = "",
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = request.UserId,
                        @AgentId = request.IDAsesor,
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
            */

            return resultado;
        }

        public CampaniasGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CampaniasGet cotizacion = null;

            try
            {
                string query = "EXEC sp_servicios_obtiene " + Un_id + ", " + Nofolio;
                cotizacion = _connection.Query<CampaniasGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return cotizacion;
        }

        public CampaniasResponse SetEstatus(CampaniasRequest request)
        {
            CampaniasResponse resultado = null;
            /*
            try
            {
                string query = "sp_servicios_estatus";
                var query_values = new
                {
                    @Un_Id = request.Un_id,
                    @folio_cot = request.folio_cot,
                    @statusnew = request.statusnew,
                    @UserId = request.UserId,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<CampaniasResponse>(query, query_values, commandType: CommandType.StoredProcedure);
                resultado.nofolio = request.folio_cot;
                resultado.statusnew = request.statusnew;
                if (resultado.statusnew == 5)
                {
                    // mandar correo de autorizacion
                    try
                    {
                        string email = "ivangiancarlo@hotmail.com;alberto.thomae@hotmail.com";
                        int? folio_cot = request.folio_cot;
                        string operation = "Prueba";
                        EmailUtilities.SendEmail(_connection, new EmailInfo()
                        {
                            EmailAddress = email,
                            Cotizacion = folio_cot,
                            Subject = $"Sistema Integral Fransun - {operation}",
                            Notas = "",
                            Titulo = operation,
                            Asesor = request.IDAsesor ?? "-",
                            Cliente = request.Cliente ?? "-",
                            Estado = request.status ?? "-",
                            Sucursal = request.Sucursal ?? "-",
                            Unidad = request.Unidad ?? "-",
                            Descripcion = operation,
                            LinkPortalApprove = $"{request.href}/Approve/{folio_cot}",
                            LinkPortalPause = $"{request.href}/Pause/{folio_cot}",
                        });
                    }
                    catch (Exception)
                    {
                        throw;
                    }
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
            */

            return resultado;
        }
    }
}
