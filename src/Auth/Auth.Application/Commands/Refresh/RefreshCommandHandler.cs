using Auth.Application.Abstractions.Persistence;
using Auth.Application.Abstractions.Security;
using Auth.Application.Common;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;

namespace Auth.Application.Commands.Refresh;

public sealed class RefreshCommandHandler(
    IUsuarioRepository usuarios,
    IRefreshTokenRepository refreshTokens,
    ITokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<RefreshCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> HandleAsync(RefreshCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var ahora = timeProvider.GetUtcNow();
        var actual = await refreshTokens
            .ObtenerPorHashAsync(tokenGenerator.Hashear(command.RefreshToken), cancellationToken)
            .ConfigureAwait(false);

        if (actual is null)
        {
            return AuthErrors.RefreshInvalido;
        }

        if (actual.FueRevocado)
        {
            // Reutilizaron un token ya rotado: lo robaron. Cae toda la cadena, también la del dueño legítimo.
            await refreshTokens.RevocarFamiliaAsync(actual.FamiliaId, ahora, cancellationToken).ConfigureAwait(false);
            return AuthErrors.RefreshInvalido;
        }

        if (!actual.EstaActivo(ahora))
        {
            return AuthErrors.RefreshInvalido; // vencido
        }

        var usuario = await usuarios.ObtenerPorIdAsync(actual.UsuarioId, cancellationToken).ConfigureAwait(false);
        if (usuario is null)
        {
            return AuthErrors.RefreshInvalido;
        }

        var nuevoRefresh = tokenGenerator.GenerarRefresh();
        refreshTokens.Agregar(actual.Rotar(tokenGenerator.Hashear(nuevoRefresh), ahora));
        var acceso = tokenGenerator.GenerarAcceso(usuario);

        try
        {
            await unitOfWork.GuardarAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ConcurrencyConflictException)
        {
            // Dos peticiones rotaron el mismo token a la vez (p. ej. dos pestañas): gana la primera.
            return AuthErrors.RefreshInvalido;
        }

        return Result<TokenResponse>.Success(new TokenResponse(acceso.Valor, nuevoRefresh, acceso.ExpiraEn));
    }
}
