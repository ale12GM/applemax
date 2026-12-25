using ManzanaShop.Api.Comun;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ValidadorLuhnPruebas
{
    [Theory]
    [InlineData("356938035643809")]
    [InlineData("490154203237518")]
    public void EsImeiValido_AceptaImeisCorrectos(string imei)
    {
        Assert.True(ValidadorLuhn.EsImeiValido(imei));
    }

    [Theory]
    [InlineData("")]
    [InlineData("356938035643808")] // dígito verificador incorrecto
    [InlineData("35693803564380")]  // 14 dígitos
    [InlineData("3569380356438090")] // 16 dígitos
    [InlineData("35693803564380A")] // contiene letra
    public void EsImeiValido_RechazaImeisInvalidos(string imei)
    {
        Assert.False(ValidadorLuhn.EsImeiValido(imei));
    }
}
