using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.DTOs;

/// <summary>
/// Datos de entrada para actualizar una canción mediante <c>PUT /api/song/{id}</c>.
/// </summary>
/// <remarks>
/// El recurso que se actualiza se identifica exclusivamente con el <c>id</c> de la ruta.
/// El DTO no incluye <c>IdSong</c>, de modo que el cliente no puede reasignar la clave primaria.
/// </remarks>
public sealed class SongUpdateDto
{
    /// <summary>Nombre de la canción. Obligatorio; máximo 50 caracteres.</summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string SongName { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio. Obligatoria; máximo 255 caracteres.</summary>
    [Required(ErrorMessage = "La ruta de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta de la canción no puede superar los 255 caracteres.")]
    public string SongPath { get; set; } = string.Empty;

    /// <summary>
    /// Número de reproducciones. Opcional; cuando se envía debe ser un entero no negativo.
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "El número de reproducciones debe ser un entero mayor o igual que cero.")]
    public int? Plays { get; set; }
}
