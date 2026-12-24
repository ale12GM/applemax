namespace ManzanaShop.Api.Dominio;

public sealed class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;
    public bool DebeCambiarContrasena { get; set; } = true;
    public DateTimeOffset ActualizadoEn { get; set; }
}
