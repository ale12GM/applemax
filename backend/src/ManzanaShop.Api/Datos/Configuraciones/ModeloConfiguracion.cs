using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManzanaShop.Api.Datos.Configuraciones;

public sealed class ModeloConfiguracion : IEntityTypeConfiguration<Modelo>
{
    public void Configure(EntityTypeBuilder<Modelo> builder)
    {
        builder.ToTable("modelos");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(m => m.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(m => m.Nombre)
            .IsUnique()
            .HasDatabaseName("ix_modelos_nombre");

        builder.Property(m => m.Orden)
            .HasColumnName("orden")
            .IsRequired();

        builder.Property(m => m.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasData(SemillaDatos.Modelos);
    }
}
