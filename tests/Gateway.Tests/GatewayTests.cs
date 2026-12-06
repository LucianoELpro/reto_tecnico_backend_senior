using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace Gateway.Tests;

public sealed class GatewayTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task RutaProtegida_SinToken_401()
    {
        await using var factory = new GatewayFactory();

        var respuesta = await factory.CreateClient().GetAsync(new Uri("/cargas", UriKind.Relative), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RutaProtegida_TokenFirmadoPorOtraLlave_401()
    {
        await using var factory = new GatewayFactory();
        using var otraLlave = RSA.Create(2048);
        var cliente = ClienteCon(factory, factory.CrearToken(llave: otraLlave));

        var respuesta = await cliente.GetAsync(new Uri("/cargas", UriKind.Relative), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RutaProtegida_EmisorIncorrecto_401()
    {
        await using var factory = new GatewayFactory();
        var cliente = ClienteCon(factory, factory.CrearToken(emisor: "otro-emisor"));

        var respuesta = await cliente.GetAsync(new Uri("/cargas", UriKind.Relative), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RutaProtegida_TokenValido_PasaAlServicio()
    {
        await using var factory = new GatewayFactory();
        var cliente = ClienteCon(factory, factory.CrearToken());

        var respuesta = await cliente.GetAsync(new Uri("/cargas", UriKind.Relative), Ct);

        // 502: el Gateway dejó pasar la petición, pero no hay servicio detrás en la prueba.
        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task Login_SinToken_NoExigeAutenticacion()
    {
        await using var factory = new GatewayFactory();

        var respuesta = await factory.CreateClient().PostAsJsonAsync("/auth/login", new { correo = "a@b.c", password = "x" }, Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task Login_SextoIntentoEnUnMinuto_429ConRetryAfter()
    {
        await using var factory = new GatewayFactory();
        var cliente = factory.CreateClient();

        for (var i = 0; i < 5; i++)
        {
            (await cliente.PostAsJsonAsync("/auth/login", new { }, Ct)).StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
        }

        var sexto = await cliente.PostAsJsonAsync("/auth/login", new { }, Ct);

        sexto.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        sexto.Headers.RetryAfter.ShouldNotBeNull();
    }

    [Fact]
    public async Task Health_Live_200()
    {
        await using var factory = new GatewayFactory();

        var respuesta = await factory.CreateClient().GetAsync(new Uri("/health/live", UriKind.Relative), Ct);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static HttpClient ClienteCon(GatewayFactory factory, string token)
    {
        var cliente = factory.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }
}
