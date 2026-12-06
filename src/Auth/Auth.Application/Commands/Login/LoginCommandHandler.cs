using Auth.Application.Abstractions.Persistence;
using Auth.Application.Abstractions.Security;
using Auth.Application.Common;
using Auth.Domain.RefreshTokens;
using Auth.Domain.Usuarios;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;

namespace Auth.Application.Commands.Login;

// Público porque AddCqrs (Scrutor) solo registra clases públicas.
public sealed class LoginCommandHandler(
    IUsuarioRepository usuarios,
    IRefreshTokenRepository refreshTokens,
    IPasswordVerifier passwordVerifier,
    ITokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<LoginCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var usuario = await usuarios
            .ObtenerPorCorreoAsync(Usuario.NormalizarCorreo(command.Correo), cancellationToken)
            .ConfigureAwait(false);

        // Se verifica aunque el usuario no exista (tiempo constante).
        if (!passwordVerifier.Verificar(usuario, command.Password) || usuario is null)
        {
            return AuthErrors.CredencialesInvalidas;
        }

        var acceso = tokenGenerator.GenerarAcceso(usuario);
        var refresh = tokenGenerator.GenerarRefresh();
        refreshTokens.Agregar(RefreshToken.Emitir(
            tokenGenerator.Hashear(refresh), usuario.Id, Guid.CreateVersion7(), timeProvider.GetUtcNow()));

        await unitOfWork.GuardarAsync(cancellationToken).ConfigureAwait(false);

        return Result<TokenResponse>.Success(new TokenResponse(acceso.Valor, refresh, acceso.ExpiraEn));
    }
}
