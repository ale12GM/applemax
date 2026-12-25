using System.Net;
using System.Net.Http.Json;
using ManzanaShop.Api.Dominio;
using ManzanaShop.Api.Funcionalidades.Equipos;
using ManzanaShop.Api.Funcionalidades.Modelos;

namespace ManzanaShop.Api.Pruebas.Integracion;

[Collection("BaseDatosIntegracion")]
public sealed class ModelosPanelPruebas
{
    [Fact]
    public async Task EndpointsModelos_ExigenSesionYCambioContrasena()
    {
        using var fabrica = new FabricaApiPruebas();
        await fabrica.ReiniciarBaseDatosAsync(debeCambiarContrasena: true);
        using var sinSesion = fabrica.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await sinSesion.GetAsync("/api/panel/modelos")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await sinSesion.PostAsJsonAsync("/api/panel/modelos", new CrearModeloDto("iPhone 18", 0))).StatusCode);

        using var conCambioPendiente = await fabrica.CrearClienteAutenticadoAsync(debeCambiarContrasena: true);
        Assert.Equal(HttpStatusCode.Forbidden, (await conCambioPendiente.GetAsync("/api/panel/modelos")).StatusCode);
    }

    [Fact]
    public async Task CrudModelos_RespetaSecuenciaUnicidadYConflictoPorEquipos()
    {
        using var fabrica = new FabricaApiPruebas();
        using var cliente = await fabrica.CrearClienteAutenticadoAsync();

        var iniciales = await cliente.GetFromJsonAsync<ModeloPanelDto[]>("/api/panel/modelos");
        Assert.NotNull(iniciales);
        Assert.Equal(30, iniciales.Length);

        // Crear modelo nuevo (valida que la secuencia identidad arranca >= 31)
        var respCrear = await cliente.PostAsJsonAsync("/api/panel/modelos", new CrearModeloDto("iPhone 17e", 5));
        Assert.Equal(HttpStatusCode.Created, respCrear.StatusCode);
        var creado = await respCrear.Content.ReadFromJsonAsync<ModeloPanelDto>();
        Assert.NotNull(creado);
        Assert.True(creado.Id >= 31);
        Assert.True(creado.Activo);
        Assert.Equal(0, creado.CantidadEquipos);

        // Duplicado sin distinguir mayúsculas → 409
        var respDuplicado = await cliente.PostAsJsonAsync("/api/panel/modelos", new CrearModeloDto("iphone 17e", 6));
        Assert.Equal(HttpStatusCode.Conflict, respDuplicado.StatusCode);

        // Asociar un equipo al modelo creado
        var respEquipo = await cliente.PostAsJsonAsync("/api/panel/equipos", new GuardarEquipoDto(
            creado.Id, 128, "Negro", 699m, Condicion.Nuevo, 100, null, null, null), FabricaApiPruebas.OpcionesJson);
        Assert.Equal(HttpStatusCode.Created, respEquipo.StatusCode);

        // Intentar borrar modelo con equipo asociado → 409 con mensaje exacto
        var respBorrarConEquipo = await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/modelos/{creado.Id}");
        Assert.Equal(HttpStatusCode.Conflict, respBorrarConEquipo.StatusCode);
        var cuerpoError = await respBorrarConEquipo.Content.ReadAsStringAsync();
        Assert.Contains("No se puede eliminar este modelo porque tiene equipos asociados", cuerpoError);

        // Editar/desactivar el modelo
        var respEditar = await cliente.PutAsJsonAsync(
            $"/api/panel/modelos/{creado.Id}",
            new ActualizarModeloDto("iPhone 17e Editado", 4, Activo: false));
        Assert.Equal(HttpStatusCode.OK, respEditar.StatusCode);
        var editado = await respEditar.Content.ReadFromJsonAsync<ModeloPanelDto>();
        Assert.NotNull(editado);
        Assert.Equal("iPhone 17e Editado", editado.Nombre);
        Assert.False(editado.Activo);
        Assert.Equal(1, editado.CantidadEquipos);

        // Borrar un modelo sin equipos → 204
        var modeloLibre = await cliente.PostAsJsonAsync("/api/panel/modelos", new CrearModeloDto("iPhone Temporal", 99));
        var libreDto = await modeloLibre.Content.ReadFromJsonAsync<ModeloPanelDto>();
        Assert.NotNull(libreDto);
        Assert.Equal(HttpStatusCode.NoContent, (await FabricaApiPruebas.EliminarAsync(cliente, $"/api/panel/modelos/{libreDto.Id}")).StatusCode);
    }
}
