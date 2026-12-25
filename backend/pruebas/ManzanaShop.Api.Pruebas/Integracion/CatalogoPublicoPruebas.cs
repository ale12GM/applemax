using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Equipos;
using ManzanaShop.Api.Funcionalidades.Fotos;
using ManzanaShop.Api.Funcionalidades.Modelos;
using ManzanaShop.Api.Funcionalidades.Publico;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ManzanaShop.Api.Pruebas.Integracion;

[Collection("BaseDatosIntegracion")]
public sealed class CatalogoPublicoPruebas
{
    private const string ImeiDisponible = "356938035643809";
    private const string ImeiReservado = "354892104512340";
    private const string ImeiVendido = "352099001761481";

    [Fact]
    public async Task NingunEndpointPublicoExponeImeiNiUuidCompleto_Rnf05()
    {
        using var fabrica = new FabricaApiPruebas();
        using var panel = await fabrica.CrearClienteAutenticadoAsync();

        var disponible = await CrearEquipoConFotoAsync(panel, 11, 256, "Titanio Natural", 990m, Condicion.Seminuevo, 95, ImeiDisponible);
        var reservado = await CrearEquipoConFotoAsync(panel, 14, 128, "Azul Pacífico", 720m, Condicion.Usado, 87, ImeiReservado);
        await CambiarEstadoAsync(panel, reservado.Id, EstadoEquipo.Reservado);

        var vendido = await CrearEquipoConFotoAsync(panel, 22, 64, "Negro", 290m, Condicion.Usado, 79, ImeiVendido);
        await CambiarEstadoAsync(panel, vendido.Id, EstadoEquipo.Vendido);

        var slugDisponible = GeneradorSlugPublico.ConstruirSlug(disponible.Id, disponible.Modelo, disponible.CapacidadGb);
        var idCortoDisponible = GeneradorSlugPublico.ConstruirIdCorto(disponible.Id);

        using var publico = fabrica.CreateClient();
        string[] rutas =
        [
            "/api/publico/tienda",
            "/api/publico/modelos",
            "/api/publico/equipos",
            $"/api/publico/equipos/{slugDisponible}",
            $"/api/publico/equipos/{idCortoDisponible}",
            $"/api/publico/equipos/{disponible.Id}"
        ];

        string[] valoresProhibidos =
        [
            ImeiDisponible,
            ImeiReservado,
            ImeiVendido,
            disponible.Id.ToString(),
            disponible.Id.ToString("N"),
            reservado.Id.ToString(),
            reservado.Id.ToString("N"),
            vendido.Id.ToString(),
            vendido.Id.ToString("N")
        ];

        foreach (var ruta in rutas)
        {
            var resp = await publico.GetAsync(ruta);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

            var crudo = await resp.Content.ReadAsStringAsync();
            AssertNoContieneClaveImei(crudo, ruta);

            foreach (var prohibido in valoresProhibidos)
            {
                Assert.DoesNotContain(prohibido, crudo, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Fact]
    public async Task EquiposVendidosNoAparecenEnListadoDevuelven404YSuModeloDesaparece()
    {
        using var fabrica = new FabricaApiPruebas();
        using var panel = await fabrica.CrearClienteAutenticadoAsync();

        var activo = await CrearEquipoConFotoAsync(panel, 11, 256, "Titanio Natural", 990m, Condicion.Seminuevo, 95, ImeiDisponible);
        var unicoDelModelo = await CrearEquipoConFotoAsync(panel, 22, 64, "Negro", 290m, Condicion.Usado, 79, ImeiVendido);
        await CambiarEstadoAsync(panel, unicoDelModelo.Id, EstadoEquipo.Vendido);

        // Modelo inactivo con un equipo disponible tampoco debe aparecer en /api/publico/modelos
        var modeloInactivo = await CrearEquipoConFotoAsync(panel, 20, 128, "Blanco", 450m, Condicion.Usado, 85, null);
        await panel.PutAsJsonAsync($"/api/panel/modelos/{modeloInactivo.ModeloId}",
            new ActualizarModeloDto(modeloInactivo.Modelo, 20, Activo: false), FabricaApiPruebas.OpcionesJson);

        using var publico = fabrica.CreateClient();

        var listado = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(listado);
        var idCortoActivo = GeneradorSlugPublico.ConstruirIdCorto(activo.Id);
        var idCortoVendido = GeneradorSlugPublico.ConstruirIdCorto(unicoDelModelo.Id);
        var slugVendido = GeneradorSlugPublico.ConstruirSlug(unicoDelModelo.Id, unicoDelModelo.Modelo, unicoDelModelo.CapacidadGb);

        Assert.Contains(listado, e => e.Id == idCortoActivo);
        Assert.DoesNotContain(listado, e => e.Id == idCortoVendido);

        // 404 en detalle por slug, idCorto y UUID completo
        Assert.Equal(HttpStatusCode.NotFound, (await publico.GetAsync($"/api/publico/equipos/{slugVendido}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await publico.GetAsync($"/api/publico/equipos/{idCortoVendido}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await publico.GetAsync($"/api/publico/equipos/{unicoDelModelo.Id}")).StatusCode);

        // Modelos: solo activo con equipos visibles
        var modelos = await publico.GetFromJsonAsync<ModeloPublicoDto[]>("/api/publico/modelos", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(modelos);
        Assert.Single(modelos);
        Assert.Equal(activo.ModeloId, modelos[0].Id);
        Assert.DoesNotContain(modelos, m => m.Id == unicoDelModelo.ModeloId);
        Assert.DoesNotContain(modelos, m => m.Id == modeloInactivo.ModeloId);
    }

    [Fact]
    public async Task ListadoOrdenaRecientesPrimeroYReservadosAlFinalYAplicaTodosLosFiltros()
    {
        using var fabrica = new FabricaApiPruebas();
        using var panel = await fabrica.CrearClienteAutenticadoAsync();

        var antiguo = await CrearEquipoConFotoAsync(panel, 18, 128, "Azul Pacífico", 620m, Condicion.Usado, 84, null);
        var reciente = await CrearEquipoConFotoAsync(panel, 11, 256, "Titanio Natural", 1050m, Condicion.Seminuevo, 95, null);
        var reservadoNuevo = await CrearEquipoConFotoAsync(panel, 11, 1024, "Titanio Negro", 1400m, Condicion.Nuevo, 100, null);
        await CambiarEstadoAsync(panel, reservadoNuevo.Id, EstadoEquipo.Reservado);

        // Fijar fechas exactas para que el orden no dependa del reloj del test
        var baseTiempo = new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
        using (var alcance = fabrica.Services.CreateScope())
        {
            var bd = alcance.ServiceProvider.GetRequiredService<ContextoBd>();
            var eqAntiguo = await bd.Equipos.FirstAsync(e => e.Id == antiguo.Id);
            var eqReciente = await bd.Equipos.FirstAsync(e => e.Id == reciente.Id);
            var eqReservado = await bd.Equipos.FirstAsync(e => e.Id == reservadoNuevo.Id);
            eqAntiguo.CreadoEn = baseTiempo;
            eqReciente.CreadoEn = baseTiempo.AddHours(2);
            eqReservado.CreadoEn = baseTiempo.AddHours(5);
            await bd.SaveChangesAsync();
        }

        using var publico = fabrica.CreateClient();

        // Orden: reciente (disponible), antiguo (disponible), reservadoNuevo (reservado al final)
        var todos = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(todos);
        Assert.Equal(
            [
                GeneradorSlugPublico.ConstruirIdCorto(reciente.Id),
                GeneradorSlugPublico.ConstruirIdCorto(antiguo.Id),
                GeneradorSlugPublico.ConstruirIdCorto(reservadoNuevo.Id)
            ],
            todos.Select(t => t.Id).ToArray());

        // Filtro modelo
        var porModelo = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>($"/api/publico/equipos?modelo={reciente.ModeloId}", FabricaApiPruebas.OpcionesJson);
        Assert.Equal(2, porModelo!.Length);

        // Filtro capacidadGb
        var porCap = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?capacidadGb=1024", FabricaApiPruebas.OpcionesJson);
        Assert.Single(porCap!);
        Assert.Equal(EstadoEquipoPublico.Reservado, porCap![0].Estado);

        // Filtro condicion
        var porCond = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?condicion=usado", FabricaApiPruebas.OpcionesJson);
        Assert.Single(porCond!);
        Assert.Equal(Condicion.Usado, porCond![0].Condicion);

        // Filtro precioMin + precioMax
        var porPrecio = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?precioMin=700&precioMax=1200", FabricaApiPruebas.OpcionesJson);
        Assert.Single(porPrecio!);
        Assert.Equal(1050m, porPrecio![0].PrecioUsd);

        // Filtro bateriaMin
        var porBateria = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?bateriaMin=95", FabricaApiPruebas.OpcionesJson);
        Assert.Equal(2, porBateria!.Length);

        // Búsqueda q sin mayúsculas ni tildes en modelo + color (multi-término)
        var porTexto = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?q=pacifico%20IPHONE", FabricaApiPruebas.OpcionesJson);
        Assert.Single(porTexto!);
        Assert.Equal("Azul Pacífico", porTexto![0].Color);

        var porTextoConTilde = await publico.GetFromJsonAsync<TarjetaEquipoDto[]>("/api/publico/equipos?q=PAC%C3%8DFICO%20azul", FabricaApiPruebas.OpcionesJson);
        Assert.Single(porTextoConTilde!);

        // Validaciones 400
        Assert.Equal(HttpStatusCode.BadRequest, (await publico.GetAsync("/api/publico/equipos?condicion=roto")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await publico.GetAsync("/api/publico/equipos?precioMin=1000&precioMax=500")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await publico.GetAsync("/api/publico/equipos?bateriaMin=120")).StatusCode);
    }

    [Fact]
    public async Task DetallePorSlugYTiendaPublica_RespondenCorrectamente()
    {
        using var fabrica = new FabricaApiPruebas();
        using var panel = await fabrica.CrearClienteAutenticadoAsync();

        var equipo = await CrearEquipoConFotoAsync(panel, 11, 256, "Titanio Natural", 990m, Condicion.Seminuevo, 95, ImeiDisponible);
        var slug = GeneradorSlugPublico.ConstruirSlug(equipo.Id, equipo.Modelo, equipo.CapacidadGb);
        var idCorto = GeneradorSlugPublico.ConstruirIdCorto(equipo.Id);

        using var publico = fabrica.CreateClient();

        var detalle = await publico.GetFromJsonAsync<EquipoPublicoDto>($"/api/publico/equipos/{slug}", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(detalle);
        Assert.Equal(idCorto, detalle.Id);
        Assert.Equal(slug, detalle.Slug);
        Assert.Equal("iPhone 15 Pro", detalle.Modelo);
        Assert.Single(detalle.Fotos);
        Assert.NotNull(detalle.Portada);
        Assert.Equal(EstadoEquipoPublico.Disponible, detalle.Estado);

        Assert.Equal(HttpStatusCode.NotFound, (await publico.GetAsync("/api/publico/equipos/invalido")).StatusCode);

        var tienda = await publico.GetFromJsonAsync<TiendaPublicaDto>("/api/publico/tienda", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(tienda);
        Assert.Equal("Manzana Shop", tienda.Nombre);
        Assert.True(tienda.MostrarWhatsapp);
        Assert.False(tienda.MostrarEnBs);
        var crudoTienda = await (await publico.GetAsync("/api/publico/tienda")).Content.ReadAsStringAsync();
        Assert.DoesNotContain("actualizadoEn", crudoTienda, StringComparison.OrdinalIgnoreCase);
    }

    private static void AssertNoContieneClaveImei(string jsonCrudo, string ruta)
    {
        using var doc = JsonDocument.Parse(jsonCrudo);
        VerificarElementoSinImei(doc.RootElement, ruta);
    }

    private static void VerificarElementoSinImei(JsonElement elemento, string ruta)
    {
        switch (elemento.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var prop in elemento.EnumerateObject())
                {
                    Assert.False(
                        string.Equals(prop.Name, "imei", StringComparison.OrdinalIgnoreCase),
                        $"La respuesta pública de {ruta} expuso la clave prohibida '{prop.Name}'.");
                    VerificarElementoSinImei(prop.Value, ruta);
                }
                break;

            case JsonValueKind.Array:
                foreach (var item in elemento.EnumerateArray())
                {
                    VerificarElementoSinImei(item, ruta);
                }
                break;
        }
    }

    private static async Task<EquipoPanelDto> CrearEquipoConFotoAsync(
        HttpClient panel,
        int modeloId,
        int capacidadGb,
        string color,
        decimal precioUsd,
        Condicion condicion,
        int bateria,
        string? imei)
    {
        var resp = await panel.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
            ModeloId: modeloId,
            CapacidadGb: capacidadGb,
            Color: color,
            PrecioUsd: precioUsd,
            Condicion: condicion,
            Bateria: bateria,
            PiezasCambiadas: null,
            Descripcion: "Equipo de prueba pública.",
            Imei: imei), FabricaApiPruebas.OpcionesJson);
        resp.EnsureSuccessStatusCode();
        var creado = (await resp.Content.ReadFromJsonAsync<EquipoPanelDto>(FabricaApiPruebas.OpcionesJson))!;

        var respFoto = await panel.PostAsJsonAsync($"/api/panel/equipos/{creado.Id}/fotos",
            new RegistrarFotoDto($"manzana-shop/equipos/foto-{Guid.NewGuid():N}", 1200, 1600), FabricaApiPruebas.OpcionesJson);
        respFoto.EnsureSuccessStatusCode();

        return creado;
    }

    private static async Task CambiarEstadoAsync(HttpClient panel, Guid equipoId, EstadoEquipo estado)
    {
        var resp = await panel.PatchAsJsonAsync(
            $"/api/panel/equipos/{equipoId}/estado",
            new CambiarEstadoEquipoDto(estado),
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
    }
}
