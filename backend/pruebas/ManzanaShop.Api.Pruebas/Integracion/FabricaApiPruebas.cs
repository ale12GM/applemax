using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Autenticacion;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ManzanaShop.Api.Pruebas.Integracion;

[CollectionDefinition("BaseDatosIntegracion")]
public sealed class ColeccionBaseDatosIntegracion;

public sealed class FabricaApiPruebas : WebApplicationFactory<Program>
{
    public const string UsuarioInicialPrueba = "admin";
    public const string ContrasenaInicialPrueba = "ClaveInicial2026!";

    public ServicioCloudinaryFalso CloudinaryFalso { get; } = new();

    public static readonly JsonSerializerOptions OpcionesJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static string? ObtenerCadenaPruebas()
    {
        var configuracion = new ConfigurationBuilder()
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        return configuracion.GetConnectionString("Pruebas");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var cadenaPruebas = ObtenerCadenaPruebas()
            ?? throw new InvalidOperationException(
                "Falta ConnectionStrings:Pruebas en user-secrets o variables de entorno.");

        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Principal", cadenaPruebas);
        builder.UseSetting("BaseDatos:AplicarMigracionesAlIniciar", "false");
        builder.UseSetting("Jwt:ClaveSecreta", "clave-secreta-solo-para-pruebas-integracion-2026-xyz");

        builder.ConfigureServices(servicios =>
        {
            servicios.RemoveAll<IServicioCloudinary>();
            servicios.AddSingleton<IServicioCloudinary>(CloudinaryFalso);
        });
    }

    public async Task ReiniciarBaseDatosAsync(bool debeCambiarContrasena = true)
    {
        using var alcance = Services.CreateScope();
        var bd = alcance.ServiceProvider.GetRequiredService<ContextoBd>();
        var hasher = alcance.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

        await bd.Database.ExecuteSqlRawAsync("DROP SCHEMA IF EXISTS public CASCADE; CREATE SCHEMA public;");
        await bd.Database.MigrateAsync();

        var usuario = await bd.Usuarios.FirstAsync(u => u.Id == 1);
        usuario.NombreUsuario = UsuarioInicialPrueba;
        usuario.HashContrasena = hasher.HashPassword(usuario, ContrasenaInicialPrueba);
        usuario.DebeCambiarContrasena = debeCambiarContrasena;
        usuario.ActualizadoEn = DateTimeOffset.UtcNow;

        await bd.SaveChangesAsync();
    }

    public async Task<HttpClient> CrearClienteAutenticadoAsync(bool debeCambiarContrasena = false)
    {
        await ReiniciarBaseDatosAsync(debeCambiarContrasena);
        var cliente = CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var respuesta = await cliente.PostAsJsonAsync(
            "/api/autenticacion/iniciar-sesion",
            new IniciarSesionDto(UsuarioInicialPrueba, ContrasenaInicialPrueba));
        respuesta.EnsureSuccessStatusCode();
        return cliente;
    }

    public static async Task<HttpResponseMessage> EliminarAsync(HttpClient cliente, string url)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, url);
        solicitud.Headers.Add("X-Solicitud", "panel");
        return await cliente.SendAsync(solicitud);
    }
}
