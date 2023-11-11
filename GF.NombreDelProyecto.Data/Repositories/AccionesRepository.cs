using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using GF.NombreDelProyecto.Data.Models;
using GF.NombreDelProyecto.Data.Models.Acciones;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace GF.NombreDelProyecto.Data.Repositories
{
    public class AccionesRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public AccionesRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public AccionesRepository()
        {
            repository = new ComunesRepository();
        }

        public AccionesResponse[] GetAcciones()
        {
            AccionesResponse[] acciones = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Accn]";
                acciones = _connection.Query<AccionesResponse>(query).ToArray();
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

        public AccionesResponse GetAccion(int Id)
        {
            AccionesResponse accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Accn] WHERE Id = @Id";
                accion = _connection.QueryFirstOrDefault<AccionesResponse>(query, new { @Id = Id });
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return accion;
        }

        public ResultadoResponse SaveAccion(AccionesRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "Sp_O_Accn";
                var query_values = new
                {
                    @Id_Accion = request.Id,
                    @Nombre_Accion = request.Nombre,
                    @Descripcion_Accion = request.Descripcion,
                    @Elemento_Accion = request.Elemento,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure);

            }
            catch (Exception exception)
            {
                repository.Exception(_connection, exception);
                throw exception;
            }
            finally
            {
                _connection?.Dispose();
            }

            return resultado;
        }

    }
}
