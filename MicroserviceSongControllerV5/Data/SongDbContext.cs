using MicroserviceSongControllerV5.Configurations;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base de datos existente <c>BDD_PoliMusic_Song</c>.
/// </summary>
/// <remarks>
/// El esquema es administrado fuera de este microservicio. No se invocan migraciones ni
/// <c>EnsureCreated</c>, por lo que la tabla <c>dbo.TBL_SONG</c> nunca se recrea ni se altera.
/// </remarks>
public sealed class SongDbContext : DbContext
{
    /// <summary>Inicializa una nueva instancia de <see cref="SongDbContext"/>.</summary>
    /// <param name="options">Opciones configuradas mediante inyección de dependencias.</param>
    public SongDbContext(DbContextOptions<SongDbContext> options)
        : base(options)
    {
    }

    /// <summary>Conjunto de canciones almacenadas en <c>dbo.TBL_SONG</c>.</summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // La configuración vive separada en la carpeta Configurations.
        modelBuilder.ApplyConfiguration(new SongConfiguration());
    }
}
