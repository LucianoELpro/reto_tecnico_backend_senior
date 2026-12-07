namespace CargaMasiva.Infrastructure.Persistence.Tablas;

internal sealed class CargaPeriodo
{
    public long Id { get; set; }

    public long IdCarga { get; set; }

    public string Periodo { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public DateTimeOffset CreadoEn { get; set; }
}

internal sealed class Producto
{
    public long Id { get; set; }

    public string CodigoProducto { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public string Periodo { get; set; } = string.Empty;

    public long IdCarga { get; set; }

    public DateTimeOffset CreadoEn { get; set; }
}

internal sealed class StagingFila
{
    public long IdCarga { get; set; }

    public int NumeroFila { get; set; }

    public string Periodo { get; set; } = string.Empty;

    public string CodigoProducto { get; set; } = string.Empty;

    public string NombreProducto { get; set; } = string.Empty;

    public decimal Precio { get; set; }
}

internal sealed class RegistroFallido
{
    public long Id { get; set; }

    public long IdCarga { get; set; }

    public int NumeroFila { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string Datos { get; set; } = "{}";
}

internal sealed class ResumenCarga
{
    public long IdCarga { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public int Leidas { get; set; }

    public int Validas { get; set; }

    public int Invalidas { get; set; }

    public int Vacias { get; set; }

    public int? Insertadas { get; set; }

    public int? Existentes { get; set; }
}
