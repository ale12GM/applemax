using Microsoft.AspNetCore.Mvc;

namespace ManzanaShop.Api.Comun;

public static class ErroresApi
{
    public static IResult Validacion(IDictionary<string, string[]> errores, string detalle = "Revisa los datos ingresados.")
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/validacion",
            title: "Datos inválidos",
            detail: detalle,
            statusCode: StatusCodes.Status400BadRequest,
            extensions: new Dictionary<string, object?> { ["errors"] = errores });
    }

    public static IResult NoAutenticado(string detalle = "Inicia sesión para continuar.")
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/no-autenticado",
            title: "Sin sesión",
            detail: detalle,
            statusCode: StatusCodes.Status401Unauthorized);
    }

    public static IResult CredencialesInvalidas()
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/credenciales-invalidas",
            title: "No se pudo iniciar sesión",
            detail: "Usuario o contraseña incorrectos.",
            statusCode: StatusCodes.Status401Unauthorized);
    }

    public static IResult CambioContrasenaPendiente()
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/cambio-contrasena-requerido",
            title: "Cambio de credenciales obligatorio",
            detail: "Debes cambiar tu usuario y contraseña antes de usar el panel.",
            statusCode: StatusCodes.Status403Forbidden);
    }

    public static IResult DemasiadosIntentos()
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/demasiados-intentos",
            title: "Demasiados intentos",
            detail: "Hiciste demasiados intentos. Espera unos minutos e intenta de nuevo.",
            statusCode: StatusCodes.Status429TooManyRequests);
    }

    public static IResult NoEncontrado(string detalle = "No se encontró el recurso solicitado.")
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/no-encontrado",
            title: "No encontrado",
            detail: detalle,
            statusCode: StatusCodes.Status404NotFound);
    }

    public static IResult Conflicto(string detalle)
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/conflicto",
            title: "No se pudo completar la acción",
            detail: detalle,
            statusCode: StatusCodes.Status409Conflict);
    }

    public static IResult SolicitudInvalida(string detalle)
    {
        return Results.Problem(
            type: "https://manzana-shop/errores/solicitud-invalida",
            title: "Solicitud no válida",
            detail: detalle,
            statusCode: StatusCodes.Status400BadRequest);
    }

    public static IResult ErrorCloudinary(ExcepcionCloudinary excepcion)
    {
        var tipo = excepcion.CodigoHttp == StatusCodes.Status503ServiceUnavailable
            ? "https://manzana-shop/errores/servicio-no-configurado"
            : "https://manzana-shop/errores/servicio-externo";
        var titulo = excepcion.CodigoHttp == StatusCodes.Status503ServiceUnavailable
            ? "Servicio no configurado"
            : "Error al comunicarse con Cloudinary";

        return Results.Problem(
            type: tipo,
            title: titulo,
            detail: excepcion.Message,
            statusCode: excepcion.CodigoHttp);
    }

    public static ProblemDetails CrearProblemDetails(int status, string tipo, string titulo, string detalle) => new()
    {
        Status = status,
        Type = tipo,
        Title = titulo,
        Detail = detalle
    };
}
