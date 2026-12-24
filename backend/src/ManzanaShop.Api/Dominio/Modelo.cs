namespace ManzanaShop.Api.Dominio;

public sealed class Modelo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Equipo> Equipos { get; set; } = [];
}
