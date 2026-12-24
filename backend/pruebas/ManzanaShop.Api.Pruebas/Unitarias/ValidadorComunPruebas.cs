using ManzanaShop.Api.Comun;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ValidadorComunPruebas
{
    [Theory]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    [InlineData(512)]
    [InlineData(1024)]
    public void EsCapacidadValida_AceptaValoresPermitidos(int gb)
    {
        Assert.True(ValidadorComun.EsCapacidadValida(gb));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    [InlineData(500)]
    [InlineData(2048)]
    public void EsCapacidadValida_RechazaValoresNoPermitidos(int gb)
    {
        Assert.False(ValidadorComun.EsCapacidadValida(gb));
    }

    [Theory]
    [InlineData("#1a1a1a", "#1A1A1A")]
    [InlineData(" #FfFfFf ", "#FFFFFF")]
    public void NormalizarColorHex_AceptaYConvierteAMayusculas(string entrada, string esperado)
    {
        Assert.Equal(esperado, ValidadorComun.NormalizarColorHex(entrada));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1A1A1A")]
    [InlineData("#FFF")]
    [InlineData("#GGGGGG")]
    public void NormalizarColorHex_RechazaFormatosInvalidos(string? entrada)
    {
        Assert.Null(ValidadorComun.NormalizarColorHex(entrada));
    }

    [Theory]
    [InlineData("59170000000")]
    [InlineData("1234567")]
    [InlineData("123456789012345")]
    public void EsWhatsappValido_AceptaSoloDigitos(string numero)
    {
        Assert.True(ValidadorComun.EsWhatsappValido(numero));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("+59170000000")]
    [InlineData("591 70000000")]
    [InlineData("123456")]
    [InlineData("1234567890123456")]
    public void EsWhatsappValido_RechazaFormatosInvalidos(string? numero)
    {
        Assert.False(ValidadorComun.EsWhatsappValido(numero));
    }

    [Theory]
    [InlineData("manzana-shop/equipos/foto1")]
    [InlineData("manzana-shop/tienda/logo")]
    public void EsPublicIdValido_AceptaPrefijoDeLaTienda(string publicId)
    {
        Assert.True(ValidadorComun.EsPublicIdValido(publicId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("otra-carpeta/foto1")]
    [InlineData("manzana-shop/../secreto")]
    public void EsPublicIdValido_RechazaRutasInvalidas(string? publicId)
    {
        Assert.False(ValidadorComun.EsPublicIdValido(publicId));
    }
}
