using System;
using System.Text;
using SelectPdf;

namespace GF.NombreDelProyecto.Data.Models.Pedidos
{
    using Dapper;
    using GF.NombreDelProyecto.Data.Models;
    using GF.TransferUtilities.Api;
    using NombreDelProyecto.Data.Repositories;
    using NombreDelProyecto.Data.Models.Pedidos;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Net;
    using System.Text;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using Microsoft.Extensions.Primitives;

    public class Pedidos
    {
      
        string Log_Donde = Dns.GetHostName();
        private readonly ComunesRepository repository;
        private readonly SqlConnection _connection;
        public SqlConnection pConnection;

        public Pedidos(SqlConnection connection)
        {
            _connection = connection;
            pConnection = connection;
        }

        public Pedidos()
        {
            repository = new ComunesRepository();
        }

        //convert(varchar, FechaReq, 103)

        public PedidosResponse[] GetPedidos(DateFilter filter)
        {
            PedidosResponse[] acciones = null;

            try
            {
                string query = "select PedidoID, FechaPed , Tipo, Estado, Colocado,fechaColocacion,MontoTotal, ProveedorID , ProveedorAlmacen from Req_Ped_MST WHERE Un_Id=2";
              
                acciones = _connection.Query<PedidosResponse>(query).ToArray();
               
            }
            catch (Exception exception)
            {
                //Console.WriteLine("Fallo el query");
                throw exception;
            }
            finally
            {
               // Console.WriteLine("Finally del query");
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

        public PedidosGet Get(string? PedidoID)
        {
            SqlConnection _connection = this.GetConnection();
            PedidosGet Pedidos = null;

            try
            {
                string query = "EXEC sp_Req_Ped_MST_obtiene 2, '" + PedidoID+"'";
                Pedidos = _connection.Query<PedidosGet>(query).First();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return Pedidos;
        }

        
        public ResultadoResponse Save(PedidosRequest request)
        {
            ResultadoResponse resultado = null;
            try
            {
                string FechaPed = "";
                if (request.FechaPed.ToString("yyyyMMdd") != "00010101") {
                    FechaPed = request.FechaPed.ToString("yyyyMMdd");
                }

                if (request.PedidoID == null || (request.PedidoID==""))
                {
                    string query_insert = "sp_Req_Ped_MST_inserta";
                    var query_values_insert = new
                    {
                        @Un_Id = 2,
                       // @SucursalID = request.SucursalID,
                        @FechaPed = FechaPed,
                        @Tipo = request.Tipo,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen =request.ProveedorAlmacen,
                        @UserId = request.UserId,
                        @Error = 0
                    };
                    resultado = _connection.QueryFirstOrDefault<ResultadoResponse>(query_insert, query_values_insert, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    string FechaColocacion = "";
                    if (request.FechaColocacion.ToString("yyyyMMdd") != "00010101")
                    {
                        FechaColocacion = request.FechaColocacion.ToString("yyyyMMdd");
                    }

                    string query_update = "sp_Req_Ped_MST_update";
                    var query_values_update = new
                    {
                        @Un_Id = 2,
                        @PedidoID = request.PedidoID,
                       // @ReqID = request.ReqID,
                        //@SucursalID = request.SucursalID,
                        @FechaPed = FechaPed,
                        @Estado = request.Estado,
                        @Tipo = request.Tipo,
                        @Colocado = request.Colocado,
                        @FechaColocacion = FechaColocacion,
                        @MontoTotal = request.MontoTotal,
                        @ProveedorId = request.ProveedorId,
                        @ProveedorAlmacen = request.ProveedorAlmacen,
                        @UserId = request.UserId,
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
        */
        public PedidosRefacciones[] GetRefaccionesPed(int? Un_id, string? Nofolio)
        {
            SqlConnection _connection = this.GetConnection();
            PedidosRefacciones[] refaccionesPed = null;

            try
            {
                string query = "EXEC sp_Req_Ped_Det_obtiene " + Un_id + ", '" + Nofolio + "'";
                refaccionesPed = _connection.Query<PedidosRefacciones>(query).ToArray();
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                //_connection?.Dispose();
            }

            return refaccionesPed;
        }
        /*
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
        public ResultadoResponse GenerarPedidosAutomaticos()
        {
            ResultadoResponse resultado = null;
            try
            {
                string query = "EXEC sp_Req_Ped_AUT_inserta  2, 1106 , 22, 0";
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
