using System;

namespace GF.NombreDelProyecto.Data.Models.Refacciones
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Refacciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class Refacciones
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Refacciones(SqlConnection connection)
        {
            _connection = connection;
        }

        public Refacciones()
        {
            repository = new ComunesRepository();
        }

        public RefaccionesResponse[] GetSearchItems(RefaccionesRequest request)
        {
            RefaccionesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [USC-SDBM].[SEQUS_App].[dbo].[vw_CatalogoArticulosVRS]  where um <> 'SER' " +
                    "and (IDArticulo like '%" + request.sLike + "%' or NombreArticulo like '%" + request.sLike + "%') " +
                    "order by NombreArticulo";
                acciones = _connection.Query<RefaccionesResponse>(query).ToArray();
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
