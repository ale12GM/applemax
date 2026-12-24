using ManzanaShop.Api.Comun;
using ManzanaShop.Api.Datos;
using ManzanaShop.Api.Dominio;
using Microsoft.AspNetCore.Identity;

namespace ManzanaShop.Api.Pruebas.Unitarias;

public sealed class ValidadorContrasenaPruebas
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_RechazaContrasenaVacia(string? valor)
    {
        Assert.NotNull(ValidadorContrasena.Validar(valor));
    }

    [Fact]
    public void Validar_RechazaContrasenaCorta()
    {
        Assert.NotNull(ValidadorContrasena.Validar("1234567"));
    }

    [Fact]
    public void Validar_AceptaContrasenaDeOchoOMasCaracteres()
    {
        Assert.Null(ValidadorContrasena.Validar("Segura123"));
    }

    [Fact]
    public void Verificar_DevuelveFalseConMarcadorPendiente()
    {
        var usuario = new Usuario { HashContrasena = SemillaDatos.MarcadorHashPendiente };
        Assert.False(ValidadorContrasena.Verificar(_hasher, usuario, "Segura123"));
    }

    [Fact]
    public void Verificar_ValidaHashGeneradoCorrectamente()
    {
        var usuario = new Usuario { NombreUsuario = "admin" };
        usuario.HashContrasena = _hasher.HashPassword(usuario, "ClavePrueba2026");

        Assert.True(ValidadorContrasena.Verificar(_hasher, usuario, "ClavePrueba2026"));
        Assert.False(ValidadorContrasena.Verificar(_hasher, usuario, "Incorrecta123"));
    }
}
