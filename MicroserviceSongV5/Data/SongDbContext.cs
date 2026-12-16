using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Data;

/// <summary>
/// Entity Framework Core context for the existing <c>BDD_PoliMusic_Song</c> database.
/// </summary>
/// <remarks>
/// The database and its <c>TBL_SONG</c> table are managed outside this service. This context
/// only maps the existing schema; it never creates or migrates the database.
/// </remarks>
public sealed class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Gets the songs stored in <c>TBL_SONG</c>.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configures the explicit Fluent API mapping to the existing <c>dbo.TBL_SONG</c> table.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure the entity mapping.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG", "dbo");

            entity.HasKey(song => song.ID_SONG)
                .HasName("PK_TBL_SONG");

            entity.Property(song => song.ID_SONG)
                .HasColumnName("ID_SONG")
                .HasColumnType("int")
                .UseIdentityColumn(seed: 1, increment: 1);

            entity.Property(song => song.SONG_NAME)
                .HasColumnName("SONG_NAME")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(song => song.SONG_PATH)
                .HasColumnName("SONG_PATH")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(song => song.PLAYS)
                .HasColumnName("PLAYS")
                .HasColumnType("int")
                .IsRequired(false);
        });
    }
}
