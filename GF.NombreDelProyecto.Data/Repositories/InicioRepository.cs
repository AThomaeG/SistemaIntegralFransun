using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using GF.NombreDelProyecto.Data.Models;
using GF.NombreDelProyecto.Data.Models.Inicio;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace GF.NombreDelProyecto.Data.Repositories
{
    public class InicioRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public InicioRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public InicioRepository()
        {
            repository = new ComunesRepository();
        }

        public InicioResponse[] GetInicios()
        {
            InicioResponse[] acciones = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Ohmp]";
                acciones = _connection.Query<InicioResponse>(query).ToArray();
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

        public InicioResponse GetInicio(int Id)
        {
            InicioResponse accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Ohmp] WHERE Id = @Id";
                accion = _connection.Query<InicioResponse>(query, new { @Id = Id }).FirstOrDefault();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                _connection?.Dispose();
            }

            return accion;
        }

        public ResultadoResponse SaveInicio(InicioRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "Sp_O_Ohmp";
                var query_values = new
                {
                    @Id_Inicio = request.Id,
                    @Nombre_Inicio = request.Nombre,
                    @Descripcion_Inicio = request.Descripcion,
                    @Controlador_Inicio = request.Controlador,
                    @Vista_Inicio = request.Vista,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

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
