using MicroserviceSongControllerV5.DTOs;

namespace MicroserviceSongControllerV5.Interfaces;

/// <summary>
/// Contrato de la capa de negocio para las operaciones CRUD sobre canciones.
/// </summary>
/// <remarks>
/// Devuelve DTOs y valores simples en lugar de tipos HTTP o entidades de EF Core, lo que
/// mantiene el servicio desacoplado del controlador y facilita las pruebas unitarias.
/// </remarks>
public interface ISongService
{
    /// <summary>Obtiene todas las canciones ordenadas por identificador.</summary>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Lista de canciones; vacía si no existen registros.</returns>
    Task<IReadOnlyList<SongResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Obtiene una canción por su identificador.</summary>
    /// <param name="idSong">Identificador de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>La canción encontrada o <see langword="null"/> si no existe.</returns>
    Task<SongResponseDto?> GetByIdAsync(int idSong, CancellationToken cancellationToken = default);

    /// <summary>Registra una nueva canción.</summary>
    /// <param name="request">Datos validados de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>El recurso creado, incluido el identificador generado por SQL Server.</returns>
    Task<SongResponseDto> CreateAsync(SongCreateDto request, CancellationToken cancellationToken = default);

    /// <summary>Actualiza una canción existente.</summary>
    /// <param name="idSong">Identificador de la canción a actualizar.</param>
    /// <param name="request">Nuevos datos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>La canción actualizada o <see langword="null"/> si el recurso no existe.</returns>
    Task<SongResponseDto?> UpdateAsync(int idSong, SongUpdateDto request, CancellationToken cancellationToken = default);

    /// <summary>Elimina una canción existente.</summary>
    /// <param name="idSong">Identificador de la canción a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns><see langword="true"/> si la canción se eliminó; <see langword="false"/> si no existía.</returns>
    Task<bool> DeleteAsync(int idSong, CancellationToken cancellationToken = default);
}
