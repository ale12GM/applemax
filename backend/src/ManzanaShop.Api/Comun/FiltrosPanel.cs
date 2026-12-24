using System.Security.Claims;
using ManzanaShop.Api.Datos;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Comun;

/// <summary>
/// Marca un endpoint del panel como permitido aunque el usuario tenga cambio de contraseña pendiente.
/// </summary>
public sealed class PermitirConCambioContrasenaPendiente;

/// <summary>
/// Exige que las peticiones que modifican datos en /api/panel/* usen JSON o el encabezado X-Solicitud: panel.
/// </summary>
public sealed class FiltroProteccionCsrf : IEndpointFilter
{
    private static readonly HashSet<string> MetodosMutables = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var peticion = context.HttpContext.Request;
        if (!MetodosMutables.Contains(peticion.Method))
        {
            return next(context);
        }

        var esJson = peticion.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) == true;
        var tieneEncabezado = string.Equals(peticion.Headers["X-Solicitud"].ToString(), "panel", StringComparison.OrdinalIgnoreCase);

        if (!esJson && !tieneEncabezado)
        {
            return ValueTask.FromResult<object?>(
                ErroresApi.SolicitudInvalida("La solicitud debe enviarse en formato JSON o con el encabezado X-Solicitud: panel."));
        }

        return next(context);
    }
}

/// <summary>
/// Bloquea los endpoints de /api/panel/* con 403 mientras el usuario tenga debe_cambiar_contrasena = true.
/// </summary>
public sealed class FiltroCambioContrasenaObligatorio : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var endpoint = context.HttpContext.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<PermitirConCambioContrasenaPendiente>() is not null)
        {
            return await next(context);
        }

        var idTexto = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idTexto, out var usuarioId))
        {
            return ErroresApi.NoAutenticado();
        }

        var bd = context.HttpContext.RequestServices.GetRequiredService<ContextoBd>();
        var usuario = await bd.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId)
            .Select(u => new { u.DebeCambiarContrasena })
            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

        if (usuario is null)
        {
            return ErroresApi.NoAutenticado();
        }

        if (usuario.DebeCambiarContrasena)
        {
            return ErroresApi.CambioContrasenaPendiente();
        }

        return await next(context);
    }
}
