namespace CargaMasiva.Infrastructure.Persistence.Tablas;

// Filas de las tablas del esquema "carga". Solo existen para que EF Core las cree y migre:
// se escriben con procedimientos almacenados y COPY, y se leen con Dapper.

/// <summary>Reserva de un periodo por una carga. Activa → Confirmada (éxito) o Liberada (falló).</summary>
internal sealed class CargaPeriodo
{
    public long Id { get; set; }

    public long IdCarga { get; set; }

    public string Periodo { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public DateTimeOffset CreadoEn { get; set; }
}

/// <summary>Producto consolidado. El código es único en toda la tabla.</summary>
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

/// <summary>Filas válidas de una carga, a la espera de consolidarse en producto.</summary>
internal sealed class StagingFila
{
    public long IdCarga { get; set; }

    public int NumeroFila { get; set; }

    public string Periodo { get; set; } = string.Empty;

    public string CodigoProducto { get; set; } = string.Empty;

    public string NombreProducto { get; set; } = string.Empty;

    public decimal Precio { get; set; }
}

/// <summary>Fila que no entró: inválida (con su motivo) o "Existente" (el código ya estaba).</summary>
internal sealed class RegistroFallido
{
    public long Id { get; set; }

    public long IdCarga { get; set; }

    public int NumeroFila { get; set; }

    public string Motivo { get; set; } = string.Empty;

    /// <summary>Los datos crudos de la fila en JSON, para que el usuario vea qué venía.</summary>
    public string Datos { get; set; } = "{}";
}

/// <summary>
/// Totales de una carga. Leídas/válidas/inválidas/vacías se guardan con el staging;
/// insertadas/existentes los completa la consolidación (nulos = aún no consolidada).
/// </summary>
internal sealed class ResumenCarga
{
    public long IdCarga { get; set; }

    /// <summary>Dueño de la carga (viene en el mensaje). Las consultas solo muestran cargas propias.</summary>
    public string Usuario { get; set; } = string.Empty;

    public int Leidas { get; set; }

    public int Validas { get; set; }

    public int Invalidas { get; set; }

    public int Vacias { get; set; }

    public int? Insertadas { get; set; }

    public int? Existentes { get; set; }
}
