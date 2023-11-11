using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Repositories
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models.Sistema;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    public class SistemaRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository = null;
        private readonly SqlConnection _connection;

        public SistemaRepository(SqlConnection connection)
        {
            _connection = connection;
            repository = new ComunesRepository();
        }

        public SistemaRequest GetSistema()
        {
            SistemaRequest accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Ocnf]";
                accion = _connection.Query<SistemaRequest>(query).FirstOrDefault();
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

        public ResultadoResponse SaveSistema(SistemaRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "SP_O_Oncf";
                var query_values = new
                {
                    @Id_Sistema = request.Id_Sistema,
                    @Envio_Correos = request.Envio_Correos,
                    @Modo_Productivo = request.Modo_Productivo,
                    @Sistema_Activo = request.Sistema_Activo,
                    @Nombre_Portal = request.Nombre_Portal,
                    @Pefil_Correo = request.Perfil_Correo,
                    @Correo_Programador = request.Correo_Programador,
                    @Correo_Consultor = request.Correo_Consultor,
                    @Url_AccesosApi = request.Url_AccesosApi,
                    @Log_Accion = request.Log_Accion,
                    @Log_Quien = request.Log_Quien,
                    @Log_Donde = Log_Donde
                };
                resultado = _connection.Query<ResultadoResponse>(query, query_values, commandType: CommandType.StoredProcedure).FirstOrDefault();

                string insert = "EXEC [dbo].[SP_O_Oncf] " + request.Id_Sistema + ", " + (request.Envio_Correos ? 1 : 0) + ", " + (request.Modo_Productivo ? 1 : 0) + ", " + (request.Sistema_Activo ? 1 : 0) + ", ''" + request.Nombre_Portal + "'', ''" + request.Perfil_Correo + "'', ''" + request.Correo_Programador + "'', ''" + request.Correo_Consultor + "'', ''" + request.Url_AccesosApi + "'', ''" + request.Log_Accion + "'', ''" + request.Log_Quien + "'', ''" + Log_Donde + "'' ";
                repository.Insert(_connection, insert, request.Log_Quien, Log_Donde);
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
    }
}
