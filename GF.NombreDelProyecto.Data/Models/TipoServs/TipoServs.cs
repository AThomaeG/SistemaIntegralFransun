using System;

namespace GF.NombreDelProyecto.Data.Models.TipoServs
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.TipoServs;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class TipoServs
    {
        public string? Tipo_Serv { get; set; }
        public string? Description { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public TipoServs(SqlConnection connection)
        {
            _connection = connection;
        }
        public TipoServs()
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

        public TipoServsResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            TipoServsResponse[] tiposServ = null;

            string query = "SELECT Tipo_Serv, Description FROM TipoServs where Un_Id = 2";
            tiposServ = _connection.Query<TipoServsResponse>(query).ToArray();

            return tiposServ;
        }
    }
}
