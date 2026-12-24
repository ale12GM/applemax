using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManzanaShop.Api.Datos.Configuraciones;

public sealed class TiendaConfiguracion : IEntityTypeConfiguration<Tienda>
{
    public void Configure(EntityTypeBuilder<Tienda> builder)
    {
        builder.ToTable("tienda");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(t => t.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(t => t.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(300);

        builder.Property(t => t.Whatsapp)
            .HasColumnName("whatsapp")
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(t => t.LogoPublicId)
            .HasColumnName("logo_public_id")
            .HasMaxLength(255);

        builder.Property(t => t.MostrarWhatsapp)
            .HasColumnName("mostrar_whatsapp")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(t => t.MostrarEnBs)
            .HasColumnName("mostrar_en_bs")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(t => t.TipoCambioBs)
            .HasColumnName("tipo_cambio_bs")
            .HasPrecision(10, 2);

        builder.Property(t => t.TemaPredeterminado)
            .HasColumnName("tema_predeterminado")
            .HasMaxLength(10)
            .HasConversion(
                v => v.ToString().ToLowerInvariant(),
                v => Enum.Parse<Tema>(v, true))
            .HasDefaultValue(Tema.Sistema)
            .IsRequired();

        builder.Property(t => t.ColorHeaderClaro)
            .HasColumnName("color_header_claro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorFondoClaro)
            .HasColumnName("color_fondo_claro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorTarjetaClaro)
            .HasColumnName("color_tarjeta_claro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorAcentoClaro)
            .HasColumnName("color_acento_claro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorHeaderOscuro)
            .HasColumnName("color_header_oscuro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorFondoOscuro)
            .HasColumnName("color_fondo_oscuro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorTarjetaOscuro)
            .HasColumnName("color_tarjeta_oscuro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ColorAcentoOscuro)
            .HasColumnName("color_acento_oscuro")
            .HasColumnType("char(7)")
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(t => t.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired();

        builder.HasData(SemillaDatos.TiendaInicial);
    }
}
