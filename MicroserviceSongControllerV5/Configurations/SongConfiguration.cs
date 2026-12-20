using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MicroserviceSongControllerV5.Configurations;

/// <summary>
/// Configuración Fluent API de la entidad <see cref="Song"/> sobre la tabla existente
/// <c>dbo.TBL_SONG</c>.
/// </summary>
/// <remarks>
/// Se configuran de forma explícita el nombre de la tabla, cada columna, el tipo SQL,
/// la longitud, la nulabilidad, la clave primaria y la identidad para que el modelo de
/// EF Core coincida con el esquema existente sin generar migraciones.
/// </remarks>
public sealed class SongConfiguration : IEntityTypeConfiguration<Song>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Song> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // La tabla vive en el esquema dbo y ya existe en BDD_PoliMusic_Song.
        builder.ToTable("TBL_SONG", "dbo");

        builder.HasKey(song => song.IdSong)
            .HasName("PK_TBL_SONG");

        // ID_SONG: int IDENTITY(1,1), clave primaria generada por SQL Server.
        builder.Property(song => song.IdSong)
            .HasColumnName("ID_SONG")
            .HasColumnType("int")
            .UseIdentityColumn(seed: 1, increment: 1);

        // SONG_NAME: varchar(50) NOT NULL. IsUnicode(false) evita que EF Core use nvarchar.
        builder.Property(song => song.SongName)
            .HasColumnName("SONG_NAME")
            .HasColumnType("varchar(50)")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        // SONG_PATH: varchar(255) NOT NULL.
        builder.Property(song => song.SongPath)
            .HasColumnName("SONG_PATH")
            .HasColumnType("varchar(255)")
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        // PLAYS: int NULL.
        builder.Property(song => song.Plays)
            .HasColumnName("PLAYS")
            .HasColumnType("int")
            .IsRequired(false);
    }
}
