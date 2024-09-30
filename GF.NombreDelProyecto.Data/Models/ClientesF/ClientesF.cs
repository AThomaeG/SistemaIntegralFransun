using System;

namespace GF.NombreDelProyecto.Data.Models.ClientesF
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.ClientesF;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Estatus;

    public class ClientesF
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public ClientesF(SqlConnection connection)
        {
            _connection = connection;
        }
        public ClientesF()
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

        public ClientesFResponse[] GetListado()
        {
            SqlConnection _connection = GetConnection();
            ClientesFResponse[] acciones = null;


                string query = "EXEC GetClientesCotServ 0" ;
                acciones = _connection.Query<ClientesFResponse>(query).ToArray();
            
            

            return acciones;
        }

       

    }
}
