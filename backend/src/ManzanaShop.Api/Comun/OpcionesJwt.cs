namespace ManzanaShop.Api.Comun;

public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";
    public const string NombreCookiePorDefecto = "manzana_sesion";

    public string ClaveSecreta { get; set; } = string.Empty;
    public string Emisor { get; set; } = "manzana-shop-api";
    public string Audiencia { get; set; } = "manzana-shop-web";
    public int DiasExpiracion { get; set; } = 30;
    public string NombreCookie { get; set; } = NombreCookiePorDefecto;
}
