using System;
using System.Text;
using SelectPdf;

namespace GF.NombreDelProyecto.Data.Models.Requerimientos
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Requerimientos;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;

    public class Requerimientos
    {
        public string? Tipo_Serv_COt { get; set; }

        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public Requerimientos(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public Requerimientos()
        {
            repository = new ComunesRepository();
        }

        //convert(varchar, FechaReq, 103)

        public RequerimientosResponse[] GetRequerimientos(DateFilter filter)
        {
            RequerimientosResponse[] acciones = null;

            try
            {
                string query = "select ReqID, SucursalID, FechaReq , Tipo, Estado, MontoTotal,PedidoID, AsesorID from Req_Suc_MST WHERE Un_Id=2";
                acciones = _connection.Query<RequerimientosResponse>(query).ToArray();
                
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

        public RequerimientosGet Get(string? ReqID)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosGet requerimiento = null;

            try
            {
                string query = "EXEC sp_req_suc_mst_obtiene 2, '" + ReqID+"'";
                requerimiento = _connection.Query<RequerimientosGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return requerimiento;
        }

        
        public ResultadoResponse Save(RequerimientosRequest request)
        {
            ResultadoResponse resultado = null;
            try
            {
                if (request.ReqID == null)
                {
                    string query_insert = "sp_Req_Suc_MST_insert";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                        @IDSucursal = request.SucursalID,
                        @Tipo = request.Tipo,
                        @FechaReq = request.FechaReq,
                        @Estado = request.Estado,
                        @Cubierto = request.Cubierto,
                        @FechaCubierto = request.FechaCubierto,
                        @MontoTotal = 0,
                        @PedidoID = "",
                        @AsesorID = 1,
                        @UserId=1,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string query_update = "sp_Req_Suc_MST_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @ReqID = request.ReqID,
                        @SucursalID = request.SucursalID,
                        @FechaReq = request.FechaReq.ToString("yyyyMMdd"),
                        @Estado = request.Estado,
                        @Tipo = request.Tipo,
                        @Cubierto = request.Cubierto,
                        //@FechaCubierto = request.FechaCubierto.ToString("yyyyMMdd"),
                        @MontoTotal = request.MontoTotal,
                        @PedidoID = request.PedidoID,
                        @AsesorID = request.AsesorId,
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

        /*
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

        public RequerimientosGet Get(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosGet cotizacion = null;

            try
            {
                string query = "EXEC sp_servicios_obtiene " + Un_id + ", " + Nofolio;
                cotizacion = _connection.Query<RequerimientosGet>(query).First();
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

        public RequerimientosActividades[] GetActividades(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosActividades[] actividades = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_listado " + Un_id + ", " + Nofolio;
                actividades = _connection.Query<RequerimientosActividades>(query).ToArray();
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

        public RequerimientosRefacciones[] GetRefacciones(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosRefacciones[] refacciones = null;

            try
            {
                string query = "EXEC sp_servicios_actividad_refa_listado " + Un_id + ", " + Nofolio;
                refacciones = _connection.Query<RequerimientosRefacciones>(query).ToArray();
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
        public RequerimientosSeguimiento GetSeguimiento(int? Un_id, int? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosSeguimiento seguimiento = null;

            try
            {
                string query = "EXEC sp_servicios_seguimiento " + Un_id + ", " + Nofolio;
                seguimiento = _connection.Query<RequerimientosSeguimiento>(query).First();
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
        public RequerimientosResponse PDF(RequerimientosRequest request)
        {
            SqlConnection _connection = this.GetConnection();
            RequerimientosResponse response = new RequerimientosResponse();
            RequerimientosPDF[] reporte = null;

            try
            {
                string query = "EXEC sp_servicios_reporte " + request.Un_id + ", " + request.folio_cot + ", 1";
                reporte = _connection.Query<RequerimientosPDF>(query).ToArray();
                response.pdf_path = "documentos/temp/cotizacion_" + request.folio_cot + ".pdf";

                string path = $"{Directory.GetCurrentDirectory()}\\wwwroot\\documentos\\pdf_cotizacion.html";
                StringBuilder? builderItems = new();
                StringBuilder builder = new();
                builder.Append(System.IO.File.ReadAllText(path));

                float? subtotal = 0;
                string seccion  = "";
                foreach (RequerimientosPDF row in reporte)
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
        */
    }
}
