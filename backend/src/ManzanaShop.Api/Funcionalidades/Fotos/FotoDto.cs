namespace ManzanaShop.Api.Funcionalidades.Fotos;

public sealed record FotoDto(
    Guid Id,
    string PublicId,
    int Orden,
    int Ancho,
    int Alto);
