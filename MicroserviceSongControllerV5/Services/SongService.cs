using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Implementación de <see cref="ISongService"/> utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Toda la lógica de acceso y persistencia de canciones vive aquí. El controlador solo
/// traduce el resultado a códigos HTTP y el <see cref="SongDbContext"/> se inyecta por constructor.
/// </remarks>
public sealed class SongService : ISongService
{
    private readonly SongDbContext _dbContext;

    /// <summary>Inicializa una nueva instancia de <see cref="SongService"/>.</summary>
    /// <param name="dbContext">Contexto de base de datos inyectado por el contenedor de DI.</param>
    public SongService(SongDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SongResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking es apropiado porque la consulta es de solo lectura.
        var songs = await _dbContext.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .ToListAsync(cancellationToken);

        return songs.Select(ToResponseDto).ToList();
    }

    /// <inheritdoc />
    public async Task<SongResponseDto?> GetByIdAsync(int idSong, CancellationToken cancellationToken = default)
    {
        var song = await _dbContext.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(song => song.IdSong == idSong, cancellationToken);

        return song is null ? null : ToResponseDto(song);
    }

    /// <inheritdoc />
    public async Task<SongResponseDto> CreateAsync(SongCreateDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var song = new Song
        {
            SongName = request.SongName,
            SongPath = request.SongPath,
            Plays = request.Plays
        };

        _dbContext.Songs.Add(song);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Después de SaveChangesAsync, EF Core ya contiene el valor IDENTITY generado por SQL Server.
        return ToResponseDto(song);
    }

    /// <inheritdoc />
    public async Task<SongResponseDto?> UpdateAsync(
        int idSong,
        SongUpdateDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // FindAsync rastrea la entidad para poder persistir los cambios.
        var song = await _dbContext.Songs.FindAsync([idSong], cancellationToken);
        if (song is null)
        {
            return null;
        }

        // La clave primaria nunca se modifica: el recurso se localiza exclusivamente por la ruta.
        song.SongName = request.SongName;
        song.SongPath = request.SongPath;
        song.Plays = request.Plays;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // El registro pudo eliminarse entre la lectura y la actualización.
            return null;
        }

        return ToResponseDto(song);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int idSong, CancellationToken cancellationToken = default)
    {
        var song = await _dbContext.Songs.FindAsync([idSong], cancellationToken);
        if (song is null)
        {
            return false;
        }

        _dbContext.Songs.Remove(song);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Otro proceso eliminó el registro antes de confirmar la operación.
            return false;
        }

        return true;
    }

    private static SongResponseDto ToResponseDto(Song song) =>
        new()
        {
            IdSong = song.IdSong,
            SongName = song.SongName,
            SongPath = song.SongPath,
            Plays = song.Plays
        };
}
