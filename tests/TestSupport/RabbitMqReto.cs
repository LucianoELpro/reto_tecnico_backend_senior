using Testcontainers.RabbitMq;

namespace TestSupport;

public sealed class RabbitMqReto : IAsyncDisposable
{
    public const string Usuario = "pruebas";

    private readonly RabbitMqContainer _contenedor;

    public RabbitMqReto() =>
        _contenedor = new RabbitMqBuilder("rabbitmq:4.4.1-management-alpine")
            .WithUsername(Usuario)
            .WithPassword(Password)
            .Build();

    public string Password { get; } = Guid.NewGuid().ToString("N");

    public string Host => _contenedor.Hostname;

    public int Puerto => _contenedor.GetMappedPublicPort(5672);

    public Task IniciarAsync(CancellationToken ct = default) => _contenedor.StartAsync(ct);

    public IEnumerable<KeyValuePair<string, string?>> Configuracion() =>
    [
        new("RabbitMq:Host", Host),
        new("RabbitMq:Puerto", Puerto.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        new("RabbitMq:Usuario", Usuario),
        new("RabbitMq:Password", Password),
    ];

    public ValueTask DisposeAsync() => _contenedor.DisposeAsync();
}
