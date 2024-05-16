using System;

namespace GF.NombreDelProyecto.Data.Models.Almacenes
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Almacenes;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class Almacenes
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Almacenes(SqlConnection connection)
        {
            _connection = connection;
        }
        public Almacenes()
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

        public AlmacenesResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            AlmacenesResponse[] almacenes = null;

            string query = "EXEC sp_ListadoAlmacenes 2";
            almacenes = _connection.Query<AlmacenesResponse>(query).ToArray();

            return almacenes;
        }
    }
}
