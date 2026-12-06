using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Control.Application.Common;
using Control.Tests.Infrastructure;
using TestSupport;

namespace Control.Tests.Api;

public sealed class CargasApiTests(ControlDb db, RabbitControl rabbit) : IClassFixture<RabbitControl>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static MultipartFormDataContent Archivo(string nombre, byte[] contenido)
    {
        var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(contenido), "archivo", nombre);
        return form;
    }

    private static HttpClient Cliente(ControlApiFactory factory, string? token)
    {
        var cliente = factory.CreateClient();
        if (token is not null)
        {
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return cliente;
    }

    [Fact]
    public async Task Subir_SinToken_401()
    {
        await using var factory = new ControlApiFactory(db, rabbit);

        var respuesta = await Cliente(factory, null).PostAsync(new Uri("/cargas", UriKind.Relative), Archivo("a.xlsx", [1]), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Subir_ComoLector_403()
    {
        await using var factory = new ControlApiFactory(db, rabbit);
        var cliente = Cliente(factory, factory.CrearToken("lector@reto.local"));

        var respuesta = await cliente.PostAsync(new Uri("/cargas", UriKind.Relative), Archivo("a.xlsx", [0x50, 0x4B, 3, 4]), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Subir_Csv_400ConProblemDetails()
    {
        await using var factory = new ControlApiFactory(db, rabbit);
        var cliente = Cliente(factory, factory.CrearToken("cargador@reto.local", "cargas:crear"));

        var respuesta = await cliente.PostAsync(new Uri("/cargas", UriKind.Relative), Archivo("a.csv", "a,b"u8.ToArray()), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        respuesta.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
    }

    [Fact]
    public async Task Subir_ExcelValido_202ConLocationYQuedaPendiente()
    {
        await using var factory = new ControlApiFactory(db, rabbit);
        var cliente = Cliente(factory, factory.CrearToken("api@reto.local", "cargas:crear"));
        var excel = await File.ReadAllBytesAsync(Repositorio.Ruta("samples/carga_masiva_productos.xlsx"), Ct);

        var respuesta = await cliente.PostAsync(new Uri("/cargas", UriKind.Relative), Archivo("productos.xlsx", excel), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        var creada = await respuesta.Content.ReadFromJsonAsync<CargaCreadaDto>(Ct);
        respuesta.Headers.Location!.ToString().ShouldBe($"/cargas/{creada!.IdCarga}");

        var detalle = await cliente.GetFromJsonAsync<CargaDetalleDto>($"/cargas/{creada.IdCarga}", Ct);
        detalle!.Estado.ShouldBe("Pendiente");
        factory.Almacenamiento.Subidos.ShouldBe([$"/cargas/{creada.IdCarga}/productos.xlsx"]);
    }

    [Fact]
    public async Task Obtener_CargaDeOtroUsuario_404()
    {
        var ajena = await db.CrearCargaAsync("dueno@reto.local");
        await using var factory = new ControlApiFactory(db, rabbit);
        var cliente = Cliente(factory, factory.CrearToken("intruso@reto.local"));

        var respuesta = await cliente.GetAsync(new Uri($"/cargas/{ajena}", UriKind.Relative), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
