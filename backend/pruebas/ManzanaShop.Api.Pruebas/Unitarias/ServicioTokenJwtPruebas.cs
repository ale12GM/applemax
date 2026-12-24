using System.IdentityModel.Tokens.Jwt;
using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Dominio;
using Microsoft.Extensions.Options;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ServicioTokenJwtPruebas
{
    [Fact]
    public void GenerarToken_IncluyeClaimsYExpiracionDeTreintaDias()
    {
        var opciones = Options.Create(new OpcionesJwt
        {
            ClaveSecreta = "clave-de-pruebas-con-mas-de-32-caracteres-123456",
            Emisor = "manzana-shop-api",
            Audiencia = "manzana-shop-web",
            DiasExpiracion = 30
        });

        var servicio = new ServicioTokenJwt(opciones);
        var usuario = new Usuario { Id = 1, NombreUsuario = "vendedor@test.com" };

        var tokenTexto = servicio.GenerarToken(usuario);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokenTexto);

        Assert.Equal("1", jwt.Subject);
        Assert.Equal("manzana-shop-api", jwt.Issuer);
        Assert.Contains("manzana-shop-web", jwt.Audiences);

        var diferencia = jwt.ValidTo - DateTime.UtcNow;
        Assert.InRange(diferencia.TotalDays, 29.9, 30.1);
    }

    [Fact]
    public void GenerarToken_FallaSiClaveEsDemasiadoCorta()
    {
        var opciones = Options.Create(new OpcionesJwt { ClaveSecreta = "corta" });
        var servicio = new ServicioTokenJwt(opciones);

        Assert.Throws<InvalidOperationException>(() =>
            servicio.GenerarToken(new Usuario { Id = 1, NombreUsuario = "admin" }));
    }
}
