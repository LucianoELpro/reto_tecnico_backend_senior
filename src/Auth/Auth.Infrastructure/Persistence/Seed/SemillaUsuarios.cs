using Auth.Domain.Usuarios;
using Auth.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Auth.Infrastructure.Persistence.Seed;

internal sealed partial class SemillaUsuarios(
    AuthDbContext db,
    PasswordVerifier passwords,
    IOptions<SemillaOptions> options,
    ILogger<SemillaUsuarios> logger)
{
    public async Task EjecutarAsync(CancellationToken cancellationToken)
    {
        var semilla = options.Value;
        if (!semilla.Habilitada || await db.Usuarios.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        db.Usuarios.AddRange(
            new Usuario("cargador@reto.local", passwords.Hashear(semilla.PasswordCargador), [Permisos.CargasCrear]),
            new Usuario("lector@reto.local", passwords.Hashear(semilla.PasswordLector), []));

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        UsuariosCreados(logger, 2);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Semilla: {Cantidad} usuarios de demostración creados")]
    private static partial void UsuariosCreados(ILogger logger, int cantidad);
}
