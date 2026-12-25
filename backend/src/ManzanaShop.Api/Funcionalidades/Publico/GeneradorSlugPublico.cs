using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ManzanaShop.Api.Funcionalidades.Publico;

public static partial class GeneradorSlugPublico
{
    public const int LongitudIdCorto = 6;

    [GeneratedRegex("^[0-9a-fA-F]{6}$")]
    private static partial Regex RegexIdCorto();

    [GeneratedRegex("^(?:[a-z0-9]+(?:-[a-z0-9]+)*)-([0-9a-fA-F]{6})$")]
    private static partial Regex RegexSlugConIdCorto();

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex RegexNoAlfanumerico();

    public static string ConstruirIdCorto(Guid id) =>
        id.ToString("N")[..LongitudIdCorto];

    public static string ConstruirSlug(Guid id, string nombreModelo, int capacidadGb)
    {
        var textoCapacidad = capacidadGb == 1024 ? "1 tb" : $"{capacidadGb} gb";
        var normalizado = NormalizarTexto($"{nombreModelo} {textoCapacidad}");
        var slugBase = RegexNoAlfanumerico().Replace(normalizado, "-").Trim('-');

        if (string.IsNullOrEmpty(slugBase))
        {
            slugBase = "equipo";
        }

        return $"{slugBase}-{ConstruirIdCorto(id)}";
    }

    public static string NormalizarTexto(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        var descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(descompuesto.Length);

        foreach (var caracter in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(caracter);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC).Trim();
    }

    public static string[] ObtenerTerminosBusqueda(string? q)
    {
        var normalizado = NormalizarTexto(q);
        if (string.IsNullOrEmpty(normalizado))
        {
            return [];
        }

        return normalizado.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public static IdentificadorEquipoResuelto? ResolverIdentificador(string? parametro)
    {
        if (string.IsNullOrWhiteSpace(parametro))
        {
            return null;
        }

        var limpio = parametro.Trim();

        if (Guid.TryParse(limpio, out var idExacto))
        {
            return IdentificadorEquipoResuelto.Exacto(idExacto);
        }

        string? idCorto = null;
        string? slugNormalizado = null;

        if (RegexIdCorto().IsMatch(limpio))
        {
            idCorto = limpio.ToLowerInvariant();
        }
        else
        {
            var coincidencia = RegexSlugConIdCorto().Match(limpio.ToLowerInvariant());
            if (coincidencia.Success)
            {
                idCorto = coincidencia.Groups[1].Value;
                slugNormalizado = limpio.ToLowerInvariant();
            }
        }

        if (idCorto is null)
        {
            return null;
        }

        var hexMin = idCorto + new string('0', 32 - LongitudIdCorto);
        var hexMax = idCorto + new string('f', 32 - LongitudIdCorto);

        return IdentificadorEquipoResuelto.PorPrefijo(
            Guid.ParseExact(hexMin, "N"),
            Guid.ParseExact(hexMax, "N"),
            slugNormalizado);
    }
}

public readonly record struct IdentificadorEquipoResuelto(
    bool EsExacto,
    Guid GuidMin,
    Guid GuidMax,
    string? SlugSolicitado)
{
    public static IdentificadorEquipoResuelto Exacto(Guid id) => new(true, id, id, null);

    public static IdentificadorEquipoResuelto PorPrefijo(Guid guidMin, Guid guidMax, string? slugSolicitado) =>
        new(false, guidMin, guidMax, slugSolicitado);
}
