namespace GF.NombreDelProyecto.Data.Models;

public sealed record DateFilter
{
    public string? StartDate { get; init; }
    public string? EndDate { get; init; }
}
