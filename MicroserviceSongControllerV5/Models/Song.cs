namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa un registro de la tabla existente <c>dbo.TBL_SONG</c>.
/// </summary>
/// <remarks>
/// Las propiedades usan nombres descriptivos en C#. El mapeo exacto a las columnas
/// <c>ID_SONG</c>, <c>SONG_NAME</c>, <c>SONG_PATH</c> y <c>PLAYS</c> se define mediante
/// Fluent API en <c>Configurations/SongConfiguration.cs</c>.
/// </remarks>
public sealed class Song
{
    /// <summary>Identificador de la canción (<c>ID_SONG</c>), generado por SQL Server.</summary>
    public int IdSong { get; set; }

    /// <summary>Nombre de la canción (<c>SONG_NAME</c>).</summary>
    public string SongName { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (<c>SONG_PATH</c>).</summary>
    public string SongPath { get; set; } = string.Empty;

    /// <summary>Número de reproducciones (<c>PLAYS</c>); puede ser <see langword="null"/>.</summary>
    public int? Plays { get; set; }
}
