using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManzanaShop.Api.Datos.Configuraciones;

public sealed class EquipoConfiguracion : IEntityTypeConfiguration<Equipo>
{
    public void Configure(EntityTypeBuilder<Equipo> builder)
    {
        builder.ToTable("equipos");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.ModeloId)
            .HasColumnName("modelo_id")
            .IsRequired();

        builder.Property(e => e.CapacidadGb)
            .HasColumnName("capacidad_gb")
            .IsRequired();

        builder.Property(e => e.Color)
            .HasColumnName("color")
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(e => e.PrecioUsd)
            .HasColumnName("precio_usd")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(e => e.Condicion)
            .HasColumnName("condicion")
            .HasMaxLength(12)
            .HasConversion(
                v => v.ToString().ToLowerInvariant(),
                v => Enum.Parse<Condicion>(v, true))
            .IsRequired();

        builder.Property(e => e.Bateria)
            .HasColumnName("bateria")
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(e => e.PiezasCambiadas)
            .HasColumnName("piezas_cambiadas")
            .HasMaxLength(300);

        builder.Property(e => e.Descripcion)
            .HasColumnName("descripcion")
            .HasColumnType("text");

        builder.Property(e => e.Estado)
            .HasColumnName("estado")
            .HasMaxLength(12)
            .HasConversion(
                v => v.ToString().ToLowerInvariant(),
                v => Enum.Parse<EstadoEquipo>(v, true))
            .HasDefaultValue(EstadoEquipo.Disponible)
            .IsRequired();

        builder.Property(e => e.Imei)
            .HasColumnName("imei")
            .HasColumnType("char(15)")
            .HasMaxLength(15);

        builder.Property(e => e.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired();

        builder.Property(e => e.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired();

        builder.HasOne(e => e.Modelo)
            .WithMany(m => m.Equipos)
            .HasForeignKey(e => e.ModeloId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.Estado)
            .HasDatabaseName("ix_equipos_estado");

        builder.HasIndex(e => e.ModeloId)
            .HasDatabaseName("ix_equipos_modelo_id");
    }
}
