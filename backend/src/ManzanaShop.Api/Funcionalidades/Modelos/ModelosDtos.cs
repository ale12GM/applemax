namespace ManzanaShop.Api.Funcionalidades.Modelos;

public sealed record ModeloPanelDto(
    int Id,
    string Nombre,
    int Orden,
    bool Activo,
    int CantidadEquipos);

public sealed record CrearModeloDto(
    string Nombre,
    int Orden);

public sealed record ActualizarModeloDto(
    string Nombre,
    int Orden,
    bool Activo);
