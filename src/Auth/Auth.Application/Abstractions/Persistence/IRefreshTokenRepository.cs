using Auth.Domain.RefreshTokens;

namespace Auth.Application.Abstractions.Persistence;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObtenerPorHashAsync(string tokenHash, CancellationToken cancellationToken);

    void Agregar(RefreshToken token);

    Task RevocarFamiliaAsync(Guid familiaId, DateTimeOffset ahora, CancellationToken cancellationToken);
}
