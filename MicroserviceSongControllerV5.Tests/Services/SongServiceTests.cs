using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Tests.Services;

/// <summary>
/// Pruebas unitarias de <see cref="SongService"/> con el proveedor InMemory de EF Core.
/// </summary>
public sealed class SongServiceTests
{
    private static SongDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SongDbContext>()
            .UseInMemoryDatabase($"SongServiceTests-{Guid.NewGuid()}")
            .Options;

        return new SongDbContext(options);
    }

    private static async Task SeedAsync(SongDbContext context, params Song[] songs)
    {
        context.Songs.AddRange(songs);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_WithSongs_ReturnsDtosOrderedById()
    {
        await using var context = CreateContext();
        await SeedAsync(
            context,
            new Song { IdSong = 2, SongName = "Beta", SongPath = "C:/Music/beta.mp3", Plays = 3 },
            new Song { IdSong = 1, SongName = "Alpha", SongPath = "C:/Music/alpha.mp3", Plays = null });

        var service = new SongService(context);

        var result = await service.GetAllAsync();

        Assert.Collection(
            result,
            first =>
            {
                Assert.Equal(1, first.IdSong);
                Assert.Equal("Alpha", first.SongName);
                Assert.Equal("C:/Music/alpha.mp3", first.SongPath);
                Assert.Null(first.Plays);
            },
            second =>
            {
                Assert.Equal(2, second.IdSong);
                Assert.Equal("Beta", second.SongName);
                Assert.Equal("C:/Music/beta.mp3", second.SongPath);
                Assert.Equal(3, second.Plays);
            });
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        await using var context = CreateContext();
        var service = new SongService(context);

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDto()
    {
        await using var context = CreateContext();
        await SeedAsync(
            context,
            new Song { IdSong = 5, SongName = "Dreams", SongPath = "C:/Music/dreams.mp3", Plays = 8 });

        var service = new SongService(context);

        var result = await service.GetByIdAsync(5);

        Assert.NotNull(result);
        Assert.Equal(5, result.IdSong);
        Assert.Equal("Dreams", result.SongName);
        Assert.Equal("C:/Music/dreams.mp3", result.SongPath);
        Assert.Equal(8, result.Plays);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        await using var context = CreateContext();
        var service = new SongService(context);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_PersistsSongAndReturnsGeneratedId()
    {
        await using var context = CreateContext();
        var service = new SongService(context);
        var request = new SongCreateDto
        {
            SongName = "New Song",
            SongPath = "C:/Music/new-song.mp3",
            Plays = 0
        };

        var created = await service.CreateAsync(request);

        Assert.True(created.IdSong > 0);
        Assert.Equal("New Song", created.SongName);
        Assert.Equal("C:/Music/new-song.mp3", created.SongPath);
        Assert.Equal(0, created.Plays);

        context.ChangeTracker.Clear();
        var stored = await context.Songs.AsNoTracking().SingleAsync(song => song.IdSong == created.IdSong);
        Assert.Equal("New Song", stored.SongName);
        Assert.Equal("C:/Music/new-song.mp3", stored.SongPath);
        Assert.Equal(0, stored.Plays);
    }

    [Fact]
    public async Task CreateAsync_WithNullPlays_PersistsNull()
    {
        await using var context = CreateContext();
        var service = new SongService(context);
        var request = new SongCreateDto
        {
            SongName = "Instrumental",
            SongPath = "C:/Music/instrumental.mp3",
            Plays = null
        };

        var created = await service.CreateAsync(request);

        Assert.Null(created.Plays);
        context.ChangeTracker.Clear();
        var stored = await context.Songs.AsNoTracking().SingleAsync(song => song.IdSong == created.IdSong);
        Assert.Null(stored.Plays);
    }

    [Fact]
    public async Task UpdateAsync_WhenExists_UpdatesFieldsWithoutChangingId()
    {
        await using var context = CreateContext();
        await SeedAsync(
            context,
            new Song { IdSong = 7, SongName = "Original", SongPath = "C:/Music/original.mp3", Plays = 1 });

        var service = new SongService(context);
        var request = new SongUpdateDto
        {
            SongName = "Updated",
            SongPath = "C:/Music/updated.mp3",
            Plays = null
        };

        var updated = await service.UpdateAsync(7, request);

        Assert.NotNull(updated);
        Assert.Equal(7, updated.IdSong);
        Assert.Equal("Updated", updated.SongName);
        Assert.Equal("C:/Music/updated.mp3", updated.SongPath);
        Assert.Null(updated.Plays);

        context.ChangeTracker.Clear();
        var stored = await context.Songs.AsNoTracking().SingleAsync(song => song.IdSong == 7);
        Assert.Equal("Updated", stored.SongName);
        Assert.Equal("C:/Music/updated.mp3", stored.SongPath);
        Assert.Null(stored.Plays);
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        await using var context = CreateContext();
        var service = new SongService(context);
        var request = new SongUpdateDto
        {
            SongName = "Updated",
            SongPath = "C:/Music/updated.mp3",
            Plays = 2
        };

        var updated = await service.UpdateAsync(999, request);

        Assert.Null(updated);
        Assert.Empty(context.Songs);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_RemovesSongAndReturnsTrue()
    {
        await using var context = CreateContext();
        await SeedAsync(
            context,
            new Song { IdSong = 9, SongName = "To Delete", SongPath = "C:/Music/delete.mp3", Plays = 4 });

        var service = new SongService(context);

        var deleted = await service.DeleteAsync(9);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.False(await context.Songs.AnyAsync(song => song.IdSong == 9));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        await using var context = CreateContext();
        var service = new SongService(context);

        var deleted = await service.DeleteAsync(999);

        Assert.False(deleted);
    }
}
