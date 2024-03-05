using System;
using System.Text;
using SelectPdf;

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
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;
    using Azure;
    using Ener.Cotizaciones.Data.Models;
    using Ener.Cotizaciones.Data;
    using GF.NombreDelProyecto.Data.Models.Clientes;
    using GF.NombreDelProyecto.Data.Models.Sucursales;
    using Microsoft.Win32;

    public class Cotizaciones
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public Cotizaciones(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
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
                string query = "EXEC sp_servicios_listado 2, 0, '" + filter.StartDate + "', '" + filter.EndDate + "', 0";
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
                if (request.folio_cot == null || request.folio_cot <= 0)
                {
                    string query_insert = "sp_servicios_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @IDSucursal = request.IDSucursal,
                        @Tipo_Item = "S",
                        @Tipo_Serv_COt = request.Tipo_Serv_COt,
                        @IDCliente = request.Codigo,
                        @id_unidad = request.CodigoUnidad,
                        @Unidad_nombre = request.Unidad_nombre,
                        @Unidad_noeconomico = request.Unidad_noeconomico,
                        @Unidad_vin = request.Unidad_vin,
                        @Status_COt = 1,
                        @Depto = "",
                        @OT_Ref = "",
                        @ReqTOT = 0,
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = request.UserId,
                        @AgentId = request.IDAsesor,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_servicios_update";
                    var query_values_update = new
                    {
                        @Un_Id = request.Un_id,
                        @folio_cot = request.folio_cot,
                        @IDSucursal = request.IDSucursal,
                        @Tipo_Item = "S",
                        @Tipo_Serv_COt = request.Tipo_Serv_COt,
                        @IDCliente = request.Codigo,
                        @id_unidad = request.CodigoUnidad,
                        @Unidad_nombre = request.Unidad_nombre,
                        @Unidad_noeconomico = request.Unidad_noeconomico,
                        @Unidad_vin = request.Unidad_vin,
                        @Depto = "",
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = request.UserId,
                        @AgentId = request.IDAsesor,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_update, query_values_update, commandType: CommandType.StoredProcedure);
                }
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

        private SqlConnection GetConnection()
        {
            if (pConnection == null)
            {
                pConnection = new SqlConnection("Data Source=ITFSERWEBPROD1\\SQLPROD22;Initial Catalog=DB_SUNITGF;User ID=desarrolloext;Password=D12345E;TrustServerCertificate=True;");

                if (pConnection.State != System.Data.ConnectionState.Open)
                {
                    pConnection.Open();
                }
            }

            return pConnection;
        }

        public CotizacionesGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesGet cotizacion = null;

            try
            {
                string query = "EXEC sp_servicios_obtiene " + Un_id + ", " + Nofolio;
                cotizacion = _connection.Query<CotizacionesGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return cotizacion;
        }

        public CotizacionesActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<CotizacionesActividades>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return actividades;
        }

        public CotizacionesRefacciones[] GetRefacciones(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesRefacciones[] refacciones = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_refa_listado " + Un_id + ", " + Nofolio;
                refacciones = _connection.Query<CotizacionesRefacciones>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refacciones;
        }
        public CotizacionesSeguimiento GetSeguimiento(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesSeguimiento seguimiento = null;

            try
            {
                string query = "EXEC sp_servicios_seguimiento " + Un_id + ", " + Nofolio;
                seguimiento = _connection.Query<CotizacionesSeguimiento>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return seguimiento;
        }
        public CotizacionesResponse PDF(CotizacionesRequest request)
        {
            SqlConnection _connection = this.GetConnection();
            CotizacionesResponse response = new CotizacionesResponse();
            CotizacionesPDF[] reporte = null;

            try
            {
                string query = "EXEC sp_servicios_reporte " + request.Un_id + ", " + request.folio_cot + ", 1";
                reporte = _connection.Query<CotizacionesPDF>(query).ToArray();
                response.pdf_path = "documentos/temp/cotizacion_" + request.folio_cot + ".pdf";

                string path = $"{Directory.GetCurrentDirectory()}\\wwwroot\\documentos\\pdf_cotizacion.html";
                StringBuilder? builderItems = new();
                StringBuilder builder = new();
                builder.Append(System.IO.File.ReadAllText(path));

                float? subtotal = 0;
                string seccion  = "";
                foreach (CotizacionesPDF row in reporte)
                {
                    if (row.seccion == "ENCABEZADO")
                    {
                        builder.Replace("{{empresa_nombre}}", row.empresa_nombre);
                        builder.Replace("{{empresa_direccion}}", row.empresa_direccion);
                        builder.Replace("{{empresa_rfc}}", row.empresa_rfc);
                        builder.Replace("{{empresa_correo}}", row.empresa_correo);

                        builder.Replace("{{folio}}", row.folio);
                        builder.Replace("{{usuario_nombre}}", row.id_agente);
                        builder.Replace("{{fecha}}", row.fecha);
                        builder.Replace("{{usuario_celular}}", row.usuario_celular);
                        builder.Replace("{{cliente_nombre}}", row.cliente_nombre);
                        builder.Replace("{{usuario_correo}}", row.usuario_correo);
                        builder.Replace("{{cliente_tel}}", row.cliente_tel);
                        builder.Replace("{{usuario_telefono}}", row.usuario_telefono);
                        builder.Replace("{{cliente_correo}}", row.cliente_correo);
                        builder.Replace("{{unidad_modelo}}", row.unidad_modelo);
                        builder.Replace("{{unidad_serie}}", row.unidad_serie);

                        builder.Replace("{{importe_letra}}", row.importe_letra);
                        builder.Replace("{{final_subtotal}}", $"{row.final_subtotal:n}");
                        builder.Replace("{{final_iva}}", $"{row.final_iva:n}");
                        builder.Replace("{{final_total}}", $"{row.final_total:n}");

                        subtotal = 0;
                        seccion = row.seccion;
                    }
                    else
                    {
                        if (seccion == "ENCABEZADO")
                        {
                            subtotal = 0;
                            seccion  = row.seccion;
                        }

                        if (seccion != row.seccion && subtotal > 0) // pintar subtotal 
                        {
                            builderItems.Append("<tr>");

                            builderItems.Append("<td>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                            builderItems.Append("&nbsp;");
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("<td>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                            builderItems.Append("&nbsp;");
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("<td colspan=3>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:center;\">");
                            builderItems.Append("TOTAL " + seccion);
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("<td>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:right;\">");
                            builderItems.Append("$");
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("<td>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:right;\">");
                            builderItems.Append($"{subtotal:n}");
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("</tr>");

                            // FILA EN BLANCO
                            builderItems.Append("<tr>");

                            builderItems.Append("<td colspan=7>");
                            builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                            builderItems.Append("&nbsp;");
                            builderItems.Append("</div>");
                            builderItems.Append("</td>");

                            builderItems.Append("</tr>");

                            subtotal = 0;
                            seccion = row.seccion;
                        }
                        
                        subtotal += row.importe;
                        
                        builderItems.Append("<tr>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                        builderItems.Append($"{row.ctd:n}");
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                        builderItems.Append(row.codigo);
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background - color: #ffffff;\">");
                        builderItems.Append(row.descripcion);

                        if (!string.IsNullOrWhiteSpace(row.notas))
                        {
                            builderItems.Append(' ');
                            builderItems.Append('(');
                            builderItems.Append(row.notas);
                            builderItems.Append(')');
                        }

                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:right;\">");
                        builderItems.Append("$");
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:right\">");
                        builderItems.Append($"{row.preciounitario:n}");
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:right;\">");
                        builderItems.Append("$");
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("<td>");
                        builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:right\">");
                        builderItems.Append($"{row.importe:n}");
                        builderItems.Append("</div>");
                        builderItems.Append("</td>");

                        builderItems.Append("</tr>");
                    }
                }

                if (seccion != "") // pintar subtotal 
                {
                    builderItems.Append("<tr>");

                    builderItems.Append("<td>");
                    builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                    builderItems.Append("&nbsp;");
                    builderItems.Append("</div>");
                    builderItems.Append("</td>");

                    builderItems.Append("<td>");
                    builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; text-align:center\">");
                    builderItems.Append("&nbsp;");
                    builderItems.Append("</div>");
                    builderItems.Append("</td>");

                    builderItems.Append("<td colspan=3>");
                    builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:center;\">");
                    builderItems.Append("TOTAL " + seccion);
                    builderItems.Append("</div>");
                    builderItems.Append("</td>");

                    builderItems.Append("<td>");
                    builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:right;\">");
                    builderItems.Append("$");
                    builderItems.Append("</div>");
                    builderItems.Append("</td>");

                    builderItems.Append("<td>");
                    builderItems.Append("<div style=\"padding: 0.3rem; background-color: #ffffff; font-weight:bold; text-align:right;\">");
                    builderItems.Append($"{subtotal:n}");
                    builderItems.Append("</div>");
                    builderItems.Append("</td>");

                    builderItems.Append("</tr>");
                }

                builder.Replace("{{items}}", builderItems?.ToString());

                HtmlToPdf converter = new();
                converter.Options.PdfPageSize = PdfPageSize.Letter;

                PdfDocument document = converter.ConvertHtmlString(builder.ToString());
                document.Save("wwwroot/" + response.pdf_path);
                document.Close();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return response;
        }

        public CotizacionesResponse SetEstatus(CotizacionesRequest request)
        {
            CotizacionesResponse resultado = null;
            try
            {
                string query = "sp_servicios_estatus";
                var query_values = new
                {
                    @Un_Id = request.Un_id,
                    @folio_cot = request.folio_cot,
                    @statusnew = request.statusnew,
                    @UserId = request.UserId,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<CotizacionesResponse>(query, query_values, commandType: CommandType.StoredProcedure);
                resultado.nofolio   = request.folio_cot;
                resultado.statusnew = request.statusnew;
                if (resultado.statusnew == 5)
                {
                    // mandar correo de autorizacion
                    try
                    {
                        string email = "ivangiancarlo@hotmail.com;alberto.thomae@hotmail.com";
                        int? folio_cot = request.folio_cot;
                        string operation = "Prueba";
                        EmailUtilities.SendEmail(_connection, new EmailInfo()
                        {
                            EmailAddress = email,
                            Cotizacion = folio_cot,
                            Subject = $"Sistema Integral Fransun - {operation}",
                            Notas = "",
                            Titulo = operation,
                            Asesor = request.IDAsesor ?? "-",
                            Cliente = request.Cliente ?? "-",
                            Estado = request.status ?? "-",
                            Sucursal = request.Sucursal ?? "-",
                            Unidad = request.Unidad ?? "-",
                            Descripcion = operation,
                            LinkPortalApprove = $"{request.href}/Approve/{folio_cot}",
                            LinkPortalPause   = $"{request.href}/Pause/{folio_cot}",
                        });
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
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
