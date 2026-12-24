using ManzanaShop.Api.Dominio;
using Microsoft.AspNetCore.Identity;

namespace ManzanaShop.Api.Comun;

/// <summary>
/// Utilidad CLI: `dotnet run --project src/ManzanaShop.Api -- generar-hash`.
/// </summary>
public static class ComandoGenerarHash
{
    public static int Ejecutar(string[] args)
    {
        string? contrasena;
        if (args.Length >= 2)
        {
            contrasena = args[1];
        }
        else
        {
            Console.Write("Ingresa la contraseña (mínimo 8 caracteres): ");
            contrasena = LeerOculto();
            Console.WriteLine();
        }

        var error = ValidadorContrasena.Validar(contrasena);
        if (error is not null)
        {
            Console.Error.WriteLine(error);
            return 1;
        }

        var hasher = new PasswordHasher<Usuario>();
        var hash = hasher.HashPassword(new Usuario(), contrasena!);
        Console.WriteLine(hash);
        return 0;
    }

    private static string LeerOculto()
    {
        if (Console.IsInputRedirected)
        {
            return Console.ReadLine() ?? string.Empty;
        }

        var buffer = new List<char>();
        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (tecla.Key == ConsoleKey.Backspace && buffer.Count > 0)
            {
                buffer.RemoveAt(buffer.Count - 1);
            }
            else if (!char.IsControl(tecla.KeyChar))
            {
                buffer.Add(tecla.KeyChar);
            }
        }

        return new string([.. buffer]);
    }
}
