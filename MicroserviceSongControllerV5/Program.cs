using System.Reflection;
using System.Text.Json.Serialization;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Middleware;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexión se lee de configuración (appsettings, User Secrets o la variable de
// entorno ConnectionStrings__DefaultConnection). Nunca se escribe directamente en el código.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "La cadena de conexión 'DefaultConnection' no está configurada. " +
        "Defínala en appsettings.json, en User Secrets o en la variable de entorno ConnectionStrings__DefaultConnection.");
}

// AddDbContext registra SongDbContext con ciclo de vida Scoped. EnableRetryOnFailure agrega
// reintentos ante fallos transitorios del proveedor SQL Server.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));

// Servicios de aplicación: el controlador depende de la interfaz, no de la implementación.
builder.Services.AddScoped<ISongService, SongService>();

// Controladores + JSON: se rechazan propiedades no declaradas en los DTOs para impedir, por
// ejemplo, que un cliente intente enviar idSong en el cuerpo de POST o PUT.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    });

// Servicios de autorización requeridos por UseAuthorization. No hay esquemas de autenticación
// configurados porque el alcance actual no exige autenticación.
builder.Services.AddAuthorization();

// ProblemDetails estandarizado (RFC 9457) con instance y traceId en todas las respuestas de error.
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Instance ??= context.HttpContext.Request.Path;
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
    };
});

// Swagger / OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5 API",
        Version = "v1",
        Description = "Web API RESTful basada en controladores para gestionar canciones (CRUD) sobre la tabla existente dbo.TBL_SONG de SQL Server."
    });

    options.SupportNonNullableReferenceTypes();
    options.NonNullableReferenceTypesAsRequired();

    var xmlDocumentationFile = Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(xmlDocumentationFile))
    {
        options.IncludeXmlComments(xmlDocumentationFile, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

// Debe ser el primer middleware para capturar excepciones de todo el pipeline posterior.
app.UseMiddleware<GlobalExceptionMiddleware>();

// Swagger UI solo se expone en desarrollo; en producción no se publica la documentación.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 API v1");
        options.DocumentTitle = "MicroserviceSongControllerV5 API - Swagger UI";
        options.EnableTryItOutByDefault();
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
