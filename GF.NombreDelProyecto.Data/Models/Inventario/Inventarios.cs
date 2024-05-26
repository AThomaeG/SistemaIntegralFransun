using System;

namespace GF.NombreDelProyecto.Data.Models.Inventario
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Inventario;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class Inventario
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Inventario(SqlConnection connection)
        {
            _connection = connection;
        }

        public Inventario()
        {
            repository = new ComunesRepository();
        }

        public InventariosResponse[] GetSearchItems(InventariosRequest request)
        {
            InventariosResponse[] acciones = null;

            try
            {
                //string query = "select IDAlmacen, Existencia from [USC-SDBM].[SEQUS_App].[dbo].[vw_ArticuloAlmacenVRS] " +
                //               "Where IDArticulo='" + request.ItemId + "'";

                string query = "EXEC DispAlma '" + request.ItemId + "', 0 ";               
                acciones = _connection.Query<InventariosResponse>(query).ToArray();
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
