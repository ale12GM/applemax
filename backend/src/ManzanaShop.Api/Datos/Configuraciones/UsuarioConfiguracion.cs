using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ManzanaShop.Api.Datos.Configuraciones;

public sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(u => u.NombreUsuario)
            .HasColumnName("usuario")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(u => u.NombreUsuario)
            .IsUnique()
            .HasDatabaseName("ix_usuarios_usuario");

        builder.Property(u => u.HashContrasena)
            .HasColumnName("hash_contrasena")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(u => u.DebeCambiarContrasena)
            .HasColumnName("debe_cambiar_contrasena")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(u => u.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired();

        builder.HasData(SemillaDatos.UsuarioInicial);
    }
}
