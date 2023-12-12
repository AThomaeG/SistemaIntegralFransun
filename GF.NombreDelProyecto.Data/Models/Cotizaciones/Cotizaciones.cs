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
        public ResultadoResponse Save(CotizacionesRequest request)
        {
            ResultadoResponse resultado = null; 
            try
            {
                string query = "sp_servicios_inserta";
                var query_values = new
                {
                    @Un_Id = 2,
                    @IDSucursal = request.IDSucursal,
                    @Tipo_Item = "S",
                    @Tipo_Serv_COt = request.Tipo_Serv_COt,
                    @IDCliente = request.Codigo,
                    @id_unidad = request.CodigoUnidad,
                    @Status_COt = 1,
                    @Depto = "",
                    @OT_Ref = "",
                    @ReqTOT = 0,
                    @ReqFactura = request.Requiere_factura,
                    @Note = "",
                    @UserId = 1,
                    @Error = 0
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

        public CotizacionesResponse[] Get(int ? id)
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
    }
}
