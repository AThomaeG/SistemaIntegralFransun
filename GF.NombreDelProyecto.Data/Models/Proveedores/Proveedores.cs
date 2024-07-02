using System;

namespace GF.NombreDelProyecto.Data.Models.Proveedores
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Proveedores;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class Proveedores
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Proveedores(SqlConnection connection)
        {
            _connection = connection;
        }

        public Proveedores()
        {
            repository = new ComunesRepository();
        }

        public ProveedoresResponse[] GetSearchItems(ProveedoresRequest request)
        {
            ProveedoresResponse[] acciones = null;

            try
            {
                string query = "EXEC sp_Listadoproveedores '" + request.sLike + "'";
                acciones = _connection.Query<ProveedoresResponse>(query).ToArray();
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
