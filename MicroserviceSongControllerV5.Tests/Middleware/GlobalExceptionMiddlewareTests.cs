using System.Text.Json;
using MicroserviceSongControllerV5.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MicroserviceSongControllerV5.Tests.Middleware;

/// <summary>
/// Pruebas del manejo global de excepciones: respuesta ProblemDetails genérica y sin fugas de detalle.
/// </summary>
public sealed class GlobalExceptionMiddlewareTests
{
    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProblemDetails();
        return services.BuildServiceProvider();
    }

    private static DefaultHttpContext CreateContext(ServiceProvider services)
    {
        var context = new DefaultHttpContext
        {
            RequestServices = services
        };
        context.Request.Method = "GET";
        context.Request.Path = "/api/song/1";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<ProblemDetails?> ReadProblemDetailsAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync();
        return JsonSerializer.Deserialize<ProblemDetails>(
            body,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }

    [Fact]
    public async Task InvokeAsync_WithUnhandledException_ReturnsGeneric500ProblemDetails()
    {
        await using var services = CreateServices();
        var context = CreateContext(services);
        var logger = services.GetRequiredService<ILogger<GlobalExceptionMiddleware>>();
        var middleware = new GlobalExceptionMiddleware(
            _ => throw new InvalidOperationException("detalle-interno-secreto"),
            logger);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType, StringComparison.OrdinalIgnoreCase);

        var problem = await ReadProblemDetailsAsync(context);
        Assert.NotNull(problem);
        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
        Assert.Equal("Error interno del servidor.", problem.Title);
        Assert.DoesNotContain("detalle-interno-secreto", problem.Detail, StringComparison.Ordinal);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Fact]
    public async Task InvokeAsync_WithBadHttpRequestException_Returns400ProblemDetails()
    {
        await using var services = CreateServices();
        var context = CreateContext(services);
        var logger = services.GetRequiredService<ILogger<GlobalExceptionMiddleware>>();
        var middleware = new GlobalExceptionMiddleware(
            _ => throw new BadHttpRequestException("El cuerpo JSON es inválido."),
            logger);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType, StringComparison.OrdinalIgnoreCase);

        var problem = await ReadProblemDetailsAsync(context);
        Assert.NotNull(problem);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("Solicitud inválida.", problem.Title);
    }
}
