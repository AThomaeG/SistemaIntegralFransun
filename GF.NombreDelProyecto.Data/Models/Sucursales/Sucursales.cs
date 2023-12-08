using System;

namespace GF.NombreDelProyecto.Data.Models.Sucursales
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Sucursales;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class Sucursales
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Sucursales(SqlConnection connection)
        {
            _connection = connection;
        }
        public Sucursales()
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

        public SucursalesResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            SucursalesResponse[] sucursales = null;

            string query = "EXEC sp_ListadoUbicaciones 2";
            sucursales = _connection.Query<SucursalesResponse>(query).ToArray();

            return sucursales;
        }
    }
}
