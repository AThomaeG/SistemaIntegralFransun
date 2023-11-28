namespace GF.NombreDelProyecto.Data.Models;

public sealed record DateFilter
{
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
