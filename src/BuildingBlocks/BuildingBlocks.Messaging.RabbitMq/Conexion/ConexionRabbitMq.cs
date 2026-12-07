using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace BuildingBlocks.Messaging.RabbitMq.Conexion;

internal sealed class ConexionRabbitMq(IOptions<RabbitMqOptions> options, IHostEnvironment environment) : IAsyncDisposable
{
    private readonly SemaphoreSlim _candado = new(1, 1);
    private IConnection? _conexion;

    public bool EstaAbierta => _conexion?.IsOpen == true;

    public async Task<IConnection> ObtenerAsync(CancellationToken cancellationToken)
    {
        if (_conexion is { IsOpen: true })
        {
            return _conexion;
        }

        await _candado.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_conexion is { IsOpen: true })
            {
                return _conexion;
            }

            var o = options.Value;
            var factory = new ConnectionFactory
            {
                HostName = o.Host,
                Port = o.Puerto,
                UserName = o.Usuario,
                Password = o.Password,
                VirtualHost = o.VirtualHost,
                ClientProvidedName = environment.ApplicationName,
                AutomaticRecoveryEnabled = true,
            };

            if (_conexion is not null)
            {
                await _conexion.DisposeAsync().ConfigureAwait(false);
            }

            _conexion = await factory.CreateConnectionAsync(cancellationToken).ConfigureAwait(false);

            var canal = await _conexion.CreateChannelAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            await using (canal.ConfigureAwait(false))
            {
                await Topologia.DeclararAsync(canal, cancellationToken).ConfigureAwait(false);
            }

            return _conexion;
        }
        finally
        {
            _candado.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_conexion is not null)
        {
            await _conexion.DisposeAsync().ConfigureAwait(false);
        }

        _candado.Dispose();
    }
}
