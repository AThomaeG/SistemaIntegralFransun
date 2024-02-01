using System;

namespace GF.NombreDelProyecto.Data.Models.Agentes
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Agentes;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using Microsoft.Extensions.Configuration;
    using System.Data.Common;

    public class Agentes
    {
        public string? id_asesor { get; set; }
        public string? n_asesor { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Agentes(SqlConnection connection)
        {
            _connection = connection;
        }
        public Agentes()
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

        public AgentesResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            AgentesResponse[] agentes = null;

            string query = "SELECT  *  FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_GF_CodAsesor] ";
            agentes = _connection.Query<AgentesResponse>(query).ToArray();

            return agentes;
        }
    }
}
