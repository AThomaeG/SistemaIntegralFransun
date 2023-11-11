using Microsoft.Data.SqlClient;
using System.Net;
using Dapper;
using System.Data;

namespace GF.NombreDelProyecto.Data.Repositories
{
    public class ComunesRepository
    {
        string Log_Donde = Dns.GetHostName();
        private readonly SqlConnection _connection;

        public void Exception(SqlConnection conn, Exception exception)
        {
            string Mensaje = exception.Message;
            string Source = exception.Source;
            string InnerException = (exception.InnerException == null ? "" : exception.InnerException.ToString());
            string TargetSite = (exception.InnerException == null ? "" : exception.TargetSite.ToString());
            string Full = exception.ToString();

            string query = "SP_L_ErrOcd";
            var query_values = new
            {
                @Mensaje_ErroCodigo = Mensaje,
                @Source_ErrorCodigo = Source,
                @InnerException_ErrorCodigo = InnerException,
                @TargetSite_ErrorCodigo = TargetSite,
                @Full_ErrorCodigo = Full,
                @Donde_ErrorCodigo = Log_Donde
            };
            conn.Query(query, query_values, commandType: CommandType.StoredProcedure);
        }

        public void Insert(SqlConnection conn, string Query, string Log_Quien, string Log_Donde)
        {
            string insert = "INSERT INTO [dbo].[TL_SP] ([Exec_LogSp],[Log_Quien],[Log_Donde]) VALUES ('" + Query + "','" + Log_Quien + "','" + Log_Donde + "')";
            conn.Query(insert);
        }
    }
}
