using System.Net;
using System.Net.Http.Json;
using System.Text;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Equipos;
using ManzanaShop.Api.Funcionalidades.Fotos;

namespace ManzanaShop.Api.Pruebas.Integracion;

[Collection("BaseDatosIntegracion")]
public sealed class FotosYCloudinaryPruebas
{
    [Fact]
    public async Task EndpointsFotosYCloudinary_ExigenSesionCambioYCsrf()
    {
        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync(debeCambiarContrasena: true);
        var id = Guid.NewGuid();
        var fotoId = Guid.NewGuid();

        using var sinSesion = fabrica.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PostAsJsonAsync("/api/panel/fotos/firma", new SolicitarFirmaSubidaDto("equipo"), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PostAsJsonAsync($"/api/panel/equipos/{id}/fotos", new RegistrarFotoDto("manzana-shop/equipos/a", 800, 600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PutAsJsonAsync($"/api/panel/equipos/{id}/fotos/orden", new ReordenarFotosDto([]), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await FabricaApiPruebas.EliminarAsync(sinSesion, $"/api/panel/equipos/{id}/fotos/{fotoId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.GetAsync("/api/panel/cloudinary/uso")).StatusCode);

        using var conCambioPendiente = await fabrica.CrearClienteAutenticadoAsync(debeCambiarContrasena: true);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await conCambioPendiente.PostAsJsonAsync("/api/panel/fotos/firma", new SolicitarFirmaSubidaDto("equipo"), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await conCambioPendiente.PostAsJsonAsync($"/api/panel/equipos/{id}/fotos", new RegistrarFotoDto("manzana-shop/equipos/a", 800, 600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await conCambioPendiente.PutAsJsonAsync($"/api/panel/equipos/{id}/fotos/orden", new ReordenarFotosDto([]), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await FabricaApiPruebas.EliminarAsync(conCambioPendiente, $"/api/panel/equipos/{id}/fotos/{fotoId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await conCambioPendiente.GetAsync("/api/panel/cloudinary/uso")).StatusCode);

        using var autenticado = await fabrica.CrearClienteAutenticadoAsync();
        using var postSinCsrf = new HttpRequestMessage(HttpMethod.Post, "/api/panel/fotos/firma")
        {
            Content = new StringContent("{\"destino\":\"equipo\"}", Encoding.UTF8, "text/plain")
        };
        // Minimal API rechaza text/plain con 415 antes del handler; bloquea envíos cross-site tipo formulario.
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, (await autenticado.SendAsync(postSinCsrf)).StatusCode);

        using var deleteSinCsrf = new HttpRequestMessage(HttpMethod.Delete, $"/api/panel/equipos/{id}/fotos/{fotoId}");
        Assert.Equal(HttpStatusCode.BadRequest, (await autenticado.SendAsync(deleteSinCsrf)).StatusCode);
    }

    [Fact]
    public async Task GenerarFirma_ValidaDestinoYNoExponeApiSecret()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var respEquipo = await cliente.PostAsJsonAsync("/api/panel/fotos/firma", new SolicitarFirmaSubidaDto("equipo"), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respEquipo.StatusCode);
        var crudo = await respEquipo.Content.ReadAsStringAsync();
        Assert.DoesNotContain(ServicioCloudinaryFalso.ApiSecretPrueba, crudo, StringComparison.Ordinal);
        Assert.DoesNotContain("apiSecret", crudo, StringComparison.OrdinalIgnoreCase);

        var firmaEquipo = await respEquipo.Content.ReadFromJsonAsync<FirmaSubidaDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(firmaEquipo);
        Assert.Equal(OpcionesCloudinary.CarpetaEquipos, firmaEquipo.Carpeta);
        Assert.Equal(ServicioCloudinaryFalso.CloudNamePrueba, firmaEquipo.CloudName);
        Assert.Equal(ServicioCloudinaryFalso.ApiKeyPrueba, firmaEquipo.ApiKey);

        var respLogo = await cliente.PostAsJsonAsync("/api/panel/fotos/firma", new SolicitarFirmaSubidaDto("logo"), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.OK, respLogo.StatusCode);
        var firmaLogo = await respLogo.Content.ReadFromJsonAsync<FirmaSubidaDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(firmaLogo);
        Assert.Equal(OpcionesCloudinary.CarpetaTienda, firmaLogo.Carpeta);

        var respInvalido = await cliente.PostAsJsonAsync("/api/panel/fotos/firma", new SolicitarFirmaSubidaDto("banner"), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.BadRequest, respInvalido.StatusCode);
    }

    [Fact]
    public async Task FlujoCompletoFotos_AltaReordenamientoBorradoSinHuecosYCloudinary()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var equipo = await CrearEquipoPruebaAsync(cliente);

        // Validaciones de entrada
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos",
                new RegistrarFotoDto("otra-carpeta/foto", 1200, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos",
                new RegistrarFotoDto("manzana-shop/tienda/logo", 1200, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos",
                new RegistrarFotoDto("manzana-shop/equipos/foto con espacio", 1200, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos",
                new RegistrarFotoDto("manzana-shop/equipos/invalida", 0, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{Guid.NewGuid()}/fotos",
                new RegistrarFotoDto("manzana-shop/equipos/f1", 1200, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);

        // Registrar 3 fotos (se agregan al final: orden 0, 1, 2)
        var f1 = await RegistrarFotoAsync(cliente, equipo.Id, "manzana-shop/equipos/f1");
        var f2 = await RegistrarFotoAsync(cliente, equipo.Id, "manzana-shop/equipos/f2");
        var f3 = await RegistrarFotoAsync(cliente, equipo.Id, "manzana-shop/equipos/f3");
        Assert.Equal(0, f1.Orden);
        Assert.Equal(1, f2.Orden);
        Assert.Equal(2, f3.Orden);

        // No permite registrar la misma foto dos veces en el mismo equipo (409)
        Assert.Equal(HttpStatusCode.Conflict,
            (await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos",
                new RegistrarFotoDto("manzana-shop/equipos/f1", 1200, 1600), FabricaApiPruebas.OpcionesJson)).StatusCode);

        // Validaciones de reordenamiento
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PutAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos/orden",
                new ReordenarFotosDto([f1.Id, f1.Id, f2.Id]), FabricaApiPruebas.OpcionesJson)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await cliente.PutAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos/orden",
                new ReordenarFotosDto([f1.Id, f2.Id]), FabricaApiPruebas.OpcionesJson)).StatusCode);

        // Reordenar: f3 pasa a portada (0), f1 -> 1, f2 -> 2
        var respOrden = await cliente.PutAsJsonAsync($"/api/panel/equipos/{equipo.Id}/fotos/orden",
            new ReordenarFotosDto([f3.Id, f1.Id, f2.Id]), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.NoContent, respOrden.StatusCode);

        var trasReorden = await cliente.GetFromJsonAsync<EquipoPanelDto>($"/api/panel/equipos/{equipo.Id}", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(trasReorden);
        Assert.Equal([f3.Id, f1.Id, f2.Id], trasReorden.Fotos.Select(f => f.Id).ToArray());
        Assert.Equal([0, 1, 2], trasReorden.Fotos.Select(f => f.Orden).ToArray());
        Assert.Equal(f3.Id, trasReorden.Portada?.Id);

        // Eliminar portada (f3): se borra en Cloudinary y se recompactan las restantes (f1 -> 0, f2 -> 1)
        var respBorrar = await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/equipos/{equipo.Id}/fotos/{f3.Id}");
        Assert.Equal(HttpStatusCode.NoContent, respBorrar.StatusCode);
        Assert.Contains("manzana-shop/equipos/f3", fabrica.CloudinaryFalso.PublicIdsEliminados);

        var trasBorrar = await cliente.GetFromJsonAsync<EquipoPanelDto>($"/api/panel/equipos/{equipo.Id}", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(trasBorrar);
        Assert.Equal([f1.Id, f2.Id], trasBorrar.Fotos.Select(f => f.Id).ToArray());
        Assert.Equal([0, 1], trasBorrar.Fotos.Select(f => f.Orden).ToArray());
        Assert.Equal(f1.Id, trasBorrar.Portada?.Id);

        Assert.Equal(HttpStatusCode.NotFound,
            (await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/equipos/{equipo.Id}/fotos/{f3.Id}")).StatusCode);

        // Si Cloudinary falla al eliminar el equipo, el equipo NO se borra de la BD
        fabrica.CloudinaryFalso.ErrorAlEliminar = new ExcepcionCloudinary(502, "Error simulado de Cloudinary.");
        var respEquipoFallo = await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/equipos/{equipo.Id}");
        Assert.Equal(HttpStatusCode.BadGateway, respEquipoFallo.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/panel/equipos/{equipo.Id}")).StatusCode);

        // Al reintentar, borra todas las fotos restantes en Cloudinary y elimina el equipo en BD
        fabrica.CloudinaryFalso.ErrorAlEliminar = null;
        var respEquipoOk = await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/equipos/{equipo.Id}");
        Assert.Equal(HttpStatusCode.NoContent, respEquipoOk.StatusCode);
        Assert.Contains("manzana-shop/equipos/f1", fabrica.CloudinaryFalso.PublicIdsEliminados);
        Assert.Contains("manzana-shop/equipos/f2", fabrica.CloudinaryFalso.PublicIdsEliminados);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/panel/equipos/{equipo.Id}")).StatusCode);
    }

    [Fact]
    public async Task ObtenerUsoCloudinary_DevuelveUsoYManejaError502()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var uso = await cliente.GetFromJsonAsync<UsoCloudinaryDto>("/api/panel/cloudinary/uso", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(uso);
        Assert.Equal(1.8m, uso.CreditosUsados);
        Assert.Equal(25m, uso.CreditosLimite);
        Assert.Equal(7.2m, uso.Porcentaje);
        Assert.Equal(125_829_120L, uso.AlmacenamientoBytes);
        Assert.Equal(966_367_641L, uso.AnchoBandaBytes);
        Assert.Equal(780L, uso.Transformaciones);

        fabrica.CloudinaryFalso.ErrorAlConsultarUso = new ExcepcionCloudinary(502, "Error al consultar Cloudinary.");
        var respError = await cliente.GetAsync("/api/panel/cloudinary/uso");
        Assert.Equal(HttpStatusCode.BadGateway, respError.StatusCode);
    }

    private static async Task<EquipoPanelDto> CrearEquipoPruebaAsync(HttpClient cliente)
    {
        var resp = await cliente.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
            ModeloId: 11,
            CapacidadGb: 256,
            Color: "Titanio Natural",
            PrecioUsd: 980m,
            Condicion: Condicion.Seminuevo,
            Bateria: 93,
            PiezasCambiadas: null,
            Descripcion: "Prueba de fotos.",
            Imei: null), FabricaApiPruebas.OpcionesJson);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<EquipoPanelDto>(FabricaApiPruebas.OpcionesJson))!;
    }

    private static async Task<FotoDto> RegistrarFotoAsync(HttpClient cliente, Guid equipoId, string publicId)
    {
        var resp = await cliente.PostAsJsonAsync($"/api/panel/equipos/{equipoId}/fotos",
            new RegistrarFotoDto(publicId, 1200, 1600), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        return (await resp.Content.ReadFromJsonAsync<FotoDto>(FabricaApiPruebas.OpcionesJson))!;
    }
}
