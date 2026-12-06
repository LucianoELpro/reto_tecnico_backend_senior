using System.Data;
using Dapper;

namespace BuildingBlocks.Persistence.Dapper;

/// <summary>
/// Ajustes de Dapper para PostgreSQL. Npgsql entrega las columnas timestamptz como DateTime (UTC);
/// los contratos usan DateTimeOffset, así que se convierte aquí una sola vez para todas las consultas.
/// </summary>
public static class DapperPostgres
{
    private static int _configurado;

    public static void Configurar()
    {
        if (Interlocked.Exchange(ref _configurado, 1) == 1)
        {
            return;
        }

        // Dapper trae su propio mapeo de DateTimeOffset y con él ignora los handlers: se quita primero.
        SqlMapper.RemoveTypeMap(typeof(DateTimeOffset));
        SqlMapper.RemoveTypeMap(typeof(DateTimeOffset?));
        SqlMapper.AddTypeHandler(new DateTimeOffsetHandler());
    }

    private sealed class DateTimeOffsetHandler : SqlMapper.TypeHandler<DateTimeOffset>
    {
        public override DateTimeOffset Parse(object value) => value switch
        {
            DateTimeOffset dto => dto,
            DateTime dt => new DateTimeOffset(DateTime.SpecifyKind(dt, DateTimeKind.Utc)),
            _ => throw new DataException($"No se puede convertir {value.GetType().Name} a DateTimeOffset."),
        };

        public override void SetValue(IDbDataParameter parameter, DateTimeOffset value) =>
            parameter.Value = value.UtcDateTime;
    }
}
