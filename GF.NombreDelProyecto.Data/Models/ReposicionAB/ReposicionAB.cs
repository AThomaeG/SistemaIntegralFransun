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
                string query = "EXEC Calc_Act_ABC_V2 1 , 0";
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

    

    }
}
