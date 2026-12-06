using System.Text.Json;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Messaging;
using Control.Application.Abstractions.Persistence;
using Control.Application.Common;
using Control.Domain.Cargas;
using Control.Infrastructure.DependencyInjection;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using RabbitMQ.Client;
using TestSupport;

namespace Control.Tests.Infrastructure;

public sealed class RabbitControl : IAsyncLifetime
{
    public RabbitMqReto Rabbit { get; } = new();

    public async ValueTask InitializeAsync() => await Rabbit.IniciarAsync();

    public ValueTask DisposeAsync() => Rabbit.DisposeAsync();
}

/// <summary>Toda la infraestructura real de Control (registro DI incluido) contra PostgreSQL y RabbitMQ en contenedores.</summary>
public sealed class OutboxPublisherTests(ControlDb db, RabbitControl rabbit) : IClassFixture<RabbitControl>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task OutboxPublisher_MensajePendiente_LoPublicaYMarcaPublicado()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(
        [
            new("ConnectionStrings:Control", db.CadenaControl),
            new("SeaweedFs:UrlFiler", "http://127.0.0.1:1"),
            .. rabbit.Rabbit.Configuracion(),
        ]);
        builder.Services.AddControlInfrastructure(builder.Configuration);
        using var host = builder.Build();

        // Lo que hace el caso de uso: la carga y su mensaje en un mismo guardado.
        var messageId = Guid.CreateVersion7();
        await using (var scope = host.Services.CreateAsyncScope())
        {
            var carga = CargaArchivo.Crear("outbox.xlsx", 10, "outbox@reto.local", DateTimeOffset.UtcNow);
            scope.ServiceProvider.GetRequiredService<ICargaRepository>().Agregar(carga);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().GuardarAsync(Ct);
            scope.ServiceProvider.GetRequiredService<IOutbox>().Agregar(CargaRegistradaMensaje.RoutingKey, new MessageEnvelope<CargaRegistradaMensaje>(
                messageId, "corr-outbox", CargaRegistradaMensaje.RoutingKey, DateTimeOffset.UtcNow,
                new CargaRegistradaMensaje(carga.Id, "seaweed://cargas/1/outbox.xlsx", "outbox@reto.local")));
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().GuardarAsync(Ct);
        }

        await host.StartAsync(Ct);
        var recibido = await EsperarMensajeAsync("carga_masiva");
        await host.StopAsync(Ct);

        recibido.ShouldNotBeNull();
        recibido.BasicProperties.MessageId.ShouldBe(messageId.ToString());
        recibido.BasicProperties.CorrelationId.ShouldBe("corr-outbox");
        JsonSerializer.Deserialize<CargaRegistradaMensaje>(recibido.Body.Span, MessageJson.Options)!
            .RutaArchivo.ShouldBe("seaweed://cargas/1/outbox.xlsx");

        await using var conexion = new NpgsqlConnection(db.CadenaControl);
        (await conexion.QuerySingleAsync<DateTimeOffset?>("SELECT publicado_en FROM control.outbox WHERE id = @messageId", new { messageId }))
            .ShouldNotBeNull();
    }

    private async Task<BasicGetResult?> EsperarMensajeAsync(string cola)
    {
        var factory = new ConnectionFactory
        {
            HostName = rabbit.Rabbit.Host,
            Port = rabbit.Rabbit.Puerto,
            UserName = RabbitMqReto.Usuario,
            Password = rabbit.Rabbit.Password,
        };
        await using var conexion = await factory.CreateConnectionAsync(Ct);
        await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);

        for (var i = 0; i < 60; i++)
        {
            try
            {
                var resultado = await canal.BasicGetAsync(cola, autoAck: true, Ct);
                if (resultado is not null)
                {
                    return resultado;
                }
            }
            catch (RabbitMQ.Client.Exceptions.OperationInterruptedException)
            {
                // La cola aún no existe: el servicio la declara al conectarse.
                return await EsperarMensajeAsync(cola);
            }

            await Task.Delay(250, Ct);
        }

        return null;
    }
}
