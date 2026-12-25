using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Funcionalidades.Tienda;

public static class TiendaEndpoints
{
    private const int IdTiendaUnica = 1;
    private const decimal MontoMaximo = 99_999_999.99m;

    public static RouteGroupBuilder MapearTienda(this RouteGroupBuilder grupoPanel)
    {
        var grupo = grupoPanel.MapGroup("/tienda")
            .WithTags("Tienda");

        grupo.MapGet("/", ObtenerTienda)
            .Produces<TiendaPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPut("/", ActualizarTienda)
            .Produces<TiendaPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        grupo.MapPost("/colores/restablecer", RestablecerColores)
            .Produces<TiendaPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return grupoPanel;
    }

    private static async Task<IResult> ObtenerTienda(
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var tienda = await bd.Tiendas
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == IdTiendaUnica, cancellationToken);

        return tienda is null
            ? ErroresApi.NoEncontrado("No se encontró la configuración de la tienda.")
            : Results.Ok(MapearDto(tienda));
    }

    private static async Task<IResult> ActualizarTienda(
        ActualizarTiendaDto dto,
        ContextoBd bd,
        IServicioCloudinary servicioCloudinary,
        CancellationToken cancellationToken)
    {
        var errores = new Dictionary<string, string[]>();

        var nombre = dto.Nombre?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombre))
        {
            errores["nombre"] = ["Ingresa el nombre de la tienda."];
        }
        else if (nombre.Length > 60)
        {
            errores["nombre"] = ["El nombre no puede superar los 60 caracteres."];
        }

        var descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
        if (descripcion is { Length: > 300 })
        {
            errores["descripcion"] = ["La descripción no puede superar los 300 caracteres."];
        }

        var whatsapp = dto.Whatsapp?.Trim() ?? string.Empty;
        if (!ValidadorComun.EsWhatsappValido(whatsapp))
        {
            errores["whatsapp"] = ["Ingresa solo dígitos con prefijo internacional (7 a 15 dígitos)."];
        }

        var logoPublicId = string.IsNullOrWhiteSpace(dto.LogoPublicId) ? null : dto.LogoPublicId.Trim();
        if (logoPublicId is not null && !ValidadorComun.EsPublicIdValido(logoPublicId, OpcionesCloudinary.CarpetaTienda))
        {
            errores["logoPublicId"] = ["El identificador del logo no es válido."];
        }

        if (dto.MostrarEnBs && dto.TipoCambioBs is null)
        {
            errores["tipoCambioBs"] = ["El tipo de cambio es obligatorio cuando se muestran precios en Bs."];
        }
        else if (dto.TipoCambioBs is not null && (dto.TipoCambioBs <= 0 || dto.TipoCambioBs > MontoMaximo))
        {
            errores["tipoCambioBs"] = ["El tipo de cambio debe ser mayor que 0."];
        }

        if (!Enum.IsDefined(dto.TemaPredeterminado))
        {
            errores["temaPredeterminado"] = ["Selecciona un tema válido."];
        }

        var claroHeader = ValidarColor(dto.Colores?.Claro?.Header, "colores.claro.header", errores);
        var claroFondo = ValidarColor(dto.Colores?.Claro?.Fondo, "colores.claro.fondo", errores);
        var claroTarjeta = ValidarColor(dto.Colores?.Claro?.Tarjeta, "colores.claro.tarjeta", errores);
        var claroAcento = ValidarColor(dto.Colores?.Claro?.Acento, "colores.claro.acento", errores);

        var oscuroHeader = ValidarColor(dto.Colores?.Oscuro?.Header, "colores.oscuro.header", errores);
        var oscuroFondo = ValidarColor(dto.Colores?.Oscuro?.Fondo, "colores.oscuro.fondo", errores);
        var oscuroTarjeta = ValidarColor(dto.Colores?.Oscuro?.Tarjeta, "colores.oscuro.tarjeta", errores);
        var oscuroAcento = ValidarColor(dto.Colores?.Oscuro?.Acento, "colores.oscuro.acento", errores);

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var tienda = await bd.Tiendas.FirstOrDefaultAsync(t => t.Id == IdTiendaUnica, cancellationToken);
        if (tienda is null)
        {
            return ErroresApi.NoEncontrado("No se encontró la configuración de la tienda.");
        }

        var logoAnterior = tienda.LogoPublicId;
        var cambioLogo = !string.IsNullOrWhiteSpace(logoAnterior) &&
            !string.Equals(logoAnterior, logoPublicId, StringComparison.Ordinal);

        if (cambioLogo)
        {
            try
            {
                await servicioCloudinary.EliminarImagenAsync(logoAnterior!, cancellationToken);
            }
            catch (ExcepcionCloudinary ex)
            {
                return ErroresApi.ErrorCloudinary(ex);
            }
        }

        tienda.Nombre = nombre;
        tienda.Descripcion = descripcion;
        tienda.Whatsapp = whatsapp;
        tienda.LogoPublicId = logoPublicId;
        tienda.MostrarWhatsapp = dto.MostrarWhatsapp;
        tienda.MostrarEnBs = dto.MostrarEnBs;
        tienda.TipoCambioBs = dto.TipoCambioBs is null ? null : Math.Round(dto.TipoCambioBs.Value, 2);
        tienda.TemaPredeterminado = dto.TemaPredeterminado;

        tienda.ColorHeaderClaro = claroHeader!;
        tienda.ColorFondoClaro = claroFondo!;
        tienda.ColorTarjetaClaro = claroTarjeta!;
        tienda.ColorAcentoClaro = claroAcento!;

        tienda.ColorHeaderOscuro = oscuroHeader!;
        tienda.ColorFondoOscuro = oscuroFondo!;
        tienda.ColorTarjetaOscuro = oscuroTarjeta!;
        tienda.ColorAcentoOscuro = oscuroAcento!;

        tienda.ActualizadoEn = DateTimeOffset.UtcNow;

        await bd.SaveChangesAsync(cancellationToken);
        return Results.Ok(MapearDto(tienda));
    }

    private static async Task<IResult> RestablecerColores(
        RestablecerColoresDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var modo = dto.Modo?.Trim().ToLowerInvariant();
        if (modo is not ("claro" or "oscuro"))
        {
            return ErroresApi.Validacion(
                new Dictionary<string, string[]> { ["modo"] = ["El modo debe ser 'claro' u 'oscuro'."] });
        }

        var tienda = await bd.Tiendas.FirstOrDefaultAsync(t => t.Id == IdTiendaUnica, cancellationToken);
        if (tienda is null)
        {
            return ErroresApi.NoEncontrado("No se encontró la configuración de la tienda.");
        }

        var baseInicial = SemillaDatos.TiendaInicial;
        if (modo == "claro")
        {
            tienda.ColorHeaderClaro = baseInicial.ColorHeaderClaro;
            tienda.ColorFondoClaro = baseInicial.ColorFondoClaro;
            tienda.ColorTarjetaClaro = baseInicial.ColorTarjetaClaro;
            tienda.ColorAcentoClaro = baseInicial.ColorAcentoClaro;
        }
        else
        {
            tienda.ColorHeaderOscuro = baseInicial.ColorHeaderOscuro;
            tienda.ColorFondoOscuro = baseInicial.ColorFondoOscuro;
            tienda.ColorTarjetaOscuro = baseInicial.ColorTarjetaOscuro;
            tienda.ColorAcentoOscuro = baseInicial.ColorAcentoOscuro;
        }

        tienda.ActualizadoEn = DateTimeOffset.UtcNow;
        await bd.SaveChangesAsync(cancellationToken);

        return Results.Ok(MapearDto(tienda));
    }

    private static string? ValidarColor(
        string? valor,
        string campo,
        IDictionary<string, string[]> errores)
    {
        var normalizado = ValidadorComun.NormalizarColorHex(valor);
        if (normalizado is null)
        {
            errores[campo] = ["Ingresa un color hexadecimal válido en formato #RRGGBB."];
        }

        return normalizado;
    }

    internal static TiendaPanelDto MapearDto(Dominio.Tienda t) => new(
        t.Nombre,
        t.Descripcion,
        t.Whatsapp,
        t.LogoPublicId,
        t.MostrarWhatsapp,
        t.MostrarEnBs,
        t.TipoCambioBs,
        t.TemaPredeterminado,
        new ColoresTiendaDto(
            new ColoresModoDto(t.ColorHeaderClaro, t.ColorFondoClaro, t.ColorTarjetaClaro, t.ColorAcentoClaro),
            new ColoresModoDto(t.ColorHeaderOscuro, t.ColorFondoOscuro, t.ColorTarjetaOscuro, t.ColorAcentoOscuro)),
        t.ActualizadoEn);
}
