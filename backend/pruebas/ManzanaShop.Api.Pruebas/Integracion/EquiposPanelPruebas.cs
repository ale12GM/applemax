using System.Net;
using System.Net.Http.Json;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Equipos;
using ManzanaShop.Api.Funcionalidades.Modelos;

namespace ManzanaShop.Api.Pruebas.Integracion;

[Collection("BaseDatosIntegracion")]
public sealed class EquiposPanelPruebas
{
    private const string ImeiValido = "356938035643809";

    [Fact]
    public async Task EndpointsEquipos_ExigenSesionYCambioContrasena()
    {
        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync(debeCambiarContrasena: true);
        using var sinSesion = fabrica.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await sinSesion.GetAsync("/api/panel/equipos")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
                10, 256, "Titanio", 950m, Condicion.Seminuevo, 92, null, null, null), FabricaApiPruebas.OpcionesJson)).StatusCode);

        using var conCambioPendiente = await fabrica.CrearClienteAutenticadoAsync(debeCambiarContrasena: true);
        Assert.Equal(HttpStatusCode.Forbidden, (await conCambioPendiente.GetAsync("/api/panel/equipos")).StatusCode);
    }

    [Fact]
    public async Task CrudCompletoEquipos_IncluyeImeiYVendidos()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        // Crear
        var respCrear = await cliente.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
            ModeloId: 11,
            CapacidadGb: 256,
            Color: "  Titanio natural  ",
            PrecioUsd: 890m,
            Condicion: Condicion.Seminuevo,
            Bateria: 94,
            PiezasCambiadas: null,
            Descripcion: "Impecable en caja.",
            Imei: ImeiValido), FabricaApiPruebas.OpcionesJson);

        Assert.Equal(HttpStatusCode.Created, respCrear.StatusCode);
        var creado = await respCrear.Content.ReadFromJsonAsync<EquipoPanelDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(creado);
        Assert.Equal("Titanio natural", creado.Color);
        Assert.Equal(EstadoEquipo.Disponible, creado.Estado);
        Assert.Equal(ImeiValido, creado.Imei);

        // Obtener por ID
        var detalle = await cliente.GetFromJsonAsync<EquipoPanelDto>($"/api/panel/equipos/{creado.Id}", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(detalle);
        Assert.Equal(creado.Id, detalle.Id);
        Assert.Equal("iPhone 15 Pro", detalle.Modelo);

        // Editar
        var respEditar = await cliente.PutAsJsonAsync($"/api/panel/equipos/{creado.Id}", new GuardarEquipoDto(
            ModeloId: 11,
            CapacidadGb: 512,
            Color: "Negro espacial",
            PrecioUsd: 970.50m,
            Condicion: Condicion.Usado,
            Bateria: 89,
            PiezasCambiadas: "Batería cambiada",
            Descripcion: "Actualizado",
            Imei: ImeiValido), FabricaApiPruebas.OpcionesJson);

        Assert.Equal(HttpStatusCode.OK, respEditar.StatusCode);
        var editado = await respEditar.Content.ReadFromJsonAsync<EquipoPanelDto>(FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(editado);
        Assert.Equal(512, editado.CapacidadGb);
        Assert.Equal(970.50m, editado.PrecioUsd);
        Assert.Equal("Batería cambiada", editado.PiezasCambiadas);

        // Cambio rápido de estado a vendido (sigue visible en el panel)
        var respEstado = await cliente.PatchAsJsonAsync(
            $"/api/panel/equipos/{creado.Id}/estado",
            new CambiarEstadoEquipoDto(EstadoEquipo.Vendido),
            FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.NoContent, respEstado.StatusCode);

        var lista = await cliente.GetFromJsonAsync<EquipoPanelDto[]>("/api/panel/equipos", FabricaApiPruebas.OpcionesJson);
        Assert.NotNull(lista);
        Assert.Single(lista);
        Assert.Equal(EstadoEquipo.Vendido, lista[0].Estado);
        Assert.Equal(ImeiValido, lista[0].Imei);

        // Eliminar
        var respBorrar = await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/equipos/{creado.Id}");
        Assert.Equal(HttpStatusCode.NoContent, respBorrar.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/panel/equipos/{creado.Id}")).StatusCode);
    }

    [Fact]
    public async Task CrearYEditarEquipo_ValidaReglasDelServidor()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        // Desactivar un modelo para validar rechazo al crear
        var respDesactivar = await cliente.PutAsJsonAsync(
            "/api/panel/modelos/30",
            new ActualizarModeloDto("iPhone 11", 30, Activo: false));
        Assert.Equal(HttpStatusCode.OK, respDesactivar.StatusCode);

        // Modelo inactivo, capacidad inválida, precio <= 0, batería > 100 e IMEI Luhn inválido
        var respInvalida = await cliente.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
            ModeloId: 30,
            CapacidadGb: 32,
            Color: "Azul",
            PrecioUsd: 0m,
            Condicion: Condicion.Usado,
            Bateria: 105,
            PiezasCambiadas: null,
            Descripcion: null,
            Imei: "356938035643808"), FabricaApiPruebas.OpcionesJson);

        Assert.Equal(HttpStatusCode.BadRequest, respInvalida.StatusCode);
        var cuerpo = await respInvalida.Content.ReadAsStringAsync();
        Assert.Contains("modeloId", cuerpo);
        Assert.Contains("capacidadGb", cuerpo);
        Assert.Contains("precioUsd", cuerpo);
        Assert.Contains("bateria", cuerpo);
        Assert.Contains("imei", cuerpo);
    }
}
