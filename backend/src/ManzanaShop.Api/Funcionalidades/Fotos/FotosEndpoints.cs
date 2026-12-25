using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Funcionalidades.Fotos;

public static class FotosEndpoints
{
    public static RouteGroupBuilder MapearFotosYCloudinary(this RouteGroupBuilder grupoPanel)
    {
        var grupoFotos = grupoPanel.MapGroup("/fotos")
            .WithTags("Fotos");

        grupoFotos.MapPost("/firma", GenerarFirma)
            .Produces<FirmaSubidaDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        var grupoFotosEquipo = grupoPanel.MapGroup("/equipos/{id:guid}/fotos")
            .WithTags("Fotos");

        grupoFotosEquipo.MapPost("/", RegistrarFoto)
            .Produces<FotoDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        grupoFotosEquipo.MapPut("/orden", ReordenarFotos)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupoFotosEquipo.MapDelete("/{fotoId:guid}", EliminarFoto)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        var grupoCloudinary = grupoPanel.MapGroup("/cloudinary")
            .WithTags("Cloudinary");

        grupoCloudinary.MapGet("/uso", ObtenerUso)
            .Produces<UsoCloudinaryDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return grupoPanel;
    }

    private static IResult GenerarFirma(
        SolicitarFirmaSubidaDto dto,
        IServicioCloudinary servicioCloudinary)
    {
        var destino = dto.Destino?.Trim().ToLowerInvariant();
        var carpeta = destino switch
        {
            "equipo" => OpcionesCloudinary.CarpetaEquipos,
            "logo" => OpcionesCloudinary.CarpetaTienda,
            _ => null
        };

        if (carpeta is null)
        {
            return ErroresApi.Validacion(new Dictionary<string, string[]>
            {
                ["destino"] = ["El destino debe ser 'equipo' o 'logo'."]
            });
        }

        try
        {
            var firma = servicioCloudinary.GenerarFirmaSubida(carpeta);
            return Results.Ok(firma);
        }
        catch (ExcepcionCloudinary ex)
        {
            return ErroresApi.ErrorCloudinary(ex);
        }
    }

    private static async Task<IResult> RegistrarFoto(
        Guid id,
        RegistrarFotoDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var errores = new Dictionary<string, string[]>();
        var publicId = dto.PublicId?.Trim() ?? string.Empty;

        if (!ValidadorComun.EsPublicIdValido(publicId, OpcionesCloudinary.CarpetaEquipos))
        {
            errores["publicId"] = ["El identificador de la foto no es válido."];
        }

        if (dto.Ancho <= 0)
        {
            errores["ancho"] = ["El ancho de la foto debe ser mayor que 0."];
        }

        if (dto.Alto <= 0)
        {
            errores["alto"] = ["El alto de la foto debe ser mayor que 0."];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var equipo = await bd.Equipos
            .Include(e => e.Fotos)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el equipo solicitado.");
        }

        if (equipo.Fotos.Any(f => string.Equals(f.PublicId, publicId, StringComparison.Ordinal)))
        {
            return ErroresApi.Conflicto("Esa foto ya está registrada en este equipo.");
        }

        var orden = equipo.Fotos.Count == 0
            ? 0
            : equipo.Fotos.Max(f => f.Orden) + 1;

        var ahora = DateTimeOffset.UtcNow;
        var foto = new FotoEquipo
        {
            Id = Guid.NewGuid(),
            EquipoId = equipo.Id,
            PublicId = publicId,
            Orden = orden,
            Ancho = dto.Ancho,
            Alto = dto.Alto,
            CreadoEn = ahora
        };

        bd.FotosEquipo.Add(foto);
        equipo.ActualizadoEn = ahora;
        await bd.SaveChangesAsync(cancellationToken);

        var respuesta = new FotoDto(foto.Id, foto.PublicId, foto.Orden, foto.Ancho, foto.Alto);
        return Results.Created($"/api/panel/equipos/{equipo.Id}/fotos/{foto.Id}", respuesta);
    }

    private static async Task<IResult> ReordenarFotos(
        Guid id,
        ReordenarFotosDto dto,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        if (dto.IdsFotos is null)
        {
            return ErroresApi.Validacion(new Dictionary<string, string[]>
            {
                ["idsFotos"] = ["Debes enviar la lista de identificadores de fotos."]
            });
        }

        var equipo = await bd.Equipos
            .Include(e => e.Fotos)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipo is null)
        {
            return ErroresApi.NoEncontrado("No se encontró el equipo solicitado.");
        }

        var idsExistentes = equipo.Fotos.Select(f => f.Id).ToHashSet();
        var idsUnicos = dto.IdsFotos.ToHashSet();

        if (idsUnicos.Count != dto.IdsFotos.Length)
        {
            return ErroresApi.Validacion(new Dictionary<string, string[]>
            {
                ["idsFotos"] = ["La lista contiene fotos repetidas."]
            });
        }

        if (idsUnicos.Count != idsExistentes.Count || !idsUnicos.SetEquals(idsExistentes))
        {
            return ErroresApi.Validacion(new Dictionary<string, string[]>
            {
                ["idsFotos"] = ["Debes incluir exactamente todas las fotos actuales del equipo."]
            });
        }

        var fotosPorId = equipo.Fotos.ToDictionary(f => f.Id);
        for (var i = 0; i < dto.IdsFotos.Length; i++)
        {
            fotosPorId[dto.IdsFotos[i]].Orden = i;
        }

        equipo.ActualizadoEn = DateTimeOffset.UtcNow;
        await bd.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> EliminarFoto(
        Guid id,
        Guid fotoId,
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

        var foto = equipo.Fotos.FirstOrDefault(f => f.Id == fotoId);
        if (foto is null)
        {
            return ErroresApi.NoEncontrado("No se encontró la foto solicitada.");
        }

        try
        {
            await servicioCloudinary.EliminarImagenAsync(foto.PublicId, cancellationToken);
        }
        catch (ExcepcionCloudinary ex)
        {
            return ErroresApi.ErrorCloudinary(ex);
        }

        bd.FotosEquipo.Remove(foto);
        equipo.Fotos.Remove(foto);

        var restantes = equipo.Fotos
            .OrderBy(f => f.Orden)
            .ThenBy(f => f.CreadoEn)
            .ToList();

        for (var i = 0; i < restantes.Count; i++)
        {
            restantes[i].Orden = i;
        }

        equipo.ActualizadoEn = DateTimeOffset.UtcNow;
        await bd.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> ObtenerUso(
        IServicioCloudinary servicioCloudinary,
        CancellationToken cancellationToken)
    {
        try
        {
            var uso = await servicioCloudinary.ObtenerUsoAsync(cancellationToken);
            return Results.Ok(uso);
        }
        catch (ExcepcionCloudinary ex)
        {
            return ErroresApi.ErrorCloudinary(ex);
        }
    }
}
