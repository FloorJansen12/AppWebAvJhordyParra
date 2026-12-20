using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MicroserviceSongControllerV5.Tests.Configurations;

/// <summary>
/// Verifica que el modelo de EF Core reproduzca exactamente el esquema de <c>dbo.TBL_SONG</c>.
/// No abre ninguna conexión: solo construye y examina los metadatos del modelo.
/// </summary>
public sealed class SongConfigurationTests
{
    private const string ModelOnlyConnectionString =
        "Server=localhost;Database=MappingTest;Integrated Security=True;TrustServerCertificate=True;";

    private static IEntityType BuildSongEntityType()
    {
        var options = new DbContextOptionsBuilder<SongDbContext>()
            .UseSqlServer(ModelOnlyConnectionString)
            .Options;

        using var context = new SongDbContext(options);

        // El modelo de ejecución es de solo lectura; el modelo de diseño conserva toda la configuración.
        var model = context.GetService<IDesignTimeModel>().Model;
        return model.FindEntityType(typeof(Song))
            ?? throw new InvalidOperationException("La entidad Song no está registrada en el modelo.");
    }

    [Fact]
    public void Song_MapsToExistingTableWithExpectedColumns()
    {
        var entityType = BuildSongEntityType();

        Assert.Equal("TBL_SONG", entityType.GetTableName());
        Assert.Equal("dbo", entityType.GetSchema());

        var primaryKey = entityType.FindPrimaryKey();
        Assert.NotNull(primaryKey);
        Assert.Equal("PK_TBL_SONG", primaryKey.GetName());
        Assert.Equal("IdSong", Assert.Single(primaryKey.Properties).Name);

        var idProperty = entityType.FindProperty(nameof(Song.IdSong));
        Assert.NotNull(idProperty);
        Assert.Equal("ID_SONG", idProperty.GetColumnName());
        Assert.Equal("int", idProperty.GetColumnType());
        Assert.Equal(ValueGenerated.OnAdd, idProperty.ValueGenerated);
        Assert.Equal(1, idProperty.GetIdentitySeed());
        Assert.Equal(1, idProperty.GetIdentityIncrement());

        var nameProperty = entityType.FindProperty(nameof(Song.SongName));
        Assert.NotNull(nameProperty);
        Assert.Equal("SONG_NAME", nameProperty.GetColumnName());
        Assert.Equal("varchar(50)", nameProperty.GetColumnType());
        Assert.Equal(50, nameProperty.GetMaxLength());
        Assert.False(nameProperty.IsUnicode());
        Assert.False(nameProperty.IsNullable);

        var pathProperty = entityType.FindProperty(nameof(Song.SongPath));
        Assert.NotNull(pathProperty);
        Assert.Equal("SONG_PATH", pathProperty.GetColumnName());
        Assert.Equal("varchar(255)", pathProperty.GetColumnType());
        Assert.Equal(255, pathProperty.GetMaxLength());
        Assert.False(pathProperty.IsUnicode());
        Assert.False(pathProperty.IsNullable);

        var playsProperty = entityType.FindProperty(nameof(Song.Plays));
        Assert.NotNull(playsProperty);
        Assert.Equal("PLAYS", playsProperty.GetColumnName());
        Assert.Equal("int", playsProperty.GetColumnType());
        Assert.True(playsProperty.IsNullable);
    }

    [Fact]
    public void Song_HasOnlyTheFourExpectedMappedProperties()
    {
        var entityType = BuildSongEntityType();

        Assert.Equal(
            ["IdSong", "Plays", "SongName", "SongPath"],
            entityType.GetProperties().Select(property => property.Name).OrderBy(name => name));
    }
}
