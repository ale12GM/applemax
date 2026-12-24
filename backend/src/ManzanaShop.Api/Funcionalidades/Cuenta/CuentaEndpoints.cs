using System.Security.Claims;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Autenticacion;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ManzanaShop.Api.Funcionalidades.Cuenta;

public static class CuentaEndpoints
{
    public static RouteGroupBuilder MapearCuenta(this RouteGroupBuilder grupoPanel)
    {
        grupoPanel.MapPut("/cuenta", ActualizarCuenta)
            .WithTags("Cuenta")
            .WithMetadata(new PermitirConCambioContrasenaPendiente())
            .Produces<SesionDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return grupoPanel;
    }

    private static async Task<IResult> ActualizarCuenta(
        ActualizarCuentaDto dto,
        ClaimsPrincipal principal,
        HttpContext contexto,
        ContextoBd bd,
        IPasswordHasher<Usuario> hasher,
        ServicioTokenJwt servicioJwt,
        IOptions<OpcionesJwt> opcionesJwt,
        IHostEnvironment entorno,
        CancellationToken cancellationToken)
    {
        var idTexto = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idTexto, out var usuarioId))
        {
            return ErroresApi.NoAutenticado();
        }

        var errores = new Dictionary<string, string[]>();
        var usuarioNuevo = dto.UsuarioNuevo?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(dto.ContrasenaActual))
        {
            errores["contrasenaActual"] = ["Ingresa tu contraseña actual."];
        }

        if (string.IsNullOrWhiteSpace(usuarioNuevo))
        {
            errores["usuarioNuevo"] = ["Ingresa un usuario o correo."];
        }
        else if (usuarioNuevo.Length > 100)
        {
            errores["usuarioNuevo"] = ["El usuario no puede superar los 100 caracteres."];
        }

        var errorContrasenaNueva = ValidadorContrasena.Validar(dto.ContrasenaNueva);
        if (errorContrasenaNueva is not null)
        {
            errores["contrasenaNueva"] = [errorContrasenaNueva];
        }

        if (errores.Count > 0)
        {
            return ErroresApi.Validacion(errores);
        }

        var usuario = await bd.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId, cancellationToken);
        if (usuario is null)
        {
            return ErroresApi.NoAutenticado();
        }

        if (!ValidadorContrasena.Verificar(hasher, usuario, dto.ContrasenaActual!))
        {
            return ErroresApi.Validacion(
                new Dictionary<string, string[]> { ["contrasenaActual"] = ["La contraseña actual no es correcta."] });
        }

        var usuarioNuevoNormalizado = usuarioNuevo.ToLowerInvariant();
        var duplicado = await bd.Usuarios.AnyAsync(
            u => u.Id != usuarioId && u.NombreUsuario.ToLower() == usuarioNuevoNormalizado,
            cancellationToken);

        if (duplicado)
        {
            return ErroresApi.Conflicto("Ese usuario ya está en uso.");
        }

        usuario.NombreUsuario = usuarioNuevo;
        usuario.HashContrasena = hasher.HashPassword(usuario, dto.ContrasenaNueva!);
        usuario.DebeCambiarContrasena = false;
        usuario.ActualizadoEn = DateTimeOffset.UtcNow;

        await bd.SaveChangesAsync(cancellationToken);

        // Renueva el JWT con el usuario actualizado.
        var token = servicioJwt.GenerarToken(usuario);
        var cookieOpciones = servicioJwt.CrearOpcionesCookie(entorno.IsProduction(), contexto.Request.IsHttps);
        contexto.Response.Cookies.Append(opcionesJwt.Value.NombreCookie, token, cookieOpciones);

        return Results.Ok(new SesionDto(usuario.NombreUsuario, usuario.DebeCambiarContrasena));
    }
}
