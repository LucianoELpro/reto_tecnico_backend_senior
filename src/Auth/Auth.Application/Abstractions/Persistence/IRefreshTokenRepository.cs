using Auth.Domain.RefreshTokens;

namespace Auth.Application.Abstractions.Persistence;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObtenerPorHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Queda pendiente hasta <see cref="IUnitOfWork.GuardarAsync"/>.</summary>
    void Agregar(RefreshToken token);

    /// <summary>Revoca de inmediato todos los tokens activos de la familia (un solo UPDATE).</summary>
    Task RevocarFamiliaAsync(Guid familiaId, DateTimeOffset ahora, CancellationToken cancellationToken);
}
