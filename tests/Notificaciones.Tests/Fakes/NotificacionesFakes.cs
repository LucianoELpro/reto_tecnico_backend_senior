using BuildingBlocks.Application.Results;
using Notificaciones.Application.Abstractions;
using Notificaciones.Domain.Cargas;
using Notificaciones.Domain.Correos;

namespace Notificaciones.Tests.Fakes;

public sealed class FakeEnviador : IEnviadorCorreo
{
    private int _enviados;

    public int Enviados => _enviados;

    public List<Correo> Correos { get; } = [];

    public Task EnviarAsync(Correo correo, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _enviados);
        lock (Correos)
        {
            Correos.Add(correo);
        }

        return Task.CompletedTask;
    }
}

internal sealed class FakeRegistro : IRegistroEnvios
{
    public HashSet<Guid> Enviados { get; } = [];

    public Task<bool> YaEnviadoAsync(Guid messageId, CancellationToken cancellationToken) => Task.FromResult(Enviados.Contains(messageId));

    public Task RegistrarAsync(Guid messageId, long idCarga, Correo correo, CancellationToken cancellationToken)
    {
        Enviados.Add(messageId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeTrazabilidad : ITrazabilidadCarga
{
    public List<EstadoCarga> Estados { get; } = [];

    public Result Respuesta { get; set; } = Result.Success();

    public Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken)
    {
        Estados.Add(nuevo);
        return Task.FromResult(Respuesta);
    }
}
