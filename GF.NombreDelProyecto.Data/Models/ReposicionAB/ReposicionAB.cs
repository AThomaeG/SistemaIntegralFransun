using System;

namespace GF.NombreDelProyecto.Data.Models.ReposicionAB
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.ReposicionAB;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    // using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class ReposicionAB
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public ReposicionAB(SqlConnection connection)
        {
            _connection = connection;
        }

        public ReposicionAB()
        {
            repository = new ComunesRepository();
        }

        public ReposicionABResponse[] GetReposicionAB(ReposicionABRequest request)
        {
            ReposicionABResponse[] acciones = null;


            try {
                //Console.WriteLine("ANTES DE EXEC");

                string query = "EXEC sp_RepABCinvent_listado 0";
                                        
                acciones = _connection.Query<ReposicionABResponse>(query).ToArray();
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

        public ResultadoResponse ActCalculoAB()
        {
            ResultadoResponse resultado = null;
            try
            {
                string query = "EXEC Calc_Act_ABC_V3 1 , 0";
                resultado = _connection.Query<ResultadoResponse>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

        public ReposicionABResponse UpdatePorPedir(ReposicionABRequest request)
        {
            ReposicionABResponse resultado = null;
            try
            {
                string query_update = "sp_RepABCinvent_Update";
                var query_values_update = new
                {
                    @Itemcode = request.itemcode,
                    @abccode = request.abccode,
                    @IDSucursal = request.idsucursal,
                    @porpedir = request.monto_por_pedir,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<ReposicionABResponse>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

        public ReposicionABRepDisponible[] ReporteDisponible()
        {
            ReposicionABRepDisponible[] resultado = null;
            try
            {
                string query = "EXEC SP_reporte_disponible ''";
                resultado = _connection.Query<ReposicionABRepDisponible>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return resultado;
        }

    }
}
