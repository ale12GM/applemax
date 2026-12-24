namespace ManzanaShop.Api.Dominio;

public sealed class Equipo
{
    public Guid Id { get; set; }
    public int ModeloId { get; set; }
    public Modelo Modelo { get; set; } = null!;
    public int CapacidadGb { get; set; }
    public string Color { get; set; } = string.Empty;
    public decimal PrecioUsd { get; set; }
    public Condicion Condicion { get; set; }
    public short Bateria { get; set; }
    public string? PiezasCambiadas { get; set; }
    public string? Descripcion { get; set; }
    public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

    /// <summary>
    /// Dato privado: nunca debe incluirse en DTOs ni respuestas públicas.
    /// </summary>
    public string? Imei { get; set; }

    public DateTimeOffset CreadoEn { get; set; }
    public DateTimeOffset ActualizadoEn { get; set; }

    public ICollection<FotoEquipo> Fotos { get; set; } = [];
}
