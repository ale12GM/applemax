using ManzanaShop.Api.Dominio;
using Microsoft.AspNetCore.Identity;

namespace ManzanaShop.Api.Comun;

public static class ValidadorContrasena
{
    public const int LongitudMinima = 8;
    public const int LongitudMaxima = 128;

    public static string? Validar(string? contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena))
        {
            return "Ingresa una contraseña.";
        }

        if (contrasena.Length < LongitudMinima)
        {
            return $"La contraseña debe tener al menos {LongitudMinima} caracteres.";
        }

        if (contrasena.Length > LongitudMaxima)
        {
            return $"La contraseña no puede superar los {LongitudMaxima} caracteres.";
        }

        return null;
    }

    public static bool Verificar(IPasswordHasher<Usuario> hasher, Usuario usuario, string contrasenaPlana)
    {
        if (string.IsNullOrWhiteSpace(usuario.HashContrasena) ||
            usuario.HashContrasena == Datos.SemillaDatos.MarcadorHashPendiente)
        {
            return false;
        }

        try
        {
            var resultado = hasher.VerifyHashedPassword(usuario, usuario.HashContrasena, contrasenaPlana);
            return resultado is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
