using ManzanaShop.Api.Funcionalidades.Publico;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class GeneradorSlugPublicoPruebas
{
    [Fact]
    public void ConstruirIdCorto_DevuelvePrimerosSeisHexMinusculas()
    {
        var id = Guid.Parse("A8F3C1D2-1111-2222-3333-444455556666");
        Assert.Equal("a8f3c1", GeneradorSlugPublico.ConstruirIdCorto(id));
    }

    [Theory]
    [InlineData("iPhone 15 Pro", 256, "iphone-15-pro-256-gb-a8f3c1")]
    [InlineData("iPhone 16 Pro Max", 1024, "iphone-16-pro-max-1-tb-a8f3c1")]
    [InlineData("iPhone SE (2.ª generación)", 128, "iphone-se-2-generacion-128-gb-a8f3c1")]
    public void ConstruirSlug_FormateaCorrectamente(string modelo, int capacidadGb, string esperado)
    {
        var id = Guid.Parse("a8f3c100-1111-2222-3333-444455556666");
        Assert.Equal(esperado, GeneradorSlugPublico.ConstruirSlug(id, modelo, capacidadGb));
    }

    [Fact]
    public void ResolverIdentificador_AceptaUuidIdCortoYSlug()
    {
        var uuid = Guid.Parse("a8f3c1d2-1111-2222-3333-444455556666");

        var porUuid = GeneradorSlugPublico.ResolverIdentificador(uuid.ToString());
        Assert.NotNull(porUuid);
        Assert.True(porUuid.Value.EsExacto);
        Assert.Equal(uuid, porUuid.Value.GuidMin);

        var porIdCorto = GeneradorSlugPublico.ResolverIdentificador("A8F3C1");
        Assert.NotNull(porIdCorto);
        Assert.False(porIdCorto.Value.EsExacto);
        Assert.Equal(Guid.Parse("a8f3c100-0000-0000-0000-000000000000"), porIdCorto.Value.GuidMin);
        Assert.Equal(Guid.Parse("a8f3c1ff-ffff-ffff-ffff-ffffffffffff"), porIdCorto.Value.GuidMax);

        var porSlug = GeneradorSlugPublico.ResolverIdentificador("iphone-15-pro-256-gb-A8F3C1");
        Assert.NotNull(porSlug);
        Assert.False(porSlug.Value.EsExacto);
        Assert.Equal("iphone-15-pro-256-gb-a8f3c1", porSlug.Value.SlugSolicitado);
        Assert.Equal(porIdCorto.Value.GuidMin, porSlug.Value.GuidMin);
        Assert.Equal(porIdCorto.Value.GuidMax, porSlug.Value.GuidMax);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("zzzzzz")]
    [InlineData("iphone-15-pro-256-gb")]
    [InlineData("../etc/passwd")]
    public void ResolverIdentificador_RechazaFormatosInvalidos(string entrada)
    {
        Assert.Null(GeneradorSlugPublico.ResolverIdentificador(entrada));
    }

    [Fact]
    public void NormalizarYObtenerTerminos_IgnoraTildesYMayusculas()
    {
        Assert.Equal("azul pacifico", GeneradorSlugPublico.NormalizarTexto("  Azul Pacífico  "));
        Assert.Equal(["iphone", "14", "pacifico"], GeneradorSlugPublico.ObtenerTerminosBusqueda("  iPhone   14 PACÍFICO "));
        Assert.Empty(GeneradorSlugPublico.ObtenerTerminosBusqueda("   "));
    }
}
