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
            try
            {
                if (request.folio_campania == null || request.folio_campania <= 0)
                {
                    string query_insert = "sp_campanias_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @IDSucursal = request.IDSucursal,
                        @campania = request.Nombre,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_campanias_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @IDSucursal = request.IDSucursal,
                        @idcampania = request.folio_campania,
                        @campania = request.Nombre,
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

        public CampaniasGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CampaniasGet cotizacion = null;

            try
            {
                string query = "EXEC sp_campanias_obtiene " + Un_id + ", " + Nofolio;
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

        public CampaniasActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CampaniasActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_campanias_refaccion_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<CampaniasActividades>(query).ToArray();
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

        public CampaniasResponse SetEstatus(CampaniasRequest request)
        {
            CampaniasResponse resultado = null;
            try
            {
                string query = "sp_campanias_estatus";
                var query_values = new
                {
                    @Un_Id = request.Un_id,
                    @IDSucursal = request.IDSucursal,
                    @folio = request.Folio,
                    @estatus = request.estatus,
                    @causa = request.causa,
                    @UserId = request.UserId,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<CampaniasResponse>(query, query_values, commandType: CommandType.StoredProcedure);
                resultado.no_folio = request.Folio;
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
