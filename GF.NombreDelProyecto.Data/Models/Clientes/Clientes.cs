using System;

namespace GF.NombreDelProyecto.Data.Models.Clientes
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Clientes;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Estatus;

    public class Clientes
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Clientes(SqlConnection connection)
        {
            _connection = connection;
        }

        public Clientes()
        {
            repository = new ComunesRepository();
        }

        public ClientesResponse[] GetSearchItems(ClientesRequest request)
        {
            ClientesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoClientesVRS] " +
                    "where Nombre like '%" + request.sLike + "%' " +
                    "order by Nombre"; 
                acciones = _connection.Query<ClientesResponse>(query).ToArray();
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


        public ClientesResponse[] GetListado()
        {
            ClientesResponse[] acciones = null;

            try
            {
                string query = "EXEC GetClientesCotServ " ;
                acciones = _connection.Query<ClientesResponse>(query).ToArray();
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

       

    }
}
