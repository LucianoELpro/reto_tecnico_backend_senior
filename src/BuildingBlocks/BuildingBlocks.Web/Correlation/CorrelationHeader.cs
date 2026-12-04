namespace BuildingBlocks.Web.Correlation;

/// <summary>Nombre del header de correlación. Público porque el Gateway también lo propaga.</summary>
public static class CorrelationHeader
{
    public const string Name = "X-Correlation-Id";
}
