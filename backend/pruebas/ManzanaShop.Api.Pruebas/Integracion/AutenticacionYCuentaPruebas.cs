using System.Net;
using System.Net.Http.Json;
using ManzanaShop.Api.Funcionalidades.Autenticacion;
using ManzanaShop.Api.Funcionalidades.Cuenta;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ManzanaShop.Api.Pruebas.Integracion;

/// <summary>
/// Pruebas de integración contra PostgreSQL local (`manzana_shop_pruebas`).
/// Se omiten automáticamente si ConnectionStrings:Pruebas no está configurada aún.
/// </summary>
[Collection("BaseDatosIntegracion")]
public sealed class AutenticacionYCuentaPruebas
{
    private static bool HayCadenaPruebas => !string.IsNullOrWhiteSpace(FabricaApiPruebas.ObtenerCadenaPruebas());

    private static HttpClient CrearCliente(FabricaApiPruebas fabrica) =>
        fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

    [Fact]
    public async Task RutasProtegidas_Devuelven401SinSesion()
    {
        if (!HayCadenaPruebas) return;

        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync();
        using var cliente = CrearCliente(fabrica);

        var sesion = await cliente.GetAsync("/api/autenticacion/sesion");
        var cuenta = await cliente.PutAsJsonAsync(
            "/api/panel/cuenta",
            new ActualizarCuentaDto("x", "nuevo", "Contrasena123"));

        Assert.Equal(HttpStatusCode.Unauthorized, sesion.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, cuenta.StatusCode);
    }

    [Fact]
    public async Task IniciarSesionYActualizarCuenta_FuncionaDePuntaAPunta()
    {
        if (!HayCadenaPruebas) return;

        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync();
        using var cliente = CrearCliente(fabrica);

        var respuestaLogin = await cliente.PostAsJsonAsync(
            "/api/autenticacion/iniciar-sesion",
            new IniciarSesionDto(FabricaApiPruebas.UsuarioInicialPrueba, FabricaApiPruebas.ContrasenaInicialPrueba));

        Assert.Equal(HttpStatusCode.OK, respuestaLogin.StatusCode);
        var sesionInicial = await respuestaLogin.Content.ReadFromJsonAsync<SesionDto>();
        Assert.NotNull(sesionInicial);
        Assert.True(sesionInicial.DebeCambiarContrasena);

        var respuestaCuenta = await cliente.PutAsJsonAsync(
            "/api/panel/cuenta",
            new ActualizarCuentaDto(
                FabricaApiPruebas.ContrasenaInicialPrueba,
                "dueno@manzana.test",
                "NuevaClave2026!"));

        Assert.Equal(HttpStatusCode.OK, respuestaCuenta.StatusCode);
        var sesionActualizada = await respuestaCuenta.Content.ReadFromJsonAsync<SesionDto>();
        Assert.NotNull(sesionActualizada);
        Assert.Equal("dueno@manzana.test", sesionActualizada.Usuario);
        Assert.False(sesionActualizada.DebeCambiarContrasena);
    }

    [Fact]
    public async Task IniciarSesion_CincoFallosBloqueaCon429()
    {
        if (!HayCadenaPruebas) return;

        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync();
        using var cliente = CrearCliente(fabrica);

        for (var i = 0; i < 4; i++)
        {
            var r = await cliente.PostAsJsonAsync(
                "/api/autenticacion/iniciar-sesion",
                new IniciarSesionDto("admin", "mala-clave"));
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        }

        var quinto = await cliente.PostAsJsonAsync(
            "/api/autenticacion/iniciar-sesion",
            new IniciarSesionDto("admin", "mala-clave"));
        Assert.Equal(HttpStatusCode.TooManyRequests, quinto.StatusCode);
    }
}
