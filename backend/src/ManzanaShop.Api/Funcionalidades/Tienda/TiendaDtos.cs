using ManzanaShop.Api.Dominio;

namespace ManzanaShop.Api.Funcionalidades.Tienda;

public sealed record ColoresModoDto(
    string Header,
    string Fondo,
    string Tarjeta,
    string Acento);

public sealed record ColoresTiendaDto(
    ColoresModoDto Claro,
    ColoresModoDto Oscuro);

public sealed record TiendaPanelDto(
    string Nombre,
    string? Descripcion,
    string Whatsapp,
    string? LogoPublicId,
    bool MostrarWhatsapp,
    bool MostrarEnBs,
    decimal? TipoCambioBs,
    Tema TemaPredeterminado,
    ColoresTiendaDto Colores,
    DateTimeOffset ActualizadoEn);

public sealed record ActualizarTiendaDto(
    string Nombre,
    string? Descripcion,
    string Whatsapp,
    string? LogoPublicId,
    bool MostrarWhatsapp,
    bool MostrarEnBs,
    decimal? TipoCambioBs,
    Tema TemaPredeterminado,
    ColoresTiendaDto Colores);

public sealed record RestablecerColoresDto(string Modo);
