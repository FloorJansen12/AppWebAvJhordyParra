using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador RESTful para las operaciones CRUD sobre canciones.
/// </summary>
/// <remarks>
/// El controlador no accede al <c>DbContext</c> ni contiene lógica de persistencia: delega
/// todo el trabajo en <see cref="ISongService"/> y traduce los resultados a respuestas HTTP.
/// La ruta base es <c>/api/song</c>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
public sealed class SongController : ControllerBase
{
    private readonly ISongService _songService;

    /// <summary>Inicializa una nueva instancia de <see cref="SongController"/>.</summary>
    /// <param name="songService">Servicio de canciones inyectado por el contenedor de DI.</param>
    public SongController(ISongService songService)
    {
        _songService = songService ?? throw new ArgumentNullException(nameof(songService));
    }

    /// <summary>Obtiene todas las canciones registradas.</summary>
    /// <remarks>
    /// Devuelve todas las filas de <c>dbo.TBL_SONG</c> ordenadas por <c>ID_SONG</c>.
    /// Si la tabla está vacía, responde con un arreglo JSON vacío.
    /// </remarks>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente se desconecta.</param>
    /// <returns>Una colección de canciones ordenada por identificador.</returns>
    /// <response code="200">Lista de canciones; arreglo vacío si no hay registros.</response>
    /// <response code="500">Error interno no controlado.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SongResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<SongResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await _songService.GetAllAsync(cancellationToken);
        return Ok(songs);
    }

    /// <summary>Obtiene una canción por su identificador.</summary>
    /// <remarks>
    /// Busca la canción cuyo <c>ID_SONG</c> coincide con el identificador de la ruta.
    /// Un identificador no entero o menor o igual a cero devuelve <c>400</c>; si el recurso
    /// no existe, devuelve <c>404</c> con <c>ProblemDetails</c>.
    /// </remarks>
    /// <param name="id">Identificador de la canción (<c>ID_SONG</c>).</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente se desconecta.</param>
    /// <returns>La canción solicitada.</returns>
    /// <response code="200">Canción encontrada.</response>
    /// <response code="400">El identificador no es un entero positivo.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    /// <response code="500">Error interno no controlado.</response>
    [HttpGet("{id}", Name = "GetSongById")]
    [ProducesResponseType(typeof(SongResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SongResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return InvalidIdProblem();
        }

        var song = await _songService.GetByIdAsync(id, cancellationToken);
        if (song is null)
        {
            return SongNotFoundProblem(id);
        }

        return Ok(song);
    }

    /// <summary>Registra una nueva canción.</summary>
    /// <remarks>
    /// Inserta una nueva fila en <c>dbo.TBL_SONG</c>. <c>ID_SONG</c> se genera mediante
    /// <c>IDENTITY</c> y no se acepta en el cuerpo; cualquier propiedad desconocida
    /// (incluido <c>idSong</c>) devuelve <c>400</c>. La respuesta incluye el encabezado
    /// <c>Location</c> con la URL del recurso creado.
    /// </remarks>
    /// <param name="request">Datos de la canción a crear.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente se desconecta.</param>
    /// <returns>La canción creada con su identificador generado.</returns>
    /// <response code="201">Canción creada; incluye el encabezado <c>Location</c> con la URL del recurso.</response>
    /// <response code="400">Datos de entrada inválidos o cuerpo JSON mal formado.</response>
    /// <response code="500">Error interno no controlado.</response>
    [HttpPost]
    [ProducesResponseType(typeof(SongResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SongResponseDto>> Create(
        [FromBody] SongCreateDto request,
        CancellationToken cancellationToken)
    {
        // La validación de DataAnnotations la ejecuta automáticamente [ApiController].
        var created = await _songService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.IdSong }, created);
    }

    /// <summary>Actualiza una canción existente.</summary>
    /// <remarks>
    /// Reemplaza <c>SONG_NAME</c>, <c>SONG_PATH</c> y <c>PLAYS</c> de la canción identificada
    /// por la ruta. El cuerpo no puede incluir <c>idSong</c>: el recurso se localiza
    /// exclusivamente por el identificador de la ruta y, si no existe, se devuelve <c>404</c>.
    /// </remarks>
    /// <param name="id">Identificador de la canción a actualizar (<c>ID_SONG</c>).</param>
    /// <param name="request">Nuevos datos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente se desconecta.</param>
    /// <returns>La canción actualizada.</returns>
    /// <response code="200">Canción actualizada correctamente.</response>
    /// <response code="400">Identificador inválido, datos inválidos o cuerpo con propiedades no permitidas.</response>
    /// <response code="404">No existe una canción con el identificador de la ruta.</response>
    /// <response code="500">Error interno no controlado.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SongResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SongResponseDto>> Update(
        int id,
        [FromBody] SongUpdateDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return InvalidIdProblem();
        }

        // El recurso se identifica solo con el id de la ruta. El DTO no contiene IdSong y el
        // serializador rechaza propiedades desconocidas, por lo que no se puede reasignar la PK.
        var updated = await _songService.UpdateAsync(id, request, cancellationToken);
        if (updated is null)
        {
            return SongNotFoundProblem(id);
        }

        return Ok(updated);
    }

    /// <summary>Elimina una canción existente.</summary>
    /// <remarks>
    /// Elimina la fila cuyo <c>ID_SONG</c> coincide con la ruta. Devuelve <c>204</c> sin
    /// cuerpo si la eliminación fue exitosa y <c>404</c> si el recurso no existe.
    /// </remarks>
    /// <param name="id">Identificador de la canción a eliminar (<c>ID_SONG</c>).</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente se desconecta.</param>
    /// <response code="204">Canción eliminada; la respuesta no tiene cuerpo.</response>
    /// <response code="400">El identificador no es un entero positivo.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    /// <response code="500">Error interno no controlado.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return InvalidIdProblem();
        }

        var deleted = await _songService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return SongNotFoundProblem(id);
        }

        return NoContent();
    }

    /// <summary>Construye un 400 estandarizado cuando el identificador de ruta no es positivo.</summary>
    private ActionResult InvalidIdProblem()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["id"] = ["El identificador de la canción debe ser un entero mayor que cero."]
        };

        var problemDetails = new ValidationProblemDetails(errors)
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Identificador inválido.",
            Detail = "El identificador de la ruta no es válido.",
            Status = StatusCodes.Status400BadRequest,
            Instance = HttpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;

        return ValidationProblem(problemDetails);
    }

    /// <summary>Construye un 404 estandarizado para un recurso inexistente.</summary>
    private ActionResult SongNotFoundProblem(int id)
    {
        var problemDetails = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            Title = "Canción no encontrada.",
            Detail = $"No existe una canción con IdSong {id}.",
            Status = StatusCodes.Status404NotFound,
            Instance = HttpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;

        return NotFound(problemDetails);
    }
}
