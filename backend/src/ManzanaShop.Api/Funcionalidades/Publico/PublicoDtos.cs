using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Fotos;
using ManzanaShop.Api.Funcionalidades.Tienda;

namespace ManzanaShop.Api.Funcionalidades.Publico;

/// <summary>
/// Estados visibles en el catálogo público. Los equipos vendidos nunca existen en esta familia de DTOs.
/// </summary>
public enum EstadoEquipoPublico
{
    Disponible,
    Reservado
}

public sealed record TiendaPublicaDto(
    string Nombre,
    string? Descripcion,
    string Whatsapp,
    string? LogoPublicId,
    bool MostrarWhatsapp,
    bool MostrarEnBs,
    decimal? TipoCambioBs,
    Tema TemaPredeterminado,
    ColoresTiendaDto Colores);

public sealed record ModeloPublicoDto(
    int Id,
    string Nombre,
    int Orden);

public sealed record TarjetaEquipoDto(
    string Id,
    string Slug,
    int ModeloId,
    string Modelo,
    int CapacidadGb,
    string Color,
    Condicion Condicion,
    short Bateria,
    decimal PrecioUsd,
    EstadoEquipoPublico Estado,
    FotoDto? Portada);

public sealed record EquipoPublicoDto(
    string Id,
    string Slug,
    int ModeloId,
    string Modelo,
    int CapacidadGb,
    string Color,
    Condicion Condicion,
    short Bateria,
    decimal PrecioUsd,
    EstadoEquipoPublico Estado,
    FotoDto? Portada,
    string? PiezasCambiadas,
    string? Descripcion,
    FotoDto[] Fotos);
