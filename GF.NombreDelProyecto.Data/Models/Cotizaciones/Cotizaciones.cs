using System;

namespace GF.NombreDelProyecto.Data.Models.Cotizaciones
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Cotizaciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class Cotizaciones
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public Cotizaciones(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public Cotizaciones()
        {
            repository = new ComunesRepository();
        }

        public CotizacionesResponse[] GetCotizaciones(DateFilter filter)
        {
            CotizacionesResponse[] acciones = null;

            try
            {
                string query = "EXEC sp_servicios_listado 2, 0, '"+filter.StartDate+"', '"+filter.EndDate+"', 0"; 
                acciones = _connection.Query<CotizacionesResponse>(query).ToArray();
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
        public ResultadoResponse Save(CotizacionesRequest request)
        {
            ResultadoResponse resultado = null; 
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
                        @Status_COt = 1,
                        @Depto = "",
                        @OT_Ref = "",
                        @ReqTOT = 0,
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = 1,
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
                        @Depto = "",
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = 1,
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

        public CotizacionesGet Get(int ? Un_id, int ? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesGet cotizacion = null;

            try
            {
                string query = "EXEC sp_servicios_obtiene "+ Un_id+", "+Nofolio;
                cotizacion = _connection.Query<CotizacionesGet>(query).First();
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

        public CotizacionesActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<CotizacionesActividades>(query).ToArray();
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

        public CotizacionesRefacciones[] GetRefacciones(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesRefacciones[] refacciones = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_refa_listado " + Un_id + ", " + Nofolio;
                refacciones = _connection.Query<CotizacionesRefacciones>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refacciones;
        }
        public CotizacionesSeguimiento GetSeguimiento(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesSeguimiento seguimiento = null;

            try
            {
                string query = "EXEC sp_servicios_seguimiento " + Un_id + ", " + Nofolio;
                seguimiento = _connection.Query<CotizacionesSeguimiento>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return seguimiento;
        }
    }
}
