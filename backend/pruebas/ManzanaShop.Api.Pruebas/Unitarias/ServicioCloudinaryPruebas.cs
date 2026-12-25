using System.Net;
using System.Security.Cryptography;
using System.Text;
using ManzanaShop.Api.Comun;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ServicioCloudinaryPruebas
{
    private const string CloudName = "mi-nube";
    private const string ApiKey = "999888777";
    private const string ApiSecret = "secreto-prueba-cloudinary";

    [Fact]
    public void CalcularFirma_OrdenaParametrosYOmiteCamposNoFirmados()
    {
        var parametros = new Dictionary<string, string>
        {
            ["timestamp"] = "1700000000",
            ["folder"] = "manzana-shop/equipos",
            ["api_key"] = ApiKey,
            ["cloud_name"] = CloudName,
            ["resource_type"] = "image",
            ["file"] = "binario",
            ["signature"] = "anterior",
            ["vacio"] = string.Empty
        };

        var firma = ServicioCloudinary.CalcularFirma(parametros, ApiSecret);

        var esperado = Convert.ToHexStringLower(
            SHA1.HashData(Encoding.UTF8.GetBytes($"folder=manzana-shop/equipos&timestamp=1700000000{ApiSecret}")));
        Assert.Equal(esperado, firma);
    }

    [Fact]
    public void GenerarFirmaSubida_DevuelveDatosEsperadosSinExponerApiSecret()
    {
        var fechaFija = new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);
        var servicio = CrearServicio(new ManejadorHttpFijo(_ => new HttpResponseMessage(HttpStatusCode.OK)), fechaFija);

        var dto = servicio.GenerarFirmaSubida(OpcionesCloudinary.CarpetaEquipos);

        var expectedTimestamp = fechaFija.ToUnixTimeSeconds();
        var firmaEsperada = ServicioCloudinary.CalcularFirma(
            new Dictionary<string, string>
            {
                ["folder"] = OpcionesCloudinary.CarpetaEquipos,
                ["timestamp"] = expectedTimestamp.ToString()
            },
            ApiSecret);

        Assert.Equal(CloudName, dto.CloudName);
        Assert.Equal(ApiKey, dto.ApiKey);
        Assert.Equal(expectedTimestamp, dto.Timestamp);
        Assert.Equal(OpcionesCloudinary.CarpetaEquipos, dto.Carpeta);
        Assert.Equal(firmaEsperada, dto.Firma);
        Assert.DoesNotContain(ApiSecret, dto.Firma, StringComparison.Ordinal);
    }

    [Fact]
    public void GenerarFirmaSubida_SinConfiguracion_LanzaExcepcion503()
    {
        var servicio = new ServicioCloudinary(
            new HttpClient(new ManejadorHttpFijo(_ => new HttpResponseMessage(HttpStatusCode.OK))),
            Options.Create(new OpcionesCloudinary()),
            TimeProvider.System,
            NullLogger<ServicioCloudinary>.Instance);

        var ex = Assert.Throws<ExcepcionCloudinary>(() => servicio.GenerarFirmaSubida(OpcionesCloudinary.CarpetaEquipos));
        Assert.Equal(503, ex.CodigoHttp);
    }

    [Theory]
    [InlineData("{\"result\":\"ok\"}")]
    [InlineData("{\"result\":\"not found\"}")]
    public async Task EliminarImagenAsync_AceptaOkYNotFoundYEnviaFirmaValida(string cuerpoJson)
    {
        string? urlCapturada = null;
        string? cuerpoCapturado = null;
        var fechaFija = new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);

        var servicio = CrearServicio(new ManejadorHttpFijo(req =>
        {
            urlCapturada = req.RequestUri?.ToString();
            cuerpoCapturado = req.Content?.ReadAsStringAsync().GetAwaiter().GetResult();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(cuerpoJson, Encoding.UTF8, "application/json")
            };
        }), fechaFija);

        await servicio.EliminarImagenAsync("manzana-shop/equipos/foto-1");

        Assert.Equal($"https://api.cloudinary.com/v1_1/{CloudName}/image/destroy", urlCapturada);
        Assert.NotNull(cuerpoCapturado);

        var ts = fechaFija.ToUnixTimeSeconds().ToString();
        var firmaEsperada = ServicioCloudinary.CalcularFirma(
            new Dictionary<string, string>
            {
                ["public_id"] = "manzana-shop/equipos/foto-1",
                ["timestamp"] = ts
            },
            ApiSecret);

        Assert.Contains($"signature={firmaEsperada}", cuerpoCapturado, StringComparison.Ordinal);
        Assert.Contains($"api_key={ApiKey}", cuerpoCapturado, StringComparison.Ordinal);
        Assert.DoesNotContain(ApiSecret, cuerpoCapturado, StringComparison.Ordinal);
    }

    [Fact]
    public async Task EliminarImagenAsync_ResultadoInesperado_Lanza502()
    {
        var servicio = CrearServicio(new ManejadorHttpFijo(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"result\":\"error\"}", Encoding.UTF8, "application/json")
        }));

        var ex = await Assert.ThrowsAsync<ExcepcionCloudinary>(() => servicio.EliminarImagenAsync("manzana-shop/equipos/x"));
        Assert.Equal(502, ex.CodigoHttp);
    }

    [Fact]
    public async Task EliminarImagenesAsync_DeduplicaPublicIds()
    {
        var llamadas = 0;
        var servicio = CrearServicio(new ManejadorHttpFijo(_ =>
        {
            llamadas++;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"result\":\"ok\"}", Encoding.UTF8, "application/json")
            };
        }));

        await servicio.EliminarImagenesAsync(["manzana-shop/equipos/a", "manzana-shop/equipos/a", " ", "manzana-shop/equipos/b"]);
        Assert.Equal(2, llamadas);
    }

    [Fact]
    public async Task ObtenerUsoAsync_UsaBasicAuthYMapeaDatosConPorcentajeFallback()
    {
        string? authScheme = null;
        string? authParam = null;

        var json = """
        {
          "plan": "Free",
          "credits": { "usage": 2.5, "limit": 25 },
          "storage": { "usage": 120000000 },
          "bandwidth": { "usage": 900000000 },
          "transformations": { "usage": 450 }
        }
        """;

        var servicio = CrearServicio(new ManejadorHttpFijo(req =>
        {
            authScheme = req.Headers.Authorization?.Scheme;
            authParam = req.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }));

        var uso = await servicio.ObtenerUsoAsync();

        Assert.Equal("Basic", authScheme);
        var esperado = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{ApiKey}:{ApiSecret}"));
        Assert.Equal(esperado, authParam);

        Assert.Equal(2.5m, uso.CreditosUsados);
        Assert.Equal(25m, uso.CreditosLimite);
        Assert.Equal(10m, uso.Porcentaje);
        Assert.Equal(120_000_000L, uso.AlmacenamientoBytes);
        Assert.Equal(900_000_000L, uso.AnchoBandaBytes);
        Assert.Equal(450L, uso.Transformaciones);
    }

    private static ServicioCloudinary CrearServicio(HttpMessageHandler manejador, DateTimeOffset? fechaFija = null) =>
        new(
            new HttpClient(manejador),
            Options.Create(new OpcionesCloudinary
            {
                CloudName = CloudName,
                ApiKey = ApiKey,
                ApiSecret = ApiSecret
            }),
            new RelojFijo(fechaFija ?? DateTimeOffset.UtcNow),
            NullLogger<ServicioCloudinary>.Instance);

    private sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;
    }

    private sealed class ManejadorHttpFijo(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
