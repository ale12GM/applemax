using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Fotos;
using ManzanaShop.Api.Funcionalidades.Tienda;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Funcionalidades.Publico;

public static class PublicoEndpoints
{
    private const int IdTiendaUnica = 1;

    public static WebApplication MapearPublico(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/publico")
            .WithTags("Público");

        grupo.MapGet("/tienda", ObtenerTienda)
            .Produces<TiendaPublicaDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapGet("/modelos", ListarModelos)
            .Produces<ModeloPublicoDto[]>(StatusCodes.Status200OK);

        grupo.MapGet("/equipos", ListarEquipos)
            .Produces<TarjetaEquipoDto[]>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        grupo.MapGet("/equipos/{id}", ObtenerEquipo)
            .Produces<EquipoPublicoDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ObtenerTienda(
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var tienda = await bd.Tiendas
            .AsNoTracking()
            .Where(t => t.Id == IdTiendaUnica)
            .Select(t => new TiendaPublicaDto(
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
                    new ColoresModoDto(t.ColorHeaderOscuro, t.ColorFondoOscuro, t.ColorTarjetaOscuro, t.ColorAcentoOscuro))))
            .FirstOrDefaultAsync(cancellationToken);

        return tienda is null
            ? ErroresApi.NoEncontrado("No se encontró la información de la tienda.")
            : Results.Ok(tienda);
    }

    private static async Task<IResult> ListarModelos(
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var modelos = await bd.Modelos
            .AsNoTracking()
            .Where(m => m.Activo && m.Equipos.Any(e => e.Estado != EstadoEquipo.Vendido))
            .OrderBy(m => m.Orden)
            .ThenBy(m => m.Nombre)
            .Select(m => new ModeloPublicoDto(m.Id, m.Nombre, m.Orden))
            .ToArrayAsync(cancellationToken);

        return Results.Ok(modelos);
    }

    private static async Task<IResult> ListarEquipos(
        ContextoBd bd,
        int? modelo = null,
        int? capacidadGb = null,
        string? condicion = null,
        decimal? precioMin = null,
        decimal? precioMax = null,
        int? bateriaMin = null,
        string? q = null,
        CancellationToken cancellationToken = default)
    {
        var errores = new Dictionary<string, string[]>();

        Condicion? condicionFiltro = null;
        if (!string.IsNullOrWhiteSpace(condicion))
        {
            if (Enum.TryParse<Condicion>(condicion.Trim(), ignoreCase: true, out var parsed) &&
                Enum.IsDefined(parsed))
            {
                condicionFiltro = parsed;
            }
            else
            {
                errores["condicion"] = ["Selecciona una condición válida (nuevo, seminuevo o usado)."];
            }
        }

        if (capacidadGb is <= 0)
        {
            errores["capacidadGb"] = ["La capacidad debe ser mayor que 0."];
        }

        if (precioMin is < 0)
        {
            errores["precioMin"] = ["El precio mínimo no puede ser negativo."];
        }

        if (precioMax is < 0)
        {
            errores["precioMax"] = ["El precio máximo no puede ser negativo."];
        }

        if (precioMin is not null && precioMax is not null && precioMin > precioMax)
        {
            errores["precioMax"] = ["El precio máximo debe ser mayor o igual al precio mínimo."];
        }

        if (bateriaMin is < 0 or > 100)
        {
            errores["bateriaMin"] = ["La batería mínima debe estar entre 0 y 100."];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        // Proyección explícita: nunca lee la columna imei ni equipos vendidos.
        var consulta = bd.Equipos
            .AsNoTracking()
            .Where(e => e.Estado != EstadoEquipo.Vendido);

        if (modelo is not null)
        {
            consulta = consulta.Where(e => e.ModeloId == modelo.Value);
        }

        if (capacidadGb is not null)
        {
            consulta = consulta.Where(e => e.CapacidadGb == capacidadGb.Value);
        }

        if (condicionFiltro is not null)
        {
            consulta = consulta.Where(e => e.Condicion == condicionFiltro.Value);
        }

        if (precioMin is not null)
        {
            consulta = consulta.Where(e => e.PrecioUsd >= precioMin.Value);
        }

        if (precioMax is not null)
        {
            consulta = consulta.Where(e => e.PrecioUsd <= precioMax.Value);
        }

        if (bateriaMin is not null)
        {
            var bat = (short)bateriaMin.Value;
            consulta = consulta.Where(e => e.Bateria >= bat);
        }

        var filas = await consulta
            .OrderBy(e => e.Estado == EstadoEquipo.Reservado)
            .ThenByDescending(e => e.CreadoEn)
            .Select(e => new
            {
                e.Id,
                e.ModeloId,
                NombreModelo = e.Modelo.Nombre,
                e.CapacidadGb,
                e.Color,
                e.Condicion,
                e.Bateria,
                e.PrecioUsd,
                e.Estado,
                Portada = e.Fotos
                    .OrderBy(f => f.Orden)
                    .Select(f => new FotoDto(f.Id, f.PublicId, f.Orden, f.Ancho, f.Alto))
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var terminos = GeneradorSlugPublico.ObtenerTerminosBusqueda(q);
        if (terminos.Length > 0)
        {
            filas = filas
                .Where(e =>
                {
                    var textoBuscable = GeneradorSlugPublico.NormalizarTexto($"{e.NombreModelo} {e.Color}");
                    return terminos.All(t => textoBuscable.Contains(t, StringComparison.Ordinal));
                })
                .ToList();
        }

        var tarjetas = filas
            .Select(e => new TarjetaEquipoDto(
                GeneradorSlugPublico.ConstruirIdCorto(e.Id),
                GeneradorSlugPublico.ConstruirSlug(e.Id, e.NombreModelo, e.CapacidadGb),
                e.ModeloId,
                e.NombreModelo,
                e.CapacidadGb,
                e.Color,
                e.Condicion,
                e.Bateria,
                e.PrecioUsd,
                MapearEstadoPublico(e.Estado),
                e.Portada))
            .ToArray();

        return Results.Ok(tarjetas);
    }

    private static async Task<IResult> ObtenerEquipo(
        string id,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var identificador = GeneradorSlugPublico.ResolverIdentificador(id);
        if (identificador is null)
        {
            return ErroresApi.NoEncontrado("Este equipo ya no está disponible.");
        }

        var valor = identificador.Value;

        // Proyección explícita: nunca lee la columna imei ni equipos vendidos.
        var consulta = bd.Equipos
            .AsNoTracking()
            .Where(e => e.Estado != EstadoEquipo.Vendido);

        consulta = valor.EsExacto
            ? consulta.Where(e => e.Id == valor.GuidMin)
            : consulta.Where(e => e.Id >= valor.GuidMin && e.Id <= valor.GuidMax);

        var candidatos = await consulta
            .OrderByDescending(e => e.CreadoEn)
            .Select(e => new
            {
                e.Id,
                e.ModeloId,
                NombreModelo = e.Modelo.Nombre,
                e.CapacidadGb,
                e.Color,
                e.Condicion,
                e.Bateria,
                e.PrecioUsd,
                e.Estado,
                e.PiezasCambiadas,
                e.Descripcion,
                Fotos = e.Fotos
                    .OrderBy(f => f.Orden)
                    .Select(f => new FotoDto(f.Id, f.PublicId, f.Orden, f.Ancho, f.Alto))
                    .ToArray()
            })
            .ToListAsync(cancellationToken);

        if (candidatos.Count == 0)
        {
            return ErroresApi.NoEncontrado("Este equipo ya no está disponible.");
        }

        var elegido = candidatos.Count > 1 && valor.SlugSolicitado is not null
            ? candidatos.FirstOrDefault(e =>
                  string.Equals(
                      GeneradorSlugPublico.ConstruirSlug(e.Id, e.NombreModelo, e.CapacidadGb),
                      valor.SlugSolicitado,
                      StringComparison.Ordinal))
              ?? candidatos[0]
            : candidatos[0];

        var dto = new EquipoPublicoDto(
            GeneradorSlugPublico.ConstruirIdCorto(elegido.Id),
            GeneradorSlugPublico.ConstruirSlug(elegido.Id, elegido.NombreModelo, elegido.CapacidadGb),
            elegido.ModeloId,
            elegido.NombreModelo,
            elegido.CapacidadGb,
            elegido.Color,
            elegido.Condicion,
            elegido.Bateria,
            elegido.PrecioUsd,
            MapearEstadoPublico(elegido.Estado),
            elegido.Fotos.FirstOrDefault(),
            elegido.PiezasCambiadas,
            elegido.Descripcion,
            elegido.Fotos);

        return Results.Ok(dto);
    }

    private static EstadoEquipoPublico MapearEstadoPublico(EstadoEquipo estado) =>
        estado == EstadoEquipo.Reservado
            ? EstadoEquipoPublico.Reservado
            : EstadoEquipoPublico.Disponible;
}
