using Auth.Application.Abstractions.Persistence;
using Auth.Domain.RefreshTokens;

namespace Auth.Tests.Fakes;

internal sealed class FakeRefreshTokenRepository : IRefreshTokenRepository
{
    public List<RefreshToken> Tokens { get; } = [];

    public List<Guid> FamiliasRevocadas { get; } = [];

    public Task<RefreshToken?> ObtenerPorHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        Task.FromResult(Tokens.FirstOrDefault(t => t.TokenHash == tokenHash));

    public void Agregar(RefreshToken token) => Tokens.Add(token);

    public Task RevocarFamiliaAsync(Guid familiaId, DateTimeOffset ahora, CancellationToken cancellationToken)
    {
        FamiliasRevocadas.Add(familiaId);
        foreach (var token in Tokens.Where(t => t.FamiliaId == familiaId))
        {
            token.Revocar(ahora);
        }

        return Task.CompletedTask;
    }
}
