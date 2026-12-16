using System.Reflection;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Read the connection string from configuration (appsettings.json, User Secrets, or
// the ConnectionStrings__DefaultConnection environment variable). Never hardcode it in code.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "The connection string 'DefaultConnection' is not configured. " +
        "Set it in appsettings.json, .NET User Secrets, or the ConnectionStrings__DefaultConnection environment variable.");
}

// Register the EF Core context with the SQL Server provider. Transient failures are retried
// because this service is expected to run as an independent microservice.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));

// Generate consistent RFC 7807 ProblemDetails responses for errors.
builder.Services.AddProblemDetails();

// Let malformed bodies and type mismatches surface as BadHttpRequestException so the global
// exception handler below can return a consistent 400 ProblemDetails payload in every environment.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SupportNonNullableReferenceTypes();
    options.NonNullableReferenceTypesAsRequired();

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongV5 API",
        Version = "v1",
        Description = "CRUD microservice for songs stored in the existing SQL Server table dbo.TBL_SONG (database BDD_PoliMusic_Song)."
    });

    var xmlDocumentationFile = Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(xmlDocumentationFile))
    {
        options.IncludeXmlComments(xmlDocumentationFile, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

// Catch every unhandled exception and return a generic ProblemDetails response. The real
// exception is logged on the server; database errors, SQL, and connection strings never reach clients.
app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var logger = context.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("MicroserviceSongV5.UnhandledException");

        if (exception is BadHttpRequestException badHttpRequestException)
        {
            logger.LogWarning(
                exception,
                "Invalid HTTP request received for {HttpMethod} {RequestPath}",
                context.Request.Method,
                context.Request.Path);

            await Results.Problem(
                    title: "Invalid request.",
                    detail: "The request body or parameters are invalid. Verify the JSON format and value types.",
                    statusCode: badHttpRequestException.StatusCode)
                .ExecuteAsync(context);
            return;
        }

        logger.LogError(
            exception,
            "Unhandled exception while processing {HttpMethod} {RequestPath}",
            context.Request.Method,
            context.Request.Path);

        await Results.Problem(
                title: "An unexpected error occurred.",
                detail: "The server could not process the request. Please try again later.",
                statusCode: StatusCodes.Status500InternalServerError)
            .ExecuteAsync(context);
    });
});

// Swagger is exposed only in the Development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 API v1");
        options.DocumentTitle = "MicroserviceSongV5 API - Swagger UI";
        options.EnableTryItOutByDefault();
    });
}

app.UseHttpsRedirection();

app.MapSongEndpoints();

app.Run();
