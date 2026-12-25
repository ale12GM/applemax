using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Autenticacion;
using ManzanaShop.Api.Funcionalidades.Cuenta;
using ManzanaShop.Api.Funcionalidades.Equipos;
using ManzanaShop.Api.Funcionalidades.Fotos;
using ManzanaShop.Api.Funcionalidades.Modelos;
using ManzanaShop.Api.Funcionalidades.Publico;
using ManzanaShop.Api.Funcionalidades.Tienda;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

if (args.Length > 0 && string.Equals(args[0], "generar-hash", StringComparison.OrdinalIgnoreCase))
{
    return ComandoGenerarHash.Ejecutar(args);
}

var esGeneracionOpenApi = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(opciones =>
{
    opciones.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    opciones.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
});

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi("v1");

builder.Services.Configure<OpcionesJwt>(builder.Configuration.GetSection(OpcionesJwt.Seccion));
var opcionesJwt = builder.Configuration.GetSection(OpcionesJwt.Seccion).Get<OpcionesJwt>() ?? new OpcionesJwt();

if (esGeneracionOpenApi && string.IsNullOrWhiteSpace(opcionesJwt.ClaveSecreta))
{
    opcionesJwt.ClaveSecreta = "clave-temporal-solo-para-generar-esquema-openapi";
}

builder.Services.AddDbContext<ContextoBd>((sp, opciones) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var cadena = config.GetConnectionString("Principal");
    if (esGeneracionOpenApi && string.IsNullOrWhiteSpace(cadena))
    {
        cadena = "Host=localhost;Port=5433;Database=manzana_shop;Username=manzana;Password=placeholder";
    }

    opciones.UseNpgsql(
        cadena,
        npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history"));
});

builder.Services.Configure<OpcionesCloudinary>(builder.Configuration.GetSection(OpcionesCloudinary.Seccion));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpClient<IServicioCloudinary, ServicioCloudinary>(cliente =>
{
    cliente.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddSingleton<ServicioTokenJwt>();
builder.Services.AddSingleton<ControlIntentosLogin>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = true;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = opcionesJwt.Emisor,
            ValidateAudience = true,
            ValidAudience = opcionesJwt.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = string.IsNullOrWhiteSpace(opcionesJwt.ClaveSecreta)
                ? null
                : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opcionesJwt.ClaveSecreta)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        opciones.Events = new JwtBearerEvents
        {
            OnMessageReceived = contexto =>
            {
                if (contexto.Request.Cookies.TryGetValue(opcionesJwt.NombreCookie, out var token))
                {
                    contexto.Token = token;
                }

                return Task.CompletedTask;
            },
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                contexto.Response.ContentType = "application/problem+json; charset=utf-8";
                await contexto.Response.WriteAsJsonAsync(ErroresApi.CrearProblemDetails(
                    StatusCodes.Status401Unauthorized,
                    "https://manzana-shop/errores/no-autenticado",
                    "Sin sesión",
                    "Inicia sesión para continuar."));
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(manejador =>
{
    manejador.Run(async contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        contexto.Response.ContentType = "application/problem+json; charset=utf-8";
        await contexto.Response.WriteAsJsonAsync(ErroresApi.CrearProblemDetails(
            StatusCodes.Status500InternalServerError,
            "https://manzana-shop/errores/interno",
            "Error inesperado",
            "Ocurrió un error inesperado. Intenta de nuevo."));
    });
});

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/{documentName}.json");
    app.MapScalarApiReference(opciones =>
    {
        opciones.Title = "Manzana Shop API";
    });
}

app.MapGet("/health", () => Results.Ok(new { estado = "ok" }))
    .WithTags("Sistema")
    .ExcludeFromDescription();

app.MapearPublico();
app.MapearAutenticacion();

var grupoPanel = app.MapGroup("/api/panel")
    .RequireAuthorization()
    .AddEndpointFilter<FiltroProteccionCsrf>()
    .AddEndpointFilter<FiltroCambioContrasenaObligatorio>();

grupoPanel.MapearCuenta();
grupoPanel.MapearTienda();
grupoPanel.MapearModelos();
grupoPanel.MapearEquipos();
grupoPanel.MapearFotosYCloudinary();

if (!esGeneracionOpenApi && app.Configuration.GetValue("BaseDatos:AplicarMigracionesAlIniciar", true))
{
    using var alcance = app.Services.CreateScope();
    var bd = alcance.ServiceProvider.GetRequiredService<ContextoBd>();
    await bd.Database.MigrateAsync();
}

app.Run();
return 0;

public partial class Program;
