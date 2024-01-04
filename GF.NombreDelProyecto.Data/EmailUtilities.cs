namespace Ener.Cotizaciones.Data;

using Ener.Cotizaciones.Data.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Reflection;
using System.Text;

public static class EmailUtilities
{
    private const string CommandQuery = "[msdb].[dbo].[sp_send_dbmail]";
    private const string EmailFormat = "HTML";
    private const string ProfileName = "SERWEBPROD1";
    private const string Importance  = "Normal";
    private const string Sensitivity = "Normal";

    public static string GetEmailNotificationBody(in EmailInfo info)
    {
        string? path = $"{Directory.GetCurrentDirectory()}\\wwwroot\\templates\\notificacion.html";
        string body = System.IO.File.ReadAllText(path);
        StringBuilder builder = new(body);

        builder.Replace("{{Descripcion}}", info.Descripcion);
        builder.Replace("{{Cotizacion}}", info.Cotizacion.ToString());
        builder.Replace("{{Unidad}}", info.Unidad);
        builder.Replace("{{Sucursal}}", info.Sucursal);
        builder.Replace("{{Estado}}", info.Estado);
        builder.Replace("{{Cliente}}", info.Cliente);
        builder.Replace("{{Asesor}}", info.Asesor);
        builder.Replace("{{Titulo}}", info.Titulo);
        builder.Replace("{{Notas}}", info.Notas);
        builder.Replace("{{LinkPortalApprove}}", $"{info.LinkPortalApprove}");
        builder.Replace("{{LinkPortalPause}}", $"{info.LinkPortalPause}");

        return builder.ToString();
    }
    
    public static void SendEmail(SqlConnection connection, in EmailInfo info)
    {
        SqlCommand command = new (CommandQuery, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        string body = GetEmailNotificationBody(info);

        command.Parameters.AddWithValue("@profile_name", ProfileName);
        command.Parameters.AddWithValue("@recipients", info.EmailAddress);
        command.Parameters.AddWithValue("@subject", info.Subject);
        command.Parameters.AddWithValue("@body", body);
        command.Parameters.AddWithValue("@importance", Importance);
        command.Parameters.AddWithValue("@body_format", EmailFormat);
        command.Parameters.AddWithValue("@sensitivity", Sensitivity);

        try
        {
            command.ExecuteNonQuery();
        }
        catch
        {
            throw;
        }
    }
}