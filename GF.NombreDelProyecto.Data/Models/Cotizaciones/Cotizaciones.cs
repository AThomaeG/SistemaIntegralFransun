using System;

namespace GF.NombreDelProyecto.Data.Models.Cotizaciones
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Cotizaciones;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;

    public class Cotizaciones
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;

        public Cotizaciones(SqlConnection connection)
        {
            _connection = connection;
        }

        public Cotizaciones()
        {
            repository = new ComunesRepository();
        }

        public CotizacionesResponse[] GetCotizaciones(DateFilter filter)
        {
            CotizacionesResponse[] acciones = null;

            try
            {
                string query = "EXEC sp_servicios_listado 2, 0, '20230101', '20231201', 0"; //"select * from Cotizaciones_Mst";
                acciones = _connection.Query<CotizacionesResponse>(query).ToArray();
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

        /*
        public CotizacionesResponse GetPermiso(int Id)
        {
            CotizacionesResponse accion = null;

            try
            {
                string query = "SELECT * FROM [dbo].[V_Eprm] WHERE Id = @Id";
                accion = _connection.QueryFirstOrDefault<CotizacionesResponse>(query, new { @Id = Id });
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

        public ResultadoResponse SavePermiso(CotizacionesRequest request)
        {
            ResultadoResponse resultado = null; ;
            try
            {
                string query = "Sp_O_Eprm";
                var query_values = new
                {
                    @Id_Permiso = request.Id,
                    @Id_PermisoCategoria = request.Id_PermisoCategoria,
                    @Nombre_Permiso = request.Nombre,
                    @Descripcion_Permiso = request.Descripcion,
                    @Vista_Permiso = request.Vista,
                    @Controlador_Permiso = request.Controlador,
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
                //_connection?.Dispose();
            }

            return resultado;
        }
        */
    }
}
