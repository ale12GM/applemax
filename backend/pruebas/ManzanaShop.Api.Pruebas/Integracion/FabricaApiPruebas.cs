using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ManzanaShop.Api.Pruebas.Integracion;

[CollectionDefinition("BaseDatosIntegracion")]
public sealed class ColeccionBaseDatosIntegracion;

public sealed class FabricaApiPruebas : WebApplicationFactory<Program>
{
    public const string UsuarioInicialPrueba = "admin";
    public const string ContrasenaInicialPrueba = "ClaveInicial2026!";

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
    }

    public async Task ReiniciarBaseDatosAsync()
    {
        using var alcance = Services.CreateScope();
        var bd = alcance.ServiceProvider.GetRequiredService<ContextoBd>();
        var hasher = alcance.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

        await bd.Database.ExecuteSqlRawAsync("DROP SCHEMA IF EXISTS public CASCADE; CREATE SCHEMA public;");
        await bd.Database.MigrateAsync();

        var usuario = await bd.Usuarios.FirstAsync(u => u.Id == 1);
        usuario.NombreUsuario = UsuarioInicialPrueba;
        usuario.HashContrasena = hasher.HashPassword(usuario, ContrasenaInicialPrueba);
        usuario.DebeCambiarContrasena = true;
        usuario.ActualizadoEn = DateTimeOffset.UtcNow;

        await bd.SaveChangesAsync();
    }
}
