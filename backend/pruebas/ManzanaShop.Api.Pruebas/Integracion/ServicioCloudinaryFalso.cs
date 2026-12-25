using System.Globalization;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Funcionalidades.Fotos;

namespace ManzanaShop.Api.Pruebas.Integracion;

public sealed class ServicioCloudinaryFalso : IServicioCloudinary
{
    public const string CloudNamePrueba = "manzana-pruebas";
    public const string ApiKeyPrueba = "123456789012345";
    public const string ApiSecretPrueba = "secreto-ultrasecreto-cloudinary-no-exponer";
    public const long TimestampFijo = 1_766_592_000L;

    public List<string> PublicIdsEliminados { get; } = [];
    public ExcepcionCloudinary? ErrorAlEliminar { get; set; }
    public ExcepcionCloudinary? ErrorAlConsultarUso { get; set; }

    public UsoCloudinaryDto UsoRespuesta { get; set; } = new(
        CreditosUsados: 1.8m,
        CreditosLimite: 25m,
        Porcentaje: 7.2m,
        AlmacenamientoBytes: 125_829_120L,
        AnchoBandaBytes: 966_367_641L,
        Transformaciones: 780L);

    public FirmaSubidaDto GenerarFirmaSubida(string carpeta)
    {
        var firma = ServicioCloudinary.CalcularFirma(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["folder"] = carpeta,
                ["timestamp"] = TimestampFijo.ToString(CultureInfo.InvariantCulture)
            },
            ApiSecretPrueba);

        return new FirmaSubidaDto(CloudNamePrueba, ApiKeyPrueba, TimestampFijo, firma, carpeta);
    }

    public Task EliminarImagenAsync(string publicId, CancellationToken cancellationToken = default)
    {
        if (ErrorAlEliminar is not null)
        {
            throw ErrorAlEliminar;
        }

        if (!string.IsNullOrWhiteSpace(publicId))
        {
            PublicIdsEliminados.Add(publicId.Trim());
        }

        return Task.CompletedTask;
    }

    public async Task EliminarImagenesAsync(IEnumerable<string> publicIds, CancellationToken cancellationToken = default)
    {
        foreach (var publicId in publicIds.Distinct(StringComparer.Ordinal))
        {
            await EliminarImagenAsync(publicId, cancellationToken);
        }
    }

    public Task<UsoCloudinaryDto> ObtenerUsoAsync(CancellationToken cancellationToken = default)
    {
        if (ErrorAlConsultarUso is not null)
        {
            throw ErrorAlConsultarUso;
        }

        return Task.FromResult(UsoRespuesta);
    }
}
