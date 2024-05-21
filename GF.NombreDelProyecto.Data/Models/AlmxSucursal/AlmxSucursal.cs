using System;

namespace GF.NombreDelProyecto.Data.Models.AlmxSucursal
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.AlmxSucursal;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class AlmxSucursal
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public AlmxSucursal(SqlConnection connection)
        {
            _connection = connection;
        }
        public AlmxSucursal()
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

        public AlmxSucursalResponse[] GetAlmxSucursal(DateFilter filter)
        {
            SqlConnection _connection = GetConnection();
            AlmxSucursalResponse[] almxsucursal = null;

            string query = "EXEC sp_AlmacenxSucursal_listado 2,   '0201', '0' ";
            almxsucursal = _connection.Query<AlmxSucursalResponse>(query).ToArray();

            return almxsucursal;
        }

        public AlmxSucursalRequest Save(AlmxSucursalRequest request)
        {
            AlmxSucursalRequest resultado = null;
            try
            {
                if (request.id_sucursal != null )
                {
                    string query_insert = "sp_AlmacenxSucursal_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @id_sucursal = request.id_sucursal,
                        @id_almacen = request.whse,
                        @consumido  = request.consumo, 
                        @disponible = request.disponible,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<AlmxSucursalRequest>(query_insert, query_values_update, commandType: CommandType.StoredProcedure);
                    resultado = request;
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

        public AlmxSucursalGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            AlmxSucursalGet cotizacion = null;

            try
            {
                string query = "EXEC sp_campanias_obtiene " + Un_id + ", " + Nofolio;
                cotizacion = _connection.Query<AlmxSucursalGet>(query).First();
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

        public AlmxSucursalActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            AlmxSucursalActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_campanias_refaccion_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<AlmxSucursalActividades>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return actividades;
        }

        public AlmxSucursalResponse SetEstatus(AlmxSucursalRequest request)
        {
            AlmxSucursalResponse resultado = null;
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
