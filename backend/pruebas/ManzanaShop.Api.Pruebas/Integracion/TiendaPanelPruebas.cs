using System.Net;
using System.Net.Http.Json;
using ManzanaShop.Api.Comun;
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

    [Fact]
    public async Task ActualizarLogoTienda_ValidaCarpetaYEliminaLogoAnteriorEnCloudinary()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var baseDto = new ActualizarTiendaDto(
            "Manzana Shop",
            "Descripción",
            "59171234567",
            null,
            MostrarWhatsapp: true,
            MostrarEnBs: false,
            TipoCambioBs: null,
            Tema.Sistema,
            new ColoresTiendaDto(
                new ColoresModoDto("#1A1A1A", "#F9F9F9", "#FFFFFF", "#111111"),
                new ColoresModoDto("#1A1A1A", "#0B0B0C", "#1C1C1E", "#F5F5F7")));

        // Rechaza publicId de otra carpeta
        var respCarpetaInvalida = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { LogoPublicId = "manzana-shop/equipos/foto-1" },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.BadRequest, respCarpetaInvalida.StatusCode);

        // Guardar primer logo no intenta borrar nada
        var respLogo1 = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { LogoPublicId = "manzana-shop/tienda/logo-1" },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respLogo1.StatusCode);
        Assert.Empty(fabrica.CloudinaryFalso.PublicIdsEliminados);

        // Mantener el mismo logo no lo elimina
        var respMismoLogo = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { Nombre = "Manzana Shop 2", LogoPublicId = "manzana-shop/tienda/logo-1" },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respMismoLogo.StatusCode);
        Assert.Empty(fabrica.CloudinaryFalso.PublicIdsEliminados);

        // Si Cloudinary falla al reemplazar, devuelve 502 y conserva el logo anterior en BD
        fabrica.CloudinaryFalso.ErrorAlEliminar = new ExcepcionCloudinary(502, "Error simulado de Cloudinary.");
        var respFallo = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { LogoPublicId = "manzana-shop/tienda/logo-2" },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.BadGateway, respFallo.StatusCode);
        var trasFallo = await cliente.GetFromJsonAsync<TiendaPanelDto>("/api/panel/tienda", FabricaApiPruebas.OpcionesJson);
        Assert.Equal("manzana-shop/tienda/logo-1", trasFallo?.LogoPublicId);

        // Al reintentar, borra logo-1 y guarda logo-2
        fabrica.CloudinaryFalso.ErrorAlEliminar = null;
        var respLogo2 = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { LogoPublicId = "manzana-shop/tienda/logo-2" },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respLogo2.StatusCode);
        Assert.Equal(["manzana-shop/tienda/logo-1"], fabrica.CloudinaryFalso.PublicIdsEliminados);

        // Al quitar el logo (null), borra logo-2
        var respQuitar = await cliente.PutAsJsonAsync(
            "/api/panel/tienda",
            baseDto with { LogoPublicId = null },
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respQuitar.StatusCode);
        Assert.Equal(["manzana-shop/tienda/logo-1", "manzana-shop/tienda/logo-2"], fabrica.CloudinaryFalso.PublicIdsEliminados);
    }
}
