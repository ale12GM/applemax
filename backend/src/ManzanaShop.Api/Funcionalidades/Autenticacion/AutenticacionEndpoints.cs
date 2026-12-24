using System.Security.Claims;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ManzanaShop.Api.Funcionalidades.Autenticacion;

public static class AutenticacionEndpoints
{
    public static IEndpointRouteBuilder MapearAutenticacion(this IEndpointRouteBuilder rutas)
    {
        var grupo = rutas.MapGroup("/api/autenticacion")
            .WithTags("Autenticación");

        grupo.MapPost("/iniciar-sesion", IniciarSesion)
            .Produces<SesionDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        grupo.MapPost("/cerrar-sesion", CerrarSesion)
            .Produces(StatusCodes.Status204NoContent);

        grupo.MapGet("/sesion", ObtenerSesion)
            .RequireAuthorization()
            .Produces<SesionDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return rutas;
    }

    private static async Task<IResult> IniciarSesion(
        IniciarSesionDto dto,
        HttpContext contexto,
        ContextoBd bd,
        IPasswordHasher<Usuario> hasher,
        ServicioTokenJwt servicioJwt,
        ControlIntentosLogin controlIntentos,
        IOptions<OpcionesJwt> opcionesJwt,
        IHostEnvironment entorno,
        CancellationToken cancellationToken)
    {
        var ip = contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
        if (controlIntentos.EstaBloqueada(ip))
        {
            return ErroresApi.DemasiadosIntentos();
        }

        var errores = new Dictionary<string, string[]>();
        var usuarioLimpio = dto.Usuario?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(usuarioLimpio))
        {
            errores["usuario"] = ["Ingresa tu usuario o correo."];
        }

        if (string.IsNullOrEmpty(dto.Contrasena))
        {
            errores["contrasena"] = ["Ingresa tu contraseña."];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var usuarioNormalizado = usuarioLimpio.ToLowerInvariant();
        var usuario = await bd.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == usuarioNormalizado, cancellationToken);

        if (usuario is null || !ValidadorContrasena.Verificar(hasher, usuario, dto.Contrasena!))
        {
            controlIntentos.RegistrarFallo(ip);
            if (controlIntentos.EstaBloqueada(ip))
            {
                return ErroresApi.DemasiadosIntentos();
            }

            return ErroresApi.CredencialesInvalidas();
        }

        controlIntentos.Limpiar(ip);

        var token = servicioJwt.GenerarToken(usuario);
        var cookieOpciones = servicioJwt.CrearOpcionesCookie(entorno.IsProduction(), contexto.Request.IsHttps);
        contexto.Response.Cookies.Append(opcionesJwt.Value.NombreCookie, token, cookieOpciones);

        return Results.Ok(new SesionDto(usuario.NombreUsuario, usuario.DebeCambiarContrasena));
    }

    private static IResult CerrarSesion(
        HttpContext contexto,
        ServicioTokenJwt servicioJwt,
        IOptions<OpcionesJwt> opcionesJwt,
        IHostEnvironment entorno)
    {
        var cookieOpciones = servicioJwt.CrearOpcionesCookieBorrado(entorno.IsProduction(), contexto.Request.IsHttps);
        contexto.Response.Cookies.Delete(opcionesJwt.Value.NombreCookie, cookieOpciones);
        return Results.NoContent();
    }

    private static async Task<IResult> ObtenerSesion(
        ClaimsPrincipal principal,
        ContextoBd bd,
        CancellationToken cancellationToken)
    {
        var idTexto = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idTexto, out var usuarioId))
        {
            return ErroresApi.NoAutenticado();
        }

        var usuario = await bd.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId)
            .Select(u => new SesionDto(u.NombreUsuario, u.DebeCambiarContrasena))
            .FirstOrDefaultAsync(cancellationToken);

        return usuario is null ? ErroresApi.NoAutenticado() : Results.Ok(usuario);
    }
}
