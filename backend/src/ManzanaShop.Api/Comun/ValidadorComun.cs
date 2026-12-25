using System.Text.RegularExpressions;

namespace ManzanaShop.Api.Comun;

public static partial class ValidadorComun
{
    public const string PrefijoCarpetaCloudinary = "manzana-shop/";
    public const int LongitudMaximaPublicId = 255;

    public static readonly IReadOnlySet<int> CapacidadesPermitidas = new HashSet<int>
    {
        64, 128, 256, 512, 1024
    };

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex RegexColorHex();

    [GeneratedRegex("^[0-9]{7,15}$")]
    private static partial Regex RegexWhatsapp();

    public static bool EsCapacidadValida(int capacidadGb) =>
        CapacidadesPermitidas.Contains(capacidadGb);

    public static string? NormalizarColorHex(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        var limpio = valor.Trim();
        return RegexColorHex().IsMatch(limpio) ? limpio.ToUpperInvariant() : null;
    }

    public static bool EsWhatsappValido(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return false;
        }

        return RegexWhatsapp().IsMatch(valor.Trim());
    }

    public static bool EsPublicIdValido(string? valor) =>
        EsPublicIdValidoEnPrefijo(valor, PrefijoCarpetaCloudinary);

    public static bool EsPublicIdValido(string? valor, string carpeta)
    {
        if (string.IsNullOrWhiteSpace(carpeta))
        {
            return false;
        }

        var prefijo = $"{carpeta.Trim().TrimEnd('/')}/";
        return EsPublicIdValidoEnPrefijo(valor, prefijo);
    }

    private static bool EsPublicIdValidoEnPrefijo(string? valor, string prefijo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return false;
        }

        var limpio = valor.Trim();
        if (limpio.Length > LongitudMaximaPublicId ||
            !limpio.StartsWith(prefijo, StringComparison.Ordinal) ||
            limpio.Length <= prefijo.Length)
        {
            return false;
        }

        if (limpio.Contains("..", StringComparison.Ordinal) ||
            limpio.Contains('\\', StringComparison.Ordinal) ||
            limpio.Contains("//", StringComparison.Ordinal) ||
            limpio.EndsWith('/'))
        {
            return false;
        }

        foreach (var caracter in limpio)
        {
            if (char.IsWhiteSpace(caracter) ||
                char.IsControl(caracter) ||
                caracter is '?' or '#' or '%' or '&')
            {
                return false;
            }
        }

        return true;
    }
}
