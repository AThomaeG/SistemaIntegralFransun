using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ener.Cotizaciones.Data.Models;

public sealed record EmailInfo
{
    public string EmailAddress { get; init; }
    public string Subject { get; init; }
    public string Descripcion { get; init; }
    public int? Cotizacion { get; init; }
    public string Unidad { get; init; }
    public string Sucursal { get; init; }
    public string Estado { get; init; }
    public string Cliente { get; init; }
    public string Asesor { get; init; }
    public string Titulo { get; init; }
    public string Notas { get; init; }
    public string? LinkPortalApprove { get; init; }
    public string? LinkPortalPause { get; init; }
}
