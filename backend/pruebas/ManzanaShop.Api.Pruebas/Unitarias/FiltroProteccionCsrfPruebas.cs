using ManzanaShop.Api.Comun;
using Microsoft.AspNetCore.Http;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class FiltroProteccionCsrfPruebas
{
    [Fact]
    public async Task PermiteGetSinEncabezados()
    {
        var contextoHttp = new DefaultHttpContext();
        contextoHttp.Request.Method = HttpMethods.Get;

        var filtro = new FiltroProteccionCsrf();
        var invocado = false;
        var contexto = new DefaultEndpointFilterInvocationContext(contextoHttp);

        await filtro.InvokeAsync(contexto, _ =>
        {
            invocado = true;
            return ValueTask.FromResult<object?>(Results.Ok());
        });

        Assert.True(invocado);
    }

    [Fact]
    public async Task BloqueaPostSinJsonNiEncabezadoPanel()
    {
        var contextoHttp = new DefaultHttpContext();
        contextoHttp.Request.Method = HttpMethods.Post;
        contextoHttp.Request.ContentType = "text/plain";

        var filtro = new FiltroProteccionCsrf();
        var invocado = false;
        var contexto = new DefaultEndpointFilterInvocationContext(contextoHttp);

        var resultado = await filtro.InvokeAsync(contexto, _ =>
        {
            invocado = true;
            return ValueTask.FromResult<object?>(Results.Ok());
        });

        Assert.False(invocado);
        Assert.NotNull(resultado);
    }

    [Theory]
    [InlineData("application/json", "")]
    [InlineData("application/json; charset=utf-8", "")]
    [InlineData("", "panel")]
    public async Task PermitePostConJsonOEncabezadoPanel(string contentType, string encabezado)
    {
        var contextoHttp = new DefaultHttpContext();
        contextoHttp.Request.Method = HttpMethods.Post;
        if (!string.IsNullOrEmpty(contentType))
        {
            contextoHttp.Request.ContentType = contentType;
        }
        if (!string.IsNullOrEmpty(encabezado))
        {
            contextoHttp.Request.Headers["X-Solicitud"] = encabezado;
        }

        var filtro = new FiltroProteccionCsrf();
        var invocado = false;
        var contexto = new DefaultEndpointFilterInvocationContext(contextoHttp);

        await filtro.InvokeAsync(contexto, _ =>
        {
            invocado = true;
            return ValueTask.FromResult<object?>(Results.Ok());
        });

        Assert.True(invocado);
    }
}
