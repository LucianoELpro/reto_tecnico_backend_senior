using System.Globalization;
using System.Text.Json;
using BuildingBlocks.Application.Messaging;
using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Application.Common;
using CargaMasiva.Application.DependencyInjection;
using CargaMasiva.Infrastructure.DependencyInjection;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using TestSupport;

namespace CargaMasiva.Tests.Infrastructure;

public sealed class RabbitCarga : IAsyncLifetime
{
    public RabbitMqReto Rabbit { get; } = new();

    public async ValueTask InitializeAsync() => await Rabbit.IniciarAsync();

    public ValueTask DisposeAsync() => Rabbit.DisposeAsync();
}

/// <summary>El servicio completo (consumidor, procedimientos, COPY, outbox) contra PostgreSQL y RabbitMQ reales.</summary>
public sealed class ConsumidorTests(CargaDb db, RabbitCarga rabbit) : IClassFixture<RabbitCarga>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private IHost CrearServicio(IDescargaArchivos descarga)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(
        [
            new("ConnectionStrings:Carga", db.CadenaCarga),
            new("SeaweedFs:UrlFiler", "http://127.0.0.1:1"),
            new("Outbox:Intervalo", "00:00:00.200"),
            .. rabbit.Rabbit.Configuracion(),
        ]);
        builder.Services.AddCargaMasivaApplication();
        builder.Services.AddCargaMasivaInfrastructure(builder.Configuration);
        builder.Services.AddSingleton(descarga);
        return builder.Build();
    }

    private ConnectionFactory Fabrica() => new()
    {
        HostName = rabbit.Rabbit.Host,
        Port = rabbit.Rabbit.Puerto,
        UserName = RabbitMqReto.Usuario,
        Password = rabbit.Rabbit.Password,
    };

    /// <summary>El servicio declara la cola al conectarse: se espera a que esté escuchando antes de publicar.</summary>
    private async Task EsperarConsumidorAsync()
    {
        await using var conexion = await Fabrica().CreateConnectionAsync(Ct);
        for (var i = 0; i < 100; i++)
        {
            // Un canal por intento: si la cola aún no existe, RabbitMQ cierra el canal.
            await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);
            try
            {
                if (await canal.ConsumerCountAsync("carga_masiva", Ct) > 0)
                {
                    return;
                }
            }
            catch (RabbitMQ.Client.Exceptions.OperationInterruptedException)
            {
            }

            await Task.Delay(100, Ct);
        }

        throw new TimeoutException("El consumidor no empezó a escuchar la cola carga_masiva.");
    }

    private async Task PublicarAsync(Guid messageId, long idCarga)
    {
        await using var conexion = await Fabrica().CreateConnectionAsync(Ct);
        await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);
        var cuerpo = JsonSerializer.SerializeToUtf8Bytes(
            new CargaRegistradaMensaje(idCarga, $"seaweed://cargas/{idCarga}/productos.xlsx", "ana@reto.local"), MessageJson.Options);
        var propiedades = new BasicProperties
        {
            MessageId = messageId.ToString(),
            CorrelationId = "corr-" + idCarga.ToString(CultureInfo.InvariantCulture),
            Type = "carga.registrada",
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
            Persistent = true,
        };
        await canal.BasicPublishAsync("cargas.topic", "carga.registrada", mandatory: false, propiedades, cuerpo, Ct);
    }

    private async Task<string> EsperarEstadoAsync(long idCarga, string esperado, TimeSpan maximo)
    {
        var limite = DateTime.UtcNow + maximo;
        string estado;
        do
        {
            estado = await db.EstadoEnControlAsync(idCarga);
            if (estado == esperado)
            {
                return estado;
            }

            await Task.Delay(250, Ct);
        }
        while (DateTime.UtcNow < limite);

        return estado;
    }

    [Fact]
    public async Task Consumidor_MensajeRepetido_SeProcesaUnaSolaVez()
    {
        var idCarga = await db.CrearCargaEnControlAsync();
        var excel = await File.ReadAllBytesAsync(Repositorio.Ruta("samples/carga_masiva_productos.xlsx"), Ct);
        using var servicio = CrearServicio(new DescargaFija(excel));
        await servicio.StartAsync(Ct);
        await EsperarConsumidorAsync();

        var messageId = Guid.CreateVersion7();
        await PublicarAsync(messageId, idCarga);
        await PublicarAsync(messageId, idCarga);

        (await EsperarEstadoAsync(idCarga, "Finalizado", TimeSpan.FromSeconds(30))).ShouldBe("Finalizado");
        await Task.Delay(1500, Ct);
        await servicio.StopAsync(Ct);

        // Un solo recorrido de estados (sin repeticiones) y un solo registro en el inbox.
        var historial = await db.ConConexionAsync(
            c => c.QueryAsync<string>("SELECT estado_nuevo FROM control.carga_estado_historial WHERE id_carga = @idCarga ORDER BY id", new { idCarga }),
            db.CadenaControl);
        historial.ShouldBe(["EnProceso", "Cargado", "Finalizado"]);
        (await db.ConConexionAsync(c => c.ExecuteScalarAsync<long>("SELECT count(*) FROM carga.inbox WHERE message_id = @messageId", new { messageId })))
            .ShouldBe(1);

        var resumen = await db.ConConexionAsync(c => c.QuerySingleAsync<(int Leidas, int Insertadas, int Existentes, int Invalidas)>(
            "SELECT leidas, insertadas, existentes, invalidas FROM carga.resumen_carga WHERE id_carga = @idCarga", new { idCarga }));
        resumen.Leidas.ShouldBe(200);
        (resumen.Insertadas + resumen.Existentes + resumen.Invalidas).ShouldBe(200);

        // carga.finalizada quedó en el outbox y se publicó una sola vez.
        (await db.ConConexionAsync(c => c.ExecuteScalarAsync<long>(
            "SELECT count(*) FROM carga.outbox WHERE payload->>'idCarga' = @id AND publicado_en IS NOT NULL",
            new { id = idCarga.ToString(CultureInfo.InvariantCulture) }))).ShouldBe(1);
    }

    [Fact]
    public async Task Consumidor_FallaTresVeces_VaADlqYCargaQuedaFallida()
    {
        var idCarga = await db.CrearCargaEnControlAsync();
        var descarga = new DescargaCaida();
        using var servicio = CrearServicio(descarga);
        await servicio.StartAsync(Ct);
        await EsperarConsumidorAsync();

        await PublicarAsync(Guid.CreateVersion7(), idCarga);

        // 3 intentos con 10 s de espera entre ellos (cola de reintento con TTL).
        (await EsperarEstadoAsync(idCarga, "Fallida", TimeSpan.FromSeconds(60))).ShouldBe("Fallida");
        await servicio.StopAsync(Ct);

        descarga.Intentos.ShouldBe(3);
        await using var conexion = await Fabrica().CreateConnectionAsync(Ct);
        await using var canal = await conexion.CreateChannelAsync(cancellationToken: Ct);
        (await canal.MessageCountAsync("carga_masiva.dlq", Ct)).ShouldBe(1u);
    }

    private sealed class DescargaFija(byte[] contenido) : IDescargaArchivos
    {
        public Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken) =>
            Task.FromResult<Stream>(new MemoryStream(contenido));
    }

    /// <summary>Simula SeaweedFS caído: un error transitorio, que sí se reintenta.</summary>
    private sealed class DescargaCaida : IDescargaArchivos
    {
        private int _intentos;

        public int Intentos => _intentos;

        public Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _intentos);
            throw new HttpRequestException("SeaweedFS no responde");
        }
    }
}
