using System.Net;
using System.Net.Http.Json;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Tienda;

namespace ManzanaShop.Api.Pruebas.Integracion;

[Collection("BaseDatosIntegracion")]
public sealed class TiendaPanelPruebas
{
    [Fact]
    public async Task EndpointsTienda_ExigenSesionYCambioContrasena()
    {
        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync(debeCambiarContrasena: true);
        using var sinSesion = fabrica.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await sinSesion.GetAsync("/api/panel/tienda")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PostAsJsonAsync("/api/panel/tienda/colores/restablecer", new RestablecerColoresDto("claro"))).StatusCode);

        using var conCambioPendiente = await fabrica.CrearClienteAutenticadoAsync(debeCambiarContrasena: true);
        Assert.Equal(HttpStatusCode.Forbidden, (await conCambioPendiente.GetAsync("/api/panel/tienda")).StatusCode);
    }

    [Fact]
    public async Task ActualizarYRestablecerColoresTienda_FuncionaYValida()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var inicial = await cliente.GetFromJsonAsync<TiendaPanelDto>("/api/panel/tienda", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(inicial);
        Assert.Equal("Manzana Shop", inicial.Nombre);
        Assert.False(inicial.MostrarEnBs);

        // Falta tipoCambioBs cuando mostrarEnBs = true → 400
        var invalidoBs = new ActualizarTiendaDto(
            "Manzana Pro",
            "Descripción actualizada",
            "59171234567",
            "manzana-shop/tienda/logo-1",
            MostrarWhatsapp: false,
            MostrarEnBs: true,
            TipoCambioBs: null,
            Tema.Oscuro,
            new ColoresTiendaDto(
                new ColoresModoDto("#222222", "#eeeeee", "#ffffff", "#0055ff"),
                new ColoresModoDto("#000000", "#111111", "#222222", "#abcdef")));

        var respInvalida = await cliente.PutAsJsonAsync("/api/panel/tienda", invalidoBs, FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.BadRequest, respInvalida.StatusCode);

        // Actualización válida
        var valido = invalidoBs with { TipoCambioBs = 6.96m };
        var respValida = await cliente.PutAsJsonAsync("/api/panel/tienda", valido, FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respValida.StatusCode);

        var actualizada = await respValida.Content.ReadFromJsonAsync<TiendaPanelDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(actualizada);
        Assert.Equal("Manzana Pro", actualizada.Nombre);
        Assert.False(actualizada.MostrarWhatsapp);
        Assert.True(actualizada.MostrarEnBs);
        Assert.Equal(6.96m, actualizada.TipoCambioBs);
        Assert.Equal("#EEEEEE", actualizada.Colores.Claro.Fondo);
        Assert.Equal("#ABCDEF", actualizada.Colores.Oscuro.Acento);

        // Restablecer solo modo claro
        var respRest = await cliente.PostAsJsonAsync(
            "/api/panel/tienda/colores/restablecer",
            new RestablecerColoresDto("claro"),
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respRest.StatusCode);

        var restablecida = await respRest.Content.ReadFromJsonAsync<TiendaPanelDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(restablecida);
        Assert.Equal("#F9F9F9", restablecida.Colores.Claro.Fondo);
        Assert.Equal("#ABCDEF", restablecida.Colores.Oscuro.Acento);

        // Modo inválido → 400
        var respModoInvalido = await cliente.PostAsJsonAsync(
            "/api/panel/tienda/colores/restablecer",
            new RestablecerColoresDto("sepia"));
        Assert.Equal(HttpStatusCode.BadRequest, respModoInvalido.StatusCode);
    }
}
