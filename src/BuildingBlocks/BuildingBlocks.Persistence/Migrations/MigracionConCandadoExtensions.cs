using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Migrations;

public static class MigracionConCandadoExtensions
{
    /// <summary>
    /// Aplica las migraciones pendientes tomando antes un <c>pg_advisory_lock</c> de PostgreSQL.
    /// Si arrancan varias réplicas a la vez, solo una migra; las demás esperan y luego no encuentran nada pendiente.
    /// </summary>
    public static async Task MigrarConCandadoAsync(this DbContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var candado = CalcularCandado(context.GetType().FullName!);
        var database = context.Database;

        // El candado es de sesión: hay que mantener abierta la MISMA conexión durante toda la migración.
        await database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await database.ExecuteSqlAsync($"SELECT pg_advisory_lock({candado})", cancellationToken).ConfigureAwait(false);
            try
            {
                await database.MigrateAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                await database.ExecuteSqlAsync($"SELECT pg_advisory_unlock({candado})", CancellationToken.None).ConfigureAwait(false);
            }
        }
        finally
        {
            await database.CloseConnectionAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Número estable por DbContext (string.GetHashCode cambia en cada proceso, no sirve).</summary>
    private static long CalcularCandado(string nombre) =>
        BinaryPrimitives.ReadInt64BigEndian(SHA256.HashData(Encoding.UTF8.GetBytes(nombre)));
}
