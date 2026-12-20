namespace MicroserviceSongControllerV5.DTOs;

/// <summary>
/// Representación de una canción devuelta por la API.
/// </summary>
/// <remarks>
/// Desacopla el contrato HTTP de la entidad de persistencia y expone únicamente los
/// campos públicos del recurso.
/// </remarks>
public sealed class SongResponseDto
{
    /// <summary>Identificador de la canción generado por SQL Server (<c>ID_SONG</c>).</summary>
    public int IdSong { get; init; }

    /// <summary>Nombre de la canción (<c>SONG_NAME</c>).</summary>
    public string SongName { get; init; } = string.Empty;

    /// <summary>Ruta del archivo de audio (<c>SONG_PATH</c>).</summary>
    public string SongPath { get; init; } = string.Empty;

    /// <summary>
    /// Número de reproducciones (<c>PLAYS</c>), o <see langword="null"/> si no se ha registrado.
    /// </summary>
    public int? Plays { get; init; }
}
