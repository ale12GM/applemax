using ManzanaShop.Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ManzanaShop.Api.Datos;

public sealed class ContextoBd(DbContextOptions<ContextoBd> options) : DbContext(options)
{
    public DbSet<Modelo> Modelos => Set<Modelo>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<FotoEquipo> FotosEquipo => Set<FotoEquipo>();
    public DbSet<Tienda> Tiendas => Set<Tienda>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoBd).Assembly);
    }
}
