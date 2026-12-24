namespace ManzanaShop.Api.Dominio;

/// <summary>
/// Condición física del equipo.
/// </summary>
public enum Condicion
{
    Nuevo,
    Seminuevo,
    Usado
}

/// <summary>
/// Estado comercial del equipo dentro del catálogo.
/// </summary>
public enum EstadoEquipo
{
    Disponible,
    Reservado,
    Vendido
}

/// <summary>
/// Tema visual predeterminado de la tienda.
/// </summary>
public enum Tema
{
    Sistema,
    Claro,
    Oscuro
}
