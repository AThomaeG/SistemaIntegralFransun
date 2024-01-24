using System;
using System.Text;
using SelectPdf;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesServ
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.RefaccionesServ;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;
    using Azure;
    using GF.NombreDelProyecto.Data.Models.Clientes;
    using GF.NombreDelProyecto.Data.Models.Sucursales;
    using Microsoft.Win32;

    public class RefaccionesServ
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public RefaccionesServ(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public RefaccionesServ()
        {
            repository = new ComunesRepository();
        }

        public RefaccionesServResponse[] GetRefaccionesServ(DateFilter filter)
        {
            RefaccionesServResponse[] acciones = null;

            try
            {
                string query = "EXEC sp_refacciones_listado 2, 0, '" + filter.StartDate + "', '" + filter.EndDate + "', 0";
                acciones = _connection.Query<RefaccionesServResponse>(query).ToArray();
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
        public ResultadoResponse Save(RefaccionesServRequest request)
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
                        @Status_COt = 1,
                        @Depto = "",
                        @OT_Ref = "",
                        @ReqTOT = 0,
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = 1,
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
                        @Depto = "",
                        @ReqFactura = request.Requiere_factura,
                        @Note = "",
                        @UserId = 1,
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

        public RefaccionesServGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RefaccionesServGet refaccionesserv = null;

            try
            {
                string query = "EXEC sp_refacciones_obtiene " + Un_id + ", " + Nofolio;
                refaccionesserv = _connection.Query<RefaccionesServGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refaccionesserv;
        }

        public RefaccionesServActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RefaccionesServActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<RefaccionesServActividades>(query).ToArray();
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

        public RefaccionesServRefacciones[] GetRefacciones(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RefaccionesServRefacciones[] refacciones = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_refa_listado " + Un_id + ", " + Nofolio;
                refacciones = _connection.Query<RefaccionesServRefacciones>(query).ToArray();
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
        public RefaccionesServSeguimiento GetSeguimiento(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RefaccionesServSeguimiento seguimiento = null;

            try
            {
                string query = "EXEC sp_servicios_seguimiento " + Un_id + ", " + Nofolio;
                seguimiento = _connection.Query<RefaccionesServSeguimiento>(query).First();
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
        public RefaccionesServResponse PDF(RefaccionesServRequest request)
        {
            SqlConnection _connection = this.GetConnection();
            RefaccionesServResponse response = new RefaccionesServResponse();
            RefaccionesServPDF[] reporte = null;

            try
            {
                string query = "EXEC sp_servicios_reporte " + request.Un_id + ", " + request.folio_cot + ", 1";
                reporte = _connection.Query<RefaccionesServPDF>(query).ToArray();
                response.pdf_path = "documentos/temp/refaccionesserv_" + request.folio_cot + ".pdf";

                string path = $"{Directory.GetCurrentDirectory()}\\wwwroot\\documentos\\pdf_refaccionesserv.html";
                StringBuilder? builderItems = new();
                StringBuilder builder = new();
                builder.Append(System.IO.File.ReadAllText(path));

                float? subtotal = 0;
                string seccion  = "";
                foreach (RefaccionesServPDF row in reporte)
                {
                    if (row.seccion == "ENCABEZADO")
                    {
                        builder.Replace("{{empresa_nombre}}", row.empresa_nombre);
                        builder.Replace("{{empresa_direccion}}", row.empresa_direccion);
                        builder.Replace("{{empresa_rfc}}", row.empresa_rfc);
                        builder.Replace("{{empresa_correo}}", row.empresa_correo);

                        builder.Replace("{{folio}}", row.folio);
                        builder.Replace("{{usuario_nombre}}", row.usuario_nombre);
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

        public RefaccionesServResponse SetEstatus(RefaccionesServRequest request)
        {
            RefaccionesServResponse resultado = null;
            try
            {
                string query = "sp_servicios_estatus";
                var query_values = new
                {
                    @Un_Id = request.Un_id,
                    @folio_cot = request.folio_cot,
                    @statusnew = request.statusnew,
                    @UserId = 1,
                    @Error = 0
                };
                resultado = _connection.QueryFirstOrDefault<RefaccionesServResponse>(query, query_values, commandType: CommandType.StoredProcedure);
                resultado.nofolio   = request.folio_cot;
                resultado.statusnew = request.statusnew;
                if (resultado.statusnew == 5)
                {
                    // mandar correo de autorizacion
                    try
                    {
                        string email = "vlnieto@hotmail.com";
                        int? folio_cot = request.folio_cot;
                        string operation = "Prueba";/*
                        EmailUtilities.SendEmail(_connection, new EmailInfo()
                        {
                            EmailAddress = email,
                            Cotizacion = folio_cot,
                            Subject = $"Sistema Integral Fransun - {operation}",
                            Notas = "",
                            Titulo = operation,
                            Asesor = "Asesor", // registro.SellManagerCode ?? "-"
                            Cliente = "Cliente",
                            Estado = "Estado",
                            Sucursal = "Sucursal",
                            Unidad = "Unidad",
                            Descripcion = operation,
                            LinkPortalApprove = $"{request.href}/Approve/{folio_cot}",
                            LinkPortalPause   = $"{request.href}/Pause/{folio_cot}",
                        });*/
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
