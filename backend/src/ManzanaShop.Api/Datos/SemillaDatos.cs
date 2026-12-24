using ManzanaShop.Api.Dominio;

namespace ManzanaShop.Api.Datos;

/// <summary>
/// Datos iniciales deterministas cargados por migración (DEC-012 y DEC-018).
/// Nunca contiene contraseñas en texto plano.
/// </summary>
public static class SemillaDatos
{
    private static readonly DateTimeOffset FechaSemilla = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    public const string MarcadorHashPendiente = "PENDIENTE_CONFIGURAR";

    public static readonly Tienda TiendaInicial = new()
    {
        Id = 1,
        Nombre = "Manzana Shop",
        Descripcion = "iPhone nuevos y usados con el estado real de cada equipo.",
        Whatsapp = "59100000000",
        LogoPublicId = null,
        MostrarWhatsapp = true,
        MostrarEnBs = false,
        TipoCambioBs = null,
        TemaPredeterminado = Tema.Sistema,
        ColorHeaderClaro = "#1A1A1A",
        ColorFondoClaro = "#F9F9F9",
        ColorTarjetaClaro = "#FFFFFF",
        ColorAcentoClaro = "#111111",
        ColorHeaderOscuro = "#1A1A1A",
        ColorFondoOscuro = "#0B0B0C",
        ColorTarjetaOscuro = "#1C1C1E",
        ColorAcentoOscuro = "#F5F5F7",
        ActualizadoEn = FechaSemilla
    };

    /// <summary>
    /// Usuario inicial sin contraseña real en el repositorio.
    /// Para activarlo, generar un hash con `dotnet run -- generar-hash` y actualizar `usuarios.hash_contrasena`.
    /// </summary>
    public static readonly Usuario UsuarioInicial = new()
    {
        Id = 1,
        NombreUsuario = "admin",
        HashContrasena = MarcadorHashPendiente,
        DebeCambiarContrasena = true,
        ActualizadoEn = FechaSemilla
    };

    public static readonly Modelo[] Modelos =
    [
        // Generación 17 (2025-2026)
        new() { Id = 1, Nombre = "iPhone 17 Pro Max", Orden = 1, Activo = true },
        new() { Id = 2, Nombre = "iPhone 17 Pro", Orden = 2, Activo = true },
        new() { Id = 3, Nombre = "iPhone Air", Orden = 3, Activo = true },
        new() { Id = 4, Nombre = "iPhone 17", Orden = 4, Activo = true },

        // Generación 16 (2024-2025)
        new() { Id = 5, Nombre = "iPhone 16 Pro Max", Orden = 5, Activo = true },
        new() { Id = 6, Nombre = "iPhone 16 Pro", Orden = 6, Activo = true },
        new() { Id = 7, Nombre = "iPhone 16 Plus", Orden = 7, Activo = true },
        new() { Id = 8, Nombre = "iPhone 16", Orden = 8, Activo = true },
        new() { Id = 9, Nombre = "iPhone 16e", Orden = 9, Activo = true },

        // Generación 15 (2023)
        new() { Id = 10, Nombre = "iPhone 15 Pro Max", Orden = 10, Activo = true },
        new() { Id = 11, Nombre = "iPhone 15 Pro", Orden = 11, Activo = true },
        new() { Id = 12, Nombre = "iPhone 15 Plus", Orden = 12, Activo = true },
        new() { Id = 13, Nombre = "iPhone 15", Orden = 13, Activo = true },

        // Generación 14 (2022)
        new() { Id = 14, Nombre = "iPhone 14 Pro Max", Orden = 14, Activo = true },
        new() { Id = 15, Nombre = "iPhone 14 Pro", Orden = 15, Activo = true },
        new() { Id = 16, Nombre = "iPhone 14 Plus", Orden = 16, Activo = true },
        new() { Id = 17, Nombre = "iPhone 14", Orden = 17, Activo = true },

        // SE (2022)
        new() { Id = 18, Nombre = "iPhone SE (3.ª generación)", Orden = 18, Activo = true },

        // Generación 13 (2021)
        new() { Id = 19, Nombre = "iPhone 13 Pro Max", Orden = 19, Activo = true },
        new() { Id = 20, Nombre = "iPhone 13 Pro", Orden = 20, Activo = true },
        new() { Id = 21, Nombre = "iPhone 13", Orden = 21, Activo = true },
        new() { Id = 22, Nombre = "iPhone 13 mini", Orden = 22, Activo = true },

        // Generación 12 (2020)
        new() { Id = 23, Nombre = "iPhone 12 Pro Max", Orden = 23, Activo = true },
        new() { Id = 24, Nombre = "iPhone 12 Pro", Orden = 24, Activo = true },
        new() { Id = 25, Nombre = "iPhone 12", Orden = 25, Activo = true },
        new() { Id = 26, Nombre = "iPhone 12 mini", Orden = 26, Activo = true },

        // SE (2020)
        new() { Id = 27, Nombre = "iPhone SE (2.ª generación)", Orden = 27, Activo = true },

        // Generación 11 (2019)
        new() { Id = 28, Nombre = "iPhone 11 Pro Max", Orden = 28, Activo = true },
        new() { Id = 29, Nombre = "iPhone 11 Pro", Orden = 29, Activo = true },
        new() { Id = 30, Nombre = "iPhone 11", Orden = 30, Activo = true }
    ];
}
