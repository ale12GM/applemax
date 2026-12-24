namespace ManzanaShop.Api.Dominio;

public sealed class Tienda
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Whatsapp { get; set; } = string.Empty;
    public string? LogoPublicId { get; set; }
    public bool MostrarWhatsapp { get; set; } = true;
    public bool MostrarEnBs { get; set; }
    public decimal? TipoCambioBs { get; set; }
    public Tema TemaPredeterminado { get; set; } = Tema.Sistema;

    public string ColorHeaderClaro { get; set; } = "#1A1A1A";
    public string ColorFondoClaro { get; set; } = "#F9F9F9";
    public string ColorTarjetaClaro { get; set; } = "#FFFFFF";
    public string ColorAcentoClaro { get; set; } = "#111111";

    public string ColorHeaderOscuro { get; set; } = "#1A1A1A";
    public string ColorFondoOscuro { get; set; } = "#0B0B0C";
    public string ColorTarjetaOscuro { get; set; } = "#1C1C1E";
    public string ColorAcentoOscuro { get; set; } = "#F5F5F7";

    public DateTimeOffset ActualizadoEn { get; set; }
}
