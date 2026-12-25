using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Fotos;

namespace ManzanaShop.Api.Funcionalidades.Equipos;

public sealed record EquipoPanelDto(
    Guid Id,
    int ModeloId,
    string Modelo,
    int CapacidadGb,
    string Color,
    decimal PrecioUsd,
    Condicion Condicion,
    short Bateria,
    string? PiezasCambiadas,
    string? Descripcion,
    EstadoEquipo Estado,
    string? Imei,
    FotoDto? Portada,
    FotoDto[] Fotos,
    DateTimeOffset CreadoEn,
    DateTimeOffset ActualizadoEn);

public sealed record GuardarEquipoDto(
    int ModeloId,
    int CapacidadGb,
    string Color,
    decimal PrecioUsd,
    Condicion Condicion,
    int Bateria,
    string? PiezasCambiadas,
    string? Descripcion,
    string? Imei);

public sealed record CambiarEstadoEquipoDto(EstadoEquipo Estado);
