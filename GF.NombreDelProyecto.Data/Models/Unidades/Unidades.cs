using System;

namespace GF.NombreDelProyecto.Data.Models.Unidades
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class Unidades
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Unidades(SqlConnection connection)
        {
            _connection = connection;
        }

        public Unidades()
        {
            repository = new ComunesRepository();
        }

        public UnidadesResponse[] GetSearchItems(UnidadesRequest request)
        {
            UnidadesResponse[] acciones = null;

            try
            {
                string query = "SELECT top 50 * " +
                    "FROM [TID-SWEB, 1500].[R2R_Escargo].[dbo].[vw_CatalogoUnidadesVRS] " +
                    "where id_unidad like '%" + request.sLike + "%' or n_unidad like '%" + request.sLike + "%' " +
                    "order by id_unidad"; 
                acciones = _connection.Query<UnidadesResponse>(query).ToArray();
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
