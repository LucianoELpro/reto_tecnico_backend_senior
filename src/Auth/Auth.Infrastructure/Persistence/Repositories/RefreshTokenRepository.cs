using Auth.Application.Abstractions.Persistence;
using Auth.Domain.RefreshTokens;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

internal sealed class RefreshTokenRepository(AuthDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> ObtenerPorHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public void Agregar(RefreshToken token) => db.RefreshTokens.Add(token);

    public Task RevocarFamiliaAsync(Guid familiaId, DateTimeOffset ahora, CancellationToken cancellationToken) =>
        db.RefreshTokens
            .Where(t => t.FamiliaId == familiaId && t.RevocadoEn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, ahora), cancellationToken);
}
