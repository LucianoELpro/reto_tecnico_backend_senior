using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace TestSupport;

/// <summary>Mailpit real: SMTP que atrapa los correos y una API HTTP para consultarlos.</summary>
public sealed class MailpitReto : IAsyncDisposable
{
    private readonly IContainer _contenedor = new ContainerBuilder("axllent/mailpit:v1.34.1")
        .WithPortBinding(1025, true)
        .WithPortBinding(8025, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(8025).ForPath("/livez")))
        .Build();

    public string Host => _contenedor.Hostname;

    public int PuertoSmtp => _contenedor.GetMappedPublicPort(1025);

    public Uri UrlApi => new($"http://{_contenedor.Hostname}:{_contenedor.GetMappedPublicPort(8025)}/");

    public Task IniciarAsync(CancellationToken ct = default) => _contenedor.StartAsync(ct);

    public ValueTask DisposeAsync() => _contenedor.DisposeAsync();
}
