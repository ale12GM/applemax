namespace ManzanaShop.Api.Comun;

public sealed class OpcionesCloudinary
{
    public const string Seccion = "Cloudinary";
    public const string CarpetaEquipos = "manzana-shop/equipos";
    public const string CarpetaTienda = "manzana-shop/tienda";

    public string CloudName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;

    public bool EstaConfigurado =>
        !string.IsNullOrWhiteSpace(CloudName) &&
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !string.IsNullOrWhiteSpace(ApiSecret);
}
