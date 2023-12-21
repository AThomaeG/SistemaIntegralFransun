using System;

namespace GF.NombreDelProyecto.Data.Models.Estatus
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Estatus;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class Estatus
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Estatus(SqlConnection connection)
        {
            _connection = connection;
        }
        public Estatus()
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

        public EstatusResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            EstatusResponse[] estatus = null;

            string query = "EXEC sp_ListadoEstatus 2, 'S'";
            estatus = _connection.Query<EstatusResponse>(query).ToArray();

            return estatus;
        }
    }
}
