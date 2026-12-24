using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ManzanaShop.Api.Datos;

/// <summary>
/// Permite ejecutar `dotnet ef migrations add` en tiempo de diseño sin requerir conexión activa a PostgreSQL.
/// </summary>
public sealed class FabricaContextoBdDiseno : IDesignTimeDbContextFactory<ContextoBd>
{
    public ContextoBd CreateDbContext(string[] args)
    {
        var configuracion = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<FabricaContextoBdDiseno>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var cadena = configuracion.GetConnectionString("Principal")
            ?? "Host=localhost;Port=5433;Database=manzana_shop;Username=manzana;Password=placeholder";

        var opciones = new DbContextOptionsBuilder<ContextoBd>()
            .UseNpgsql(cadena, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;

        return new ContextoBd(opciones);
    }
}
