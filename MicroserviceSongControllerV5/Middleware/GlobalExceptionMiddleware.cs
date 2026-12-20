using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Middleware;

/// <summary>
/// Middleware global que captura excepciones no controladas y devuelve respuestas
/// estandarizadas mediante <see cref="ProblemDetails"/> (RFC 9457).
/// </summary>
/// <remarks>
/// Los detalles técnicos de las excepciones se registran solo en el servidor mediante
/// <see cref="ILogger{TCategoryName}"/>. El cliente recibe un mensaje genérico sin trazas,
/// SQL, cadenas de conexión ni credenciales.
/// </remarks>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    /// <summary>Inicializa una nueva instancia de <see cref="GlobalExceptionMiddleware"/>.</summary>
    /// <param name="next">Siguiente delegado del pipeline HTTP.</param>
    /// <param name="logger">Registrador inyectado por el contenedor de DI.</param>
    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Ejecuta el siguiente middleware y captura cualquier excepción no controlada.</summary>
    /// <param name="context">Contexto HTTP de la solicitud actual.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión antes de recibir la respuesta; no es un error del servidor.
            _logger.LogInformation(
                "La solicitud {HttpMethod} {RequestPath} fue cancelada por el cliente.",
                context.Request.Method,
                context.Request.Path);
        }
        catch (BadHttpRequestException exception)
        {
            _logger.LogWarning(
                exception,
                "Solicitud HTTP inválida al procesar {HttpMethod} {RequestPath}.",
                context.Request.Method,
                context.Request.Path);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Solicitud inválida.",
                "El cuerpo o los parámetros de la solicitud no son válidos. Verifique el formato JSON y los tipos de datos.");
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(
                exception,
                "JSON inválido al procesar {HttpMethod} {RequestPath}.",
                context.Request.Method,
                context.Request.Path);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Solicitud inválida.",
                "El cuerpo de la solicitud no contiene un JSON válido para el recurso solicitado.");
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Excepción no controlada al procesar {HttpMethod} {RequestPath}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor.",
                "El servidor no pudo procesar la solicitud. Inténtelo nuevamente más tarde.");
        }
    }

    /// <summary>
    /// Escribe una respuesta <see cref="ProblemDetails"/> usando el servicio registrado por
    /// <c>AddProblemDetails</c>, con un respaldo directo si no está disponible.
    /// </summary>
    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        if (context.Response.HasStarted)
        {
            // La respuesta ya comenzó a enviarse; no es posible reemplazarla.
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Type = statusCode == StatusCodes.Status400BadRequest
                ? "https://tools.ietf.org/html/rfc9110#section-15.5.1"
                : "https://tools.ietf.org/html/rfc9110#section-15.6.1",
            Title = title,
            Detail = detail,
            Status = statusCode,
            Instance = context.Request.Path
        };
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        var problemDetailsService = context.RequestServices.GetService<IProblemDetailsService>();
        if (problemDetailsService is not null)
        {
            var written = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = problemDetails
            });

            if (written)
            {
                return;
            }
        }

        // Respaldo si el servicio de ProblemDetails no está registrado o no pudo escribir.
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(problemDetails, CancellationToken.None);
    }
}
