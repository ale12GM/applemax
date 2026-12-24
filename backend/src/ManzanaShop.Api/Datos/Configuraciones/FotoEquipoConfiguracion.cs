using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManzanaShop.Api.Datos.Configuraciones;

public sealed class FotoEquipoConfiguracion : IEntityTypeConfiguration<FotoEquipo>
{
    public void Configure(EntityTypeBuilder<FotoEquipo> builder)
    {
        builder.ToTable("fotos_equipo");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasColumnName("id");

        builder.Property(f => f.EquipoId)
            .HasColumnName("equipo_id")
            .IsRequired();

        builder.Property(f => f.PublicId)
            .HasColumnName("public_id")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(f => f.Orden)
            .HasColumnName("orden")
            .IsRequired();

        builder.Property(f => f.Ancho)
            .HasColumnName("ancho")
            .IsRequired();

        builder.Property(f => f.Alto)
            .HasColumnName("alto")
            .IsRequired();

        builder.Property(f => f.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired();

        builder.HasOne(f => f.Equipo)
            .WithMany(e => e.Fotos)
            .HasForeignKey(f => f.EquipoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => new { f.EquipoId, f.Orden })
            .HasDatabaseName("ix_fotos_equipo_equipo_id_orden");
    }
}
