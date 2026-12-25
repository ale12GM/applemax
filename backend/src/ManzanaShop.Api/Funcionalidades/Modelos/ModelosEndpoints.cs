using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Funcionalidades.Modelos;

public static class ModelosEndpoints
{
    public static RouteGroupBuilder MapearModelos(this RouteGroupBuilder grupoPanel)
    {
        var grupo = grupoPanel.MapGroup("/modelos")
            .WithTags("Modelos");

        grupo.MapGet("/", ListarModelos)
            .Produces<ModeloPanelDto[]>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        grupo.MapPost("/", CrearModelo)
            .Produces<ModeloPanelDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);

        grupo.MapPut("/{id:int}", ActualizarModelo)
            .Produces<ModeloPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        grupo.MapDelete("/{id:int}", EliminarModelo)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return grupoPanel;
    }

    private static async Task<IResult> ListarModelos(
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var modelos = await bd.Modelos
            .AsNoTracking()
            .OrderBy(m => m.Orden)
            .ThenBy(m => m.Nombre)
            .Select(m => new ModeloPanelDto(
                m.Id,
                m.Nombre,
                m.Orden,
                m.Activo,
                m.Equipos.Count))
            .ToListAsync(cancellationToken);

        return Results.Ok(modelos);
    }

    private static async Task<IResult> CrearModelo(
        CrearModeloDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var errores = ValidarNombreYOrden(dto.Nombre, dto.Orden, out var nombre);
        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var normalizado = nombre.ToLowerInvariant();
        var duplicado = await bd.Modelos
            .AnyAsync(m => m.Nombre.ToLower() == normalizado, cancellationToken);

        if (duplicado)
        {
            return ErroresApi.Conflicto("Ya existe un modelo con ese nombre.");
        }

        var modelo = new Modelo
        {
            Nombre = nombre,
            Orden = dto.Orden,
            Activo = true
        };

        bd.Modelos.Add(modelo);
        await bd.SaveChangesAsync(cancellationToken);

        var resultado = new ModeloPanelDto(modelo.Id, modelo.Nombre, modelo.Orden, modelo.Activo, 0);
        return Results.Created($"/api/panel/modelos/{modelo.Id}", resultado);
    }

    private static async Task<IResult> ActualizarModelo(
        int id,
        ActualizarModeloDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var errores = ValidarNombreYOrden(dto.Nombre, dto.Orden, out var nombre);
        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var modelo = await bd.Modelos
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (modelo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el modelo solicitado.");
        }

        var normalizado = nombre.ToLowerInvariant();
        var duplicado = await bd.Modelos
            .AnyAsync(m => m.Id != id && m.Nombre.ToLower() == normalizado, cancellationToken);

        if (duplicado)
        {
            return ErroresApi.Conflicto("Ya existe un modelo con ese nombre.");
        }

        modelo.Nombre = nombre;
        modelo.Orden = dto.Orden;
        modelo.Activo = dto.Activo;

        await bd.SaveChangesAsync(cancellationToken);

        var cantidadEquipos = await bd.Equipos
            .CountAsync(e => e.ModeloId == id, cancellationToken);

        return Results.Ok(new ModeloPanelDto(modelo.Id, modelo.Nombre, modelo.Orden, modelo.Activo, cantidadEquipos));
    }

    private static async Task<IResult> EliminarModelo(
        int id,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var modelo = await bd.Modelos
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (modelo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el modelo solicitado.");
        }

        var tieneEquipos = await bd.Equipos
            .AnyAsync(e => e.ModeloId == id, cancellationToken);

        if (tieneEquipos)
        {
            return ErroresApi.Conflicto(
                "No se puede eliminar este modelo porque tiene equipos asociados. Desactívalo en su lugar.");
        }

        bd.Modelos.Remove(modelo);
        await bd.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static Dictionary<string, string[]> ValidarNombreYOrden(
        string? nombreEntrada,
        int orden,
        out string nombreLimpio)
    {
        var errores = new Dictionary<string, string[]>();
        nombreLimpio = nombreEntrada?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombreLimpio))
        {
            errores["nombre"] = ["Ingresa el nombre del modelo."];
        }
        else if (nombreLimpio.Length > 40)
        {
            errores["nombre"] = ["El nombre del modelo no puede superar los 40 caracteres."];
        }

        if (orden < 0)
        {
            errores["orden"] = ["El orden debe ser mayor o igual a 0."];
        }

        return errores;
    }
}
