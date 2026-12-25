using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Fotos;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Funcionalidades.Equipos;

public static class EquiposEndpoints
{
    private const decimal PrecioMaximo = 99_999_999.99m;

    public static RouteGroupBuilder MapearEquipos(this RouteGroupBuilder grupoPanel)
    {
        var grupo = grupoPanel.MapGroup("/equipos")
            .WithTags("Equipos");

        grupo.MapGet("/", ListarEquipos)
            .Produces<EquipoPanelDto[]>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        grupo.MapGet("/{id:guid}", ObtenerEquipo)
            .Produces<EquipoPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPost("/", CrearEquipo)
            .Produces<EquipoPanelDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        grupo.MapPut("/{id:guid}", ActualizarEquipo)
            .Produces<EquipoPanelDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPatch("/{id:guid}/estado", CambiarEstado)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapDelete("/{id:guid}", EliminarEquipo)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return grupoPanel;
    }

    private static async Task<IResult> ListarEquipos(
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var equipos = await bd.Equipos
            .AsNoTracking()
            .Include(e => e.Modelo)
            .Include(e => e.Fotos)
            .OrderBy(e => e.Estado == EstadoEquipo.Vendido)
            .ThenByDescending(e => e.CreadoEn)
            .ToListAsync(cancellationToken);

        return Results.Ok(equipos.Select(e => MapearDto(e)).ToArray());
    }

    private static async Task<IResult> ObtenerEquipo(
        Guid id,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var equipo = await bd.Equipos
            .AsNoTracking()
            .Include(e => e.Modelo)
            .Include(e => e.Fotos)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        return equipo is null
            ? ErroresApi.NoEncontrado("No se encontró el equipo solicitado.")
            : Results.Ok(MapearDto(equipo));
    }

    private static async Task<IResult> CrearEquipo(
        GuardarEquipoDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var errores = ValidarDatos(dto, out var datos);
        var modelo = await bd.Modelos
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == dto.ModeloId, cancellationToken);

        if (modelo is null)
        {
            errores["modeloId"] = ["El modelo seleccionado no existe."];
        }
        else if (!modelo.Activo)
        {
            errores["modeloId"] = ["El modelo seleccionado está desactivado."];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var ahora = DateTimeOffset.UtcNow;
        var equipo = new Equipo
        {
            Id = Guid.NewGuid(),
            ModeloId = modelo!.Id,
            CapacidadGb = dto.CapacidadGb,
            Color = datos.Color,
            PrecioUsd = datos.PrecioUsd,
            Condicion = dto.Condicion,
            Bateria = (short)dto.Bateria,
            PiezasCambiadas = datos.PiezasCambiadas,
            Descripcion = datos.Descripcion,
            Estado = EstadoEquipo.Disponible,
            Imei = datos.Imei,
            CreadoEn = ahora,
            ActualizadoEn = ahora
        };

        bd.Equipos.Add(equipo);
        await bd.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/panel/equipos/{equipo.Id}", MapearDto(equipo, modelo.Nombre));
    }

    private static async Task<IResult> ActualizarEquipo(
        Guid id,
        GuardarEquipoDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var equipo = await bd.Equipos
            .Include(e => e.Modelo)
            .Include(e => e.Fotos)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el equipo solicitado.");
        }

        var errores = ValidarDatos(dto, out var datos);
        var modelo = await bd.Modelos
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == dto.ModeloId, cancellationToken);

        if (modelo is null)
        {
            errores["modeloId"] = ["El modelo seleccionado no existe."];
        }
        else if (!modelo.Activo && modelo.Id != equipo.ModeloId)
        {
            errores["modeloId"] = ["El modelo seleccionado está desactivado."];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        equipo.ModeloId = modelo!.Id;
        equipo.CapacidadGb = dto.CapacidadGb;
        equipo.Color = datos.Color;
        equipo.PrecioUsd = datos.PrecioUsd;
        equipo.Condicion = dto.Condicion;
        equipo.Bateria = (short)dto.Bateria;
        equipo.PiezasCambiadas = datos.PiezasCambiadas;
        equipo.Descripcion = datos.Descripcion;
        equipo.Imei = datos.Imei;
        equipo.ActualizadoEn = DateTimeOffset.UtcNow;

        await bd.SaveChangesAsync(cancellationToken);
        return Results.Ok(MapearDto(equipo, modelo.Nombre));
    }

    private static async Task<IResult> CambiarEstado(
        Guid id,
        CambiarEstadoEquipoDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(dto.Estado))
        {
            return ErroresApi.Validacion(
                new Dictionary<string, string[]> { ["estado"] = ["Selecciona un estado válido."] });
        }

        var equipo = await bd.Equipos
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el equipo solicitado.");
        }

        equipo.Estado = dto.Estado;
        equipo.ActualizadoEn = DateTimeOffset.UtcNow;
        await bd.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> EliminarEquipo(
        Guid id,
        ContextoBd bd,
        IServicioCloudinary servicioCloudinary,
        CancellationToken cancellationToken)
    {
        var equipo = await bd.Equipos
            .Include(e => e.Fotos)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el equipo solicitado.");
        }

        if (equipo.Fotos.Count > 0)
        {
            try
            {
                await servicioCloudinary.EliminarImagenesAsync(
                    equipo.Fotos.Select(f => f.PublicId),
                    cancellationToken);
            }
            catch (ExcepcionCloudinary ex)
            {
                return ErroresApi.ErrorCloudinary(ex);
            }
        }

        bd.Equipos.Remove(equipo);
        await bd.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static Dictionary<string, string[]> ValidarDatos(
        GuardarEquipoDto dto,
        out DatosNormalizados datos)
    {
        var errores = new Dictionary<string, string[]>();

        if (!ValidadorComun.EsCapacidadValida(dto.CapacidadGb))
        {
            errores["capacidadGb"] = ["Selecciona una capacidad válida (64, 128, 256, 512 o 1024 GB)."];
        }

        var color = dto.Color?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(color))
        {
            errores["color"] = ["El color es obligatorio."];
        }
        else if (color.Length > 40)
        {
            errores["color"] = ["El color no puede superar los 40 caracteres."];
        }

        var precioUsd = Math.Round(dto.PrecioUsd, 2);
        if (precioUsd <= 0 || precioUsd > PrecioMaximo)
        {
            errores["precioUsd"] = ["El precio debe ser mayor que 0."];
        }

        if (!Enum.IsDefined(dto.Condicion))
        {
            errores["condicion"] = ["Selecciona una condición válida."];
        }

        if (dto.Bateria is < 0 or > 100)
        {
            errores["bateria"] = ["La batería debe ser un número entero entre 0 y 100."];
        }

        var piezas = string.IsNullOrWhiteSpace(dto.PiezasCambiadas) ? null : dto.PiezasCambiadas.Trim();
        if (piezas is { Length: > 300 })
        {
            errores["piezasCambiadas"] = ["El campo piezas cambiadas no puede superar los 300 caracteres."];
        }

        var descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
        if (descripcion is { Length: > 2000 })
        {
            errores["descripcion"] = ["La descripción no puede superar los 2.000 caracteres."];
        }

        var imei = string.IsNullOrWhiteSpace(dto.Imei)
            ? null
            : dto.Imei.Replace(" ", string.Empty, StringComparison.Ordinal).Trim();

        if (imei is not null && !ValidadorLuhn.EsImeiValido(imei))
        {
            errores["imei"] = ["El IMEI debe tener 15 dígitos válidos."];
        }

        datos = new DatosNormalizados(color, precioUsd, piezas, descripcion, imei);
        return errores;
    }

    internal static EquipoPanelDto MapearDto(Equipo e, string? nombreModelo = null)
    {
        var fotos = e.Fotos
            .OrderBy(f => f.Orden)
            .Select(f => new FotoDto(f.Id, f.PublicId, f.Orden, f.Ancho, f.Alto))
            .ToArray();

        return new EquipoPanelDto(
            e.Id,
            e.ModeloId,
            nombreModelo ?? e.Modelo.Nombre,
            e.CapacidadGb,
            e.Color,
            e.PrecioUsd,
            e.Condicion,
            e.Bateria,
            e.PiezasCambiadas,
            e.Descripcion,
            e.Estado,
            e.Imei?.Trim(),
            fotos.FirstOrDefault(),
            fotos,
            e.CreadoEn,
            e.ActualizadoEn);
    }

    private sealed record DatosNormalizados(
        string Color,
        decimal PrecioUsd,
        string? PiezasCambiadas,
        string? Descripcion,
        string? Imei);
}
