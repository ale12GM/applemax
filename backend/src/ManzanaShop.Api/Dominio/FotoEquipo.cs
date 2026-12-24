namespace ManzanaShop.Api.Dominio;

public sealed class FotoEquipo
{
    public Guid Id { get; set; }
    public Guid EquipoId { get; set; }
    public Equipo Equipo { get; set; } = null!;
    public string PublicId { get; set; } = string.Empty;
    public int Orden { get; set; }
    public int Ancho { get; set; }
    public int Alto { get; set; }
    public DateTimeOffset CreadoEn { get; set; }
}
