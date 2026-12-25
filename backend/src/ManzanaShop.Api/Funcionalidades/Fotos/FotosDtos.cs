namespace ManzanaShop.Api.Funcionalidades.Fotos;

public sealed record SolicitarFirmaSubidaDto(string Destino);

public sealed record FirmaSubidaDto(
    string CloudName,
    string ApiKey,
    long Timestamp,
    string Firma,
    string Carpeta);

public sealed record RegistrarFotoDto(
    string PublicId,
    int Ancho,
    int Alto);

public sealed record ReordenarFotosDto(Guid[] IdsFotos);

public sealed record UsoCloudinaryDto(
    decimal CreditosUsados,
    decimal CreditosLimite,
    decimal Porcentaje,
    long AlmacenamientoBytes,
    long AnchoBandaBytes,
    long Transformaciones);
