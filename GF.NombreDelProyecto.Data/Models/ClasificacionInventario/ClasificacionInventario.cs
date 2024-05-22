using System;

namespace GF.NombreDelProyecto.Data.Models.ClasificacionInventario
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.ClasificacionInventario;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class ClasificacionInventario
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public ClasificacionInventario(SqlConnection connection)
        {
            _connection = connection;
        }
        public ClasificacionInventario()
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

        public ClasificacionInventarioResponse[] GetClasificacionInventario(DateFilter filter)
        {
            SqlConnection _connection = GetConnection();
            ClasificacionInventarioResponse[] clasificacioninventario = null;

            string query = "EXEC sp_Clasif_Inventario_listado 2, '0'" ;
            clasificacioninventario = _connection.Query<ClasificacionInventarioResponse>(query).ToArray();

            return clasificacioninventario;
        }

        public ClasificacionInventarioResponse Save(ClasificacionInventarioRequest request)
        {
            ClasificacionInventarioResponse resultado = null;
            try
            {
                if (request.id_sucursal != null )
                {
                    string query = "sp_Clasif_Inventario_update";

                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @id_sucursal = request.id_sucursal,
                        @clasificacion = request.clasificacion,
                        @mesesconsulta = request.mesesconsulta,
                        @mesesconsumo   = request.mesesconsumo,
                        @resurtido = request.resurtido,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ClasificacionInventarioResponse>(query, query_values_update, commandType: CommandType.StoredProcedure);                    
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

        public ClasificacionInventarioGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            ClasificacionInventarioGet cotizacion = null;

            try
            {
                string query = "EXEC sp_campanias_obtiene " + Un_id + ", " + Nofolio;
                cotizacion = _connection.Query<ClasificacionInventarioGet>(query).First();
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

        public ClasificacionInventarioResponse SetEstatus(ClasificacionInventarioRequest request)
        {
            ClasificacionInventarioResponse resultado = null;
          
            return resultado;
        }
    }
}
