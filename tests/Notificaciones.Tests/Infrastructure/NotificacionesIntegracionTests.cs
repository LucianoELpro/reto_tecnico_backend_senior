using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Application.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notificaciones.Application.Abstractions;
using Notificaciones.Application.Common;
using Notificaciones.Application.DependencyInjection;
using Notificaciones.Domain.Correos;
using Notificaciones.Infrastructure.DependencyInjection;
using Notificaciones.Tests.Fakes;
using RabbitMQ.Client;
using TestSupport;

namespace Notificaciones.Tests.Infrastructure;

public sealed class Contenedores : IAsyncLifetime
{
    public RabbitMqReto Rabbit { get; } = new();

    public MailpitReto Mailpit { get; } = new();

    public async ValueTask InitializeAsync() => await Task.WhenAll(Rabbit.IniciarAsync(), Mailpit.IniciarAsync());

    public async ValueTask DisposeAsync()
    {
        await Rabbit.DisposeAsync();
        await Mailpit.DisposeAsync();
    }
}

public sealed class NotificacionesIntegracionTests(NotificacionesDb db, Contenedores c) : IClassFixture<Contenedores>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private IHost CrearWorker(Action<IServiceCollection>? ajustar = null)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(
        [
            new("ConnectionStrings:Notificaciones", db.CadenaNotificaciones),
            new("Smtp:Host", c.Mailpit.Host),
            new("Smtp:Puerto", c.Mailpit.PuertoSmtp.ToString(CultureInfo.InvariantCulture)),
            new("Smtp:Remitente", "no-responder@reto.local"),
            .. c.Rabbit.Configuracion(),
        ]);
        builder.Services.AddNotificacionesApplication();
        builder.Services.AddNotificacionesInfrastructure(builder.Configuration);
        ajustar?.Invoke(builder.Services);
        return builder.Build();
    }

    private ConnectionFactory Fabrica() => new()
    {
        HostName = c.Rabbit.Host,
        Port = c.Rabbit.Puerto,
        UserName = RabbitMqReto.Usuario,
        Password = c.Rabbit.Password,
    };

    private async Task EsperarConsumidorAsync()
    {
        await using var conexion = await Fabrica().CreateConnectionAsync(Ct);
        for (var i = 0; i < 100; i++)
        {
            await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);
            try
            {
                if (await canal.ConsumerCountAsync("notificaciones", Ct) > 0)
                {
                    return;
                }
            }
            catch (RabbitMQ.Client.Exceptions.OperationInterruptedException)
            {
            }

            await Task.Delay(100, Ct);
        }

        throw new TimeoutException("El worker no empezó a escuchar la cola notificaciones.");
    }

    private async Task PublicarAsync(Guid messageId, long idCarga)
    {
        await using var conexion = await Fabrica().CreateConnectionAsync(Ct);
        await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);
        var cuerpo = JsonSerializer.SerializeToUtf8Bytes(
            new CargaFinalizadaMensaje(idCarga, "ana@reto.local", DateTimeOffset.UtcNow, "Finalizado", "200 insertados"), MessageJson.Options);
        await canal.BasicPublishAsync(
            "cargas.topic",
            "carga.finalizada",
            mandatory: false,
            new BasicProperties
            {
                MessageId = messageId.ToString(),
                CorrelationId = "corr-notif",
                Type = "carga.finalizada",
                Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
                Persistent = true,
            },
            cuerpo,
            Ct);
    }

    [Fact]
    public async Task Consumidor_MensajeRepetido_EnviaUnSoloCorreo()
    {
        var idCarga = await db.CrearCargaFinalizadaAsync();
        var enviador = new FakeEnviador();
        using var worker = CrearWorker(s => s.AddSingleton<IEnviadorCorreo>(enviador));
        await worker.StartAsync(Ct);
        await EsperarConsumidorAsync();

        var messageId = Guid.CreateVersion7();
        await PublicarAsync(messageId, idCarga);
        await PublicarAsync(messageId, idCarga);

        for (var i = 0; i < 100 && await db.EstadoAsync(idCarga) != "Notificado"; i++)
        {
            await Task.Delay(200, Ct);
        }

        await Task.Delay(1000, Ct);
        await worker.StopAsync(Ct);

        (await db.EstadoAsync(idCarga)).ShouldBe("Notificado");
        enviador.Enviados.ShouldBe(1);
    }

    [Fact]
    public async Task MailKitEnviador_EnviaElCorreoAlSmtp()
    {
        using var worker = CrearWorker();
        await using var scope = worker.Services.CreateAsyncScope();
        var para = $"prueba-{Guid.NewGuid():N}@reto.local";

        await scope.ServiceProvider.GetRequiredService<IEnviadorCorreo>()
            .EnviarAsync(Correo.Crear(para, "Carga #1 procesada correctamente", "<p>Hola</p>"), Ct);

        using var http = new HttpClient { BaseAddress = c.Mailpit.UrlApi };
        var busqueda = await http.GetFromJsonAsync<JsonElement>($"api/v1/search?query=to:{para}", Ct);
        busqueda.GetProperty("messages_count").GetInt32().ShouldBe(1);
    }
}
