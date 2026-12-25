using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ManzanaShop.Api.Funcionalidades.Fotos;
using Microsoft.Extensions.Options;

namespace ManzanaShop.Api.Comun;

public sealed class ServicioCloudinary(
    HttpClient httpClient,
    IOptions<OpcionesCloudinary> opciones,
    TimeProvider reloj,
    ILogger<ServicioCloudinary> logger) : IServicioCloudinary
{
    private static readonly HashSet<string> ParametrosNoFirmados = new(StringComparer.Ordinal)
    {
        "file",
        "cloud_name",
        "resource_type",
        "api_key",
        "signature"
    };

    private readonly OpcionesCloudinary _opciones = opciones.Value;

    public FirmaSubidaDto GenerarFirmaSubida(string carpeta)
    {
        AsegurarConfigurado();

        var cloudName = _opciones.CloudName.Trim();
        var apiKey = _opciones.ApiKey.Trim();
        var apiSecret = _opciones.ApiSecret.Trim();
        var carpetaLimpia = carpeta.Trim();
        var timestamp = reloj.GetUtcNow().ToUnixTimeSeconds();

        var parametros = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["folder"] = carpetaLimpia,
            ["timestamp"] = timestamp.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };

        var firma = CalcularFirma(parametros, apiSecret);
        return new FirmaSubidaDto(cloudName, apiKey, timestamp, firma, carpetaLimpia);
    }

    public async Task EliminarImagenAsync(string publicId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(publicId))
        {
            return;
        }

        AsegurarConfigurado();

        var cloudName = _opciones.CloudName.Trim();
        var apiKey = _opciones.ApiKey.Trim();
        var apiSecret = _opciones.ApiSecret.Trim();
        var publicIdLimpio = publicId.Trim();
        var timestampTexto = reloj.GetUtcNow().ToUnixTimeSeconds()
            .ToString(System.Globalization.CultureInfo.InvariantCulture);

        var firma = CalcularFirma(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["public_id"] = publicIdLimpio,
                ["timestamp"] = timestampTexto
            },
            apiSecret);

        var url = $"https://api.cloudinary.com/v1_1/{Uri.EscapeDataString(cloudName)}/image/destroy";
        using var contenido = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["public_id"] = publicIdLimpio,
            ["timestamp"] = timestampTexto,
            ["api_key"] = apiKey,
            ["signature"] = firma
        });

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await httpClient.PostAsync(url, contenido, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "No se pudo conectar con Cloudinary para eliminar la imagen {PublicId}.", publicIdLimpio);
            throw new ExcepcionCloudinary(
                StatusCodes.Status502BadGateway,
                "No se pudo eliminar la imagen en Cloudinary. Intenta de nuevo.",
                ex);
        }

        using (respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Cloudinary devolvió estado {Estado} al eliminar la imagen {PublicId}.",
                    (int)respuesta.StatusCode,
                    publicIdLimpio);
                throw new ExcepcionCloudinary(
                    StatusCodes.Status502BadGateway,
                    "No se pudo eliminar la imagen en Cloudinary. Intenta de nuevo.");
            }

            try
            {
                await using var flujo = await respuesta.Content.ReadAsStreamAsync(cancellationToken);
                using var doc = await JsonDocument.ParseAsync(flujo, cancellationToken: cancellationToken);

                var resultado = doc.RootElement.TryGetProperty("result", out var prop)
                    ? prop.GetString()
                    : null;

                if (!string.Equals(resultado, "ok", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(resultado, "not found", StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogWarning(
                        "Cloudinary devolvió resultado inesperado '{Resultado}' al eliminar {PublicId}.",
                        resultado,
                        publicIdLimpio);
                    throw new ExcepcionCloudinary(
                        StatusCodes.Status502BadGateway,
                        "No se pudo eliminar la imagen en Cloudinary. Intenta de nuevo.");
                }
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Respuesta JSON inválida de Cloudinary al eliminar {PublicId}.", publicIdLimpio);
                throw new ExcepcionCloudinary(
                    StatusCodes.Status502BadGateway,
                    "No se pudo eliminar la imagen en Cloudinary. Intenta de nuevo.",
                    ex);
            }
        }
    }

    public async Task EliminarImagenesAsync(IEnumerable<string> publicIds, CancellationToken cancellationToken = default)
    {
        var idsUnicos = publicIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.Ordinal);

        foreach (var publicId in idsUnicos)
        {
            await EliminarImagenAsync(publicId, cancellationToken);
        }
    }

    public async Task<UsoCloudinaryDto> ObtenerUsoAsync(CancellationToken cancellationToken = default)
    {
        AsegurarConfigurado();

        var cloudName = _opciones.CloudName.Trim();
        var apiKey = _opciones.ApiKey.Trim();
        var apiSecret = _opciones.ApiSecret.Trim();

        var url = $"https://api.cloudinary.com/v1_1/{Uri.EscapeDataString(cloudName)}/usage";
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
        var credenciales = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", credenciales);

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await httpClient.SendAsync(solicitud, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "No se pudo conectar con la API de administración de Cloudinary.");
            throw new ExcepcionCloudinary(
                StatusCodes.Status502BadGateway,
                "No se pudo consultar el uso de Cloudinary. Intenta de nuevo.",
                ex);
        }

        using (respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Cloudinary /usage devolvió estado {Estado}.",
                    (int)respuesta.StatusCode);
                throw new ExcepcionCloudinary(
                    StatusCodes.Status502BadGateway,
                    "No se pudo consultar el uso de Cloudinary. Intenta de nuevo.");
            }

            try
            {
                await using var flujo = await respuesta.Content.ReadAsStreamAsync(cancellationToken);
                using var doc = await JsonDocument.ParseAsync(flujo, cancellationToken: cancellationToken);
                var raiz = doc.RootElement;

                var creditosUsados = LeerDecimal(raiz, "credits", "usage");
                var creditosLimite = LeerDecimal(raiz, "credits", "limit");
                var porcentaje = LeerDecimal(raiz, "credits", "used_percent");

                if (porcentaje == 0m && creditosLimite > 0m && creditosUsados > 0m)
                {
                    porcentaje = Math.Round(creditosUsados / creditosLimite * 100m, 2);
                }

                var almacenamientoBytes = LeerLong(raiz, "storage", "usage");
                var anchoBandaBytes = LeerLong(raiz, "bandwidth", "usage");
                var transformaciones = LeerLong(raiz, "transformations", "usage");

                return new UsoCloudinaryDto(
                    creditosUsados,
                    creditosLimite,
                    porcentaje,
                    almacenamientoBytes,
                    anchoBandaBytes,
                    transformaciones);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Respuesta JSON inválida de Cloudinary /usage.");
                throw new ExcepcionCloudinary(
                    StatusCodes.Status502BadGateway,
                    "No se pudo consultar el uso de Cloudinary. Intenta de nuevo.",
                    ex);
            }
        }
    }

    /// <summary>
    /// Calcula la firma SHA-1 oficial de Cloudinary ordenando los parámetros alfabéticamente.
    /// </summary>
    public static string CalcularFirma(IDictionary<string, string> parametros, string apiSecret)
    {
        ArgumentNullException.ThrowIfNull(parametros);

        if (string.IsNullOrWhiteSpace(apiSecret))
        {
            throw new ArgumentException("El ApiSecret de Cloudinary es obligatorio para firmar.", nameof(apiSecret));
        }

        var paresOrdenados = parametros
            .Where(kv => !ParametrosNoFirmados.Contains(kv.Key) && !string.IsNullOrEmpty(kv.Value))
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .Select(kv => $"{kv.Key}={kv.Value}");

        var cadenaParaFirmar = string.Join('&', paresOrdenados) + apiSecret.Trim();
        var hash = SHA1.HashData(Encoding.UTF8.GetBytes(cadenaParaFirmar));
        return Convert.ToHexStringLower(hash);
    }

    private void AsegurarConfigurado()
    {
        if (!_opciones.EstaConfigurado)
        {
            throw new ExcepcionCloudinary(
                StatusCodes.Status503ServiceUnavailable,
                "Cloudinary no está configurado en el servidor.");
        }
    }

    private static decimal LeerDecimal(JsonElement raiz, string seccion, string propiedad)
    {
        if (!raiz.TryGetProperty(seccion, out var obj) || obj.ValueKind != JsonValueKind.Object)
        {
            return 0m;
        }

        if (!obj.TryGetProperty(propiedad, out var valor))
        {
            return 0m;
        }

        return valor.ValueKind == JsonValueKind.Number && valor.TryGetDecimal(out var numero)
            ? numero
            : 0m;
    }

    private static long LeerLong(JsonElement raiz, string seccion, string propiedad)
    {
        if (!raiz.TryGetProperty(seccion, out var obj) || obj.ValueKind != JsonValueKind.Object)
        {
            return 0L;
        }

        if (!obj.TryGetProperty(propiedad, out var valor))
        {
            return 0L;
        }

        if (valor.ValueKind != JsonValueKind.Number)
        {
            return 0L;
        }

        if (valor.TryGetInt64(out var entero))
        {
            return entero;
        }

        return valor.TryGetDouble(out var doble) ? (long)Math.Round(doble) : 0L;
    }
}
