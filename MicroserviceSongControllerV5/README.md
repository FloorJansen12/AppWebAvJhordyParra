# MicroserviceSongControllerV5

Web API RESTful **basada en controladores** (no Minimal APIs) desarrollada con **ASP.NET Core 10**, **Entity Framework Core 10** y **SQL Server**. Expone operaciones CRUD sobre la tabla existente `dbo.TBL_SONG` de la base de datos `BDD_PoliMusic_Song`.

| Elemento | Versión / decisión |
| --- | --- |
| SDK probado | .NET SDK `10.0.401` (runtime ASP.NET Core `10.0.12`) |
| Framework objetivo | `net10.0` (LTS) |
| ORM | Entity Framework Core `10.0.16` (`Microsoft.EntityFrameworkCore.SqlServer`) |
| Documentación | Swashbuckle.AspNetCore `10.3.1` (Swagger UI solo en Development) |
| Estilo de API | Controladores RESTful con `[ApiController]` y `[Route("api/[controller]")]` |
| Patrón de acceso | `AddDbContext` + `AddScoped<ISongService, SongService>` |
| Base de datos | Esquema existente; **sin migraciones ni `EnsureCreated`** |
| Pruebas | xUnit `2.9.3`, Moq `4.20.72`, EF Core InMemory `10.0.16` |

> **Nota sobre la versión:** el entorno dispone de .NET 10 LTS, por lo que se utiliza `net10.0` con EF Core 10.0.16. No fue necesario recurrir a una versión anterior.

---

## FASE 1. Diseño de la arquitectura

### Arquitectura por capas

```text
Cliente HTTP
    │
    ▼
SongController            (Controllers)      Expone /api/song, valida el contrato HTTP y traduce a códigos 200/201/204/400/404.
    │  ISongService
    ▼
SongService               (Services)         Lógica de negocio y acceso a datos asíncrono con EF Core.
    │  SongDbContext
    ▼
SongDbContext + SongConfiguration (Data / Configurations)  Mapeo Fluent API a dbo.TBL_SONG.
    │
    ▼
SQL Server — BDD_PoliMusic_Song.dbo.TBL_SONG
```

Componentes transversales:

- **DTOs:** separan el contrato HTTP de la entidad de persistencia y evitan overposting de la clave primaria.
- **Interfaces:** `ISongService` desacopla el controlador de la implementación y facilita las pruebas con Moq.
- **Middleware:** `GlobalExceptionMiddleware` captura excepciones no controladas y devuelve `ProblemDetails` sin filtrar detalles internos.
- **Configurations:** `SongConfiguration` concentra el mapeo Fluent API de la entidad.
- **Program.cs:** composición de servicios, pipeline HTTP, Swagger, ProblemDetails y autorización.

### Estructura de carpetas y archivos

```text
MicroserviceSongControllerV5/
├── Controllers/
│   └── SongController.cs
├── Data/
│   └── SongDbContext.cs
├── Models/
│   └── Song.cs
├── DTOs/
│   ├── SongCreateDto.cs
│   ├── SongUpdateDto.cs
│   └── SongResponseDto.cs
├── Interfaces/
│   └── ISongService.cs
├── Services/
│   └── SongService.cs
├── Configurations/
│   └── SongConfiguration.cs
├── Middleware/
│   └── GlobalExceptionMiddleware.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── MicroserviceSongControllerV5.csproj
├── MicroserviceSongControllerV5.http
├── Program.cs
└── README.md

MicroserviceSongControllerV5.Tests/        (proyecto adicional de pruebas unitarias)
├── Configurations/SongConfigurationTests.cs
├── Controllers/SongControllerTests.cs
├── DTOs/SongDtoValidationTests.cs
├── Middleware/GlobalExceptionMiddlewareTests.cs
├── Services/SongServiceTests.cs
├── Usings.cs
└── MicroserviceSongControllerV5.Tests.csproj
```

### Responsabilidad de cada componente

| Archivo / carpeta | Responsabilidad |
| --- | --- |
| `Controllers/SongController.cs` | Endpoints REST, códigos HTTP, `Location` con `CreatedAtAction`, `ProblemDetails` para 400/404. No accede a EF Core. |
| `Interfaces/ISongService.cs` | Contrato asíncrono de negocio con `CancellationToken` y DTOs. |
| `Services/SongService.cs` | Implementación con EF Core: `AsNoTracking`, `FindAsync`, `SaveChangesAsync`, gestión de recursos inexistentes. |
| `Data/SongDbContext.cs` | Contexto EF Core; `DbSet<Song> Songs`; aplica la configuración Fluent API. |
| `Configurations/SongConfiguration.cs` | Mapeo explícito de tabla, columnas, tipos `varchar`, longitudes, nulabilidad, PK e `IDENTITY`. |
| `Models/Song.cs` | Entidad de persistencia (`IdSong`, `SongName`, `SongPath`, `Plays`). |
| `DTOs/SongCreateDto.cs` | Contrato de entrada de `POST`; validaciones de obligatoriedad, longitud y `Plays >= 0`. |
| `DTOs/SongUpdateDto.cs` | Contrato de entrada de `PUT`; mismas validaciones; sin `IdSong`. |
| `DTOs/SongResponseDto.cs` | Contrato de salida; nunca expone detalles de EF Core. |
| `Middleware/GlobalExceptionMiddleware.cs` | Captura global de excepciones, registro con `ILogger<T>` y respuesta `ProblemDetails` genérica. |
| `Program.cs` | Configuración, DI, JSON, ProblemDetails, Swagger, HTTPS, autorización y mapeo de controladores. |
| `appsettings.json` | Cadena de conexión de desarrollo y niveles de logging. |
| `appsettings.Development.json` | Configuración de logging para desarrollo. |
| `Properties/launchSettings.json` | Perfiles `https` (`https://localhost:7073;http://localhost:5290`) y `http` (`http://localhost:5290`). |
| `MicroserviceSongControllerV5.http` | Solicitudes listas para probar manualmente los endpoints. |
| `MicroserviceSongControllerV5.Tests/` | Pruebas unitarias de servicio, controlador, validaciones, mapeo y middleware. |

---

## FASE 2. Configuración del proyecto

### Comandos de creación (referencia reproducible)

```powershell
# Desde la raíz del repositorio
dotnet new webapi -n MicroserviceSongControllerV5 -o MicroserviceSongControllerV5 --use-controllers --no-openapi

dotnet add MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj package Swashbuckle.AspNetCore --version 10.3.1
dotnet user-secrets init --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj

# Proyecto de pruebas
dotnet new xunit -n MicroserviceSongControllerV5.Tests -o MicroserviceSongControllerV5.Tests
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj reference MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj package Microsoft.EntityFrameworkCore.InMemory --version 10.0.16
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj package Moq --version 4.20.72
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj package Microsoft.NET.Test.Sdk --version 18.13.0
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj package xunit --version 2.9.3
dotnet add MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj package xunit.runner.visualstudio --version 3.1.5
```

> El template `webapi --use-controllers` genera archivos de ejemplo (`WeatherForecast`); en este proyecto se reemplazaron por la implementación real de canciones. El `UserSecretsId` del `.csproj` quedó configurado para desarrollo local.

### Paquetes NuGet

| Paquete | Versión | Proyecto | Propósito |
| --- | --- | --- | --- |
| `Microsoft.EntityFrameworkCore.SqlServer` | `10.0.16` | Principal | Proveedor EF Core para SQL Server. |
| `Swashbuckle.AspNetCore` | `10.3.1` | Principal | Generación OpenAPI y Swagger UI. |
| `Microsoft.EntityFrameworkCore.InMemory` | `10.0.16` | Pruebas | Base de datos en memoria para pruebas de `SongService`. |
| `Moq` | `4.20.72` | Pruebas | Simulación de `ISongService` en pruebas del controlador. |
| `Microsoft.NET.Test.Sdk` | `18.13.0` | Pruebas | Infraestructura de ejecución de pruebas. |
| `xunit` | `2.9.3` | Pruebas | Framework de pruebas unitarias. |
| `xunit.runner.visualstudio` | `3.1.5` | Pruebas | Adaptador de xUnit para `dotnet test` / Visual Studio. |

No se instala `Microsoft.EntityFrameworkCore.Design` ni se crean migraciones: la base de datos y la tabla ya existen y no deben modificarse.

### Cadena de conexión y registro del DbContext

`appsettings.json` contiene la cadena solicitada:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;TrustServerCertificate=True;"
  }
}
```

`Program.cs` lee la cadena desde configuración, valida que exista (sin imprimir su valor) y registra el contexto:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "La cadena de conexión 'DefaultConnection' no está configurada. " +
        "Defínala en appsettings.json, en User Secrets o en la variable de entorno ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));

builder.Services.AddScoped<ISongService, SongService>();
```

- `AddDbContext` registra `SongDbContext` con ciclo de vida **Scoped** por defecto.
- `ISongService`/`SongService` también es **Scoped**.
- `UseSqlServer` usa el proveedor SQL Server y `EnableRetryOnFailure` agrega reintentos ante errores transitorios.
- El `DbContext` nunca se instancia con `new`; se inyecta por constructor en `SongService`.

### Credenciales fuera de `appsettings.json` (producción)

La cadena con credenciales en `appsettings.json` es la solicitada para el laboratorio. Para producción se debe retirar de ese archivo y usar una fuente de secretos con mayor precedencia:

**User Secrets (solo desarrollo local):**

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=REEMPLAZAR;Encrypt=True;TrustServerCertificate=False;" --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj
```

**Variable de entorno (contenedores, CI/CD, producción):**

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=REEMPLAZAR;Encrypt=True;TrustServerCertificate=False;"
dotnet run --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj --launch-profile https
```

En producción se recomienda un gestor de secretos (Azure Key Vault, AWS Secrets Manager, Kubernetes Secrets, etc.), un login SQL con privilegios mínimos y `Encrypt=True` con certificado válido. `Encrypt=False;TrustServerCertificate=True` es solo para el entorno local del laboratorio. La aplicación no registra la cadena de conexión ni contraseñas, y las respuestas de error nunca incluyen SQL, trazas ni credenciales.

---

## FASE 3. Implementación

### Mapeo SQL Server ↔ Entity Framework Core

| Columna SQL Server | Propiedad C# | Configuración Fluent API |
| --- | --- | --- |
| `ID_SONG int IDENTITY(1,1) NOT NULL` | `IdSong` (`int`) | `HasColumnName("ID_SONG")`, `HasColumnType("int")`, `UseIdentityColumn(1, 1)`, clave primaria `PK_TBL_SONG` |
| `SONG_NAME varchar(50) NOT NULL` | `SongName` (`string`) | `HasColumnName("SONG_NAME")`, `HasColumnType("varchar(50)")`, `HasMaxLength(50)`, `IsUnicode(false)`, `IsRequired()` |
| `SONG_PATH varchar(255) NOT NULL` | `SongPath` (`string`) | `HasColumnName("SONG_PATH")`, `HasColumnType("varchar(255)")`, `HasMaxLength(255)`, `IsUnicode(false)`, `IsRequired()` |
| `PLAYS int NULL` | `Plays` (`int?`) | `HasColumnName("PLAYS")`, `HasColumnType("int")`, `IsRequired(false)` |

- Tabla: `ToTable("TBL_SONG", "dbo")`.
- `IsUnicode(false)` + `varchar(n)` garantizan que EF Core no convierta las columnas a `nvarchar`.
- `SongDbContext.OnModelCreating` aplica `SongConfiguration` y no llama a `Migrate()` ni `EnsureCreated()`.
- La base de datos verificada tiene la restricción real `PK_TBL_SONG_MS`; el modelo declara `PK_TBL_SONG` según el DDL entregado. Al no usarse migraciones, el nombre de la restricción no afecta las operaciones CRUD de EF Core.

### Endpoints

La ruta base es `[Route("api/[controller]")]` con el controlador `SongController`, por lo que las rutas son `/api/song` (sin distinguir mayúsculas/minúsculas). Swagger muestra `/api/Song` porque `[controller]` toma el nombre de la clase; `/api/song` y `/api/Song` resuelven al mismo endpoint.

| Método | Endpoint | Acción | Éxito | Errores documentados |
| --- | --- | --- | --- | --- |
| `GET` | `/api/song` | Listar todas las canciones ordenadas por `IdSong` | `200 OK` + `SongResponseDto[]` | `500` |
| `GET` | `/api/song/{id}` | Obtener canción por `ID_SONG` | `200 OK` + `SongResponseDto` | `400`, `404`, `500` |
| `POST` | `/api/song` | Registrar canción; `ID_SONG` generado por SQL Server | `201 Created` + `Location` + `SongResponseDto` | `400`, `500` |
| `PUT` | `/api/song/{id}` | Actualizar `SONG_NAME`, `SONG_PATH`, `PLAYS` del recurso indicado en la ruta | `200 OK` + `SongResponseDto` | `400`, `404`, `500` |
| `DELETE` | `/api/song/{id}` | Eliminar canción por `ID_SONG` | `204 No Content` | `400`, `404`, `500` |

### Decisiones de contrato y validación

- **DTOs independientes:** el cliente nunca recibe ni envía entidades de EF Core.
- **Clave primaria protegida:** `SongCreateDto` y `SongUpdateDto` no tienen `IdSong`. Además, `JsonUnmappedMemberHandling.Disallow` hace que cualquier propiedad desconocida (incluido `idSong`) devuelva `400 Bad Request`. En `PUT`, el recurso se identifica exclusivamente con el `id` de la ruta.
- **Actualización consistente:** `PUT /api/song/{id}` con un `id` que no corresponde a ningún recurso devuelve `404 Not Found`; un `id` no entero o `<= 0` devuelve `400 Bad Request`.
- **Validaciones de entrada:**
  - `SongName`: obligatorio, no vacío ni solo espacios, máximo 50 caracteres.
  - `SongPath`: obligatorio, no vacío ni solo espacios, máximo 255 caracteres.
  - `Plays`: opcional/nullable; si se envía, entero `>= 0`.
- **Respuestas de error:** `ProblemDetails` / `ValidationProblemDetails` (RFC 9457) con `status`, `title`, `detail`, `instance` y `traceId`.
- **Actualización:** devuelve `200 OK` con el recurso actualizado (no `204`), según el requisito de respuesta exitosa para actualización.
- **Serialización:** camelCase (`idSong`, `songName`, `songPath`, `plays`); la entrada JSON es insensible a mayúsculas/minúsculas.

### Manejo centralizado de errores

`GlobalExceptionMiddleware` es el primer middleware del pipeline:

- `OperationCanceledException` con solicitud abortada: se registra como información y no se intenta escribir respuesta.
- `BadHttpRequestException` / `JsonException`: `400 Bad Request` con `ProblemDetails` genérico.
- Cualquier otra excepción (incluidas fallas de SQL Server): se registra en el servidor con `ILogger<GlobalExceptionMiddleware>` y se devuelve `500 Internal Server Error` con mensaje genérico.
- Si la respuesta ya comenzó, no se intenta reemplazarla.
- No se exponen trazas, SQL, cadenas de conexión ni contraseñas al cliente.

### Swagger / OpenAPI

- `AddEndpointsApiExplorer()` + `AddSwaggerGen()` con documento `v1`, título, descripción, comentarios XML y soporte de tipos de referencia no anulables.
- `UseSwagger()` y `UseSwaggerUI()` solo en `Development`; en `Production` `/swagger` devuelve `404`.
- Swagger UI: `https://localhost:7073/swagger` (perfil `https`) o `http://localhost:5290/swagger` (perfil `http`).
- OpenAPI JSON: `/swagger/v1/swagger.json`.

---

## FASE 4. Ejecución del proyecto

### Prerrequisitos

- .NET 10 SDK (`10.0.401` o compatible).
- SQL Server accesible en `localhost` con la base `BDD_PoliMusic_Song`, el login `usr_polimusic` y la tabla `dbo.TBL_SONG`.
- Certificado HTTPS de desarrollo confiable (para el perfil `https`): `dotnet dev-certs https --trust`.

### Restaurar, compilar y probar

```powershell
# Restaurar y compilar
dotnet restore MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj
dotnet build MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj

# Ejecutar las pruebas unitarias
dotnet test MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj
```

### Ejecutar la API

```powershell
# Perfil HTTPS (https://localhost:7073 y http://localhost:5290)
dotnet run --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj --launch-profile https

# Perfil solo HTTP (http://localhost:5290)
dotnet run --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj --launch-profile http
```

- Swagger UI: `https://localhost:7073/swagger` o `http://localhost:5290/swagger`.
- En Visual Studio: establecer `MicroserviceSongControllerV5` como proyecto de inicio y ejecutar con el perfil `https`.
- El perfil `http` muestra una advertencia benigna de `UseHttpsRedirection` porque no hay puerto HTTPS configurado; el perfil `https` permite comprobar la redirección `307` de HTTP a HTTPS.

### Comprobar la conexión a SQL Server

```powershell
sqlcmd -S localhost -U usr_polimusic -P Politecnica1 -C -d BDD_PoliMusic_Song -Q "SELECT COUNT(*) AS TotalSongs FROM dbo.TBL_SONG;"
```

La aplicación no crea ni migra la base de datos: solo lee y escribe en la tabla existente.

---

## FASE 5. Pruebas

### Casos de prueba manuales / integración

| # | Método | URL | Cuerpo / condición | HTTP esperado | Resultado verificado |
| --- | --- | --- | --- | --- | --- |
| 1 | `GET` | `/api/song` | — | `200 OK` | Lista de 12 canciones existentes; arreglo vacío si no hay filas. |
| 2 | `GET` | `/api/song/1` | — | `200 OK` | Canción con `idSong`, `songName`, `songPath`, `plays`. |
| 3 | `POST` | `/api/song` | `{"songName":"Example Song","songPath":"C:/Music/example.mp3","plays":0}` | `201 Created` | `Location: https://localhost:7073/api/Song/13` y cuerpo con `idSong: 13`. |
| 4 | `PUT` | `/api/song/{id}` | `{"songName":"Example Song (Remastered)","songPath":"C:/Music/example-remastered.mp3","plays":15}` | `200 OK` | Recurso actualizado y persistido; `plays: null` también válido. |
| 5 | `DELETE` | `/api/song/{id}` | — | `204 No Content` | Sin cuerpo; la siguiente consulta devuelve `404`. |
| 6 | `GET` | `/api/song/999999` | ID inexistente | `404 Not Found` | `ProblemDetails`: `"No existe una canción con IdSong 999999."` |
| 7 | `POST` | `/api/song` | `songName` vacío, 51 caracteres, `plays: -1`, JSON mal formado, cuerpo vacío o `idSong` incluido | `400 Bad Request` | `ValidationProblemDetails` con errores por campo; no se crea ningún registro. |
| 8 | `PUT` | `/api/song/999999` | Cuerpo válido | `404 Not Found` | El ID de ruta no corresponde a un recurso existente. |
| 9 | `PUT` | `/api/song/{id}` | Cuerpo con `"idSong": 14` distinto al de la ruta | `400 Bad Request` | Propiedad no permitida; el recurso original no se modifica. |
| 10 | `GET/PUT/DELETE` | `/api/song/0` o `/api/song/-1` | ID no positivo | `400 Bad Request` | `ValidationProblemDetails` con error en `id`. |
| 11 | `GET` | `/api/song/abc` | ID no entero | `400 Bad Request` | Error de enlace de modelo en `id`. |
| 12 | `GET` | `/api/song/13` | Canción ya eliminada | `404 Not Found` | `ProblemDetails`. |

Ejemplo de solicitud `POST`:

```json
{
  "songName": "Example Song",
  "songPath": "C:/Music/example.mp3",
  "plays": 0
}
```

Respuesta `201 Created`:

```http
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: https://localhost:7073/api/Song/13

{
  "idSong": 13,
  "songName": "Example Song",
  "songPath": "C:/Music/example.mp3",
  "plays": 0
}
```

Respuesta `200 OK` de `GET /api/song/1`:

```json
{
  "idSong": 1,
  "songName": "Adventure",
  "songPath": "../songFiles/bensound-adventure.mp3",
  "plays": null
}
```

Respuesta `404 Not Found`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Canción no encontrada.",
  "status": 404,
  "detail": "No existe una canción con IdSong 999999.",
  "instance": "/api/song/999999",
  "traceId": "0HNQUO0NCQDDC:00000001"
}
```

Respuesta `400 Bad Request` por validación de DTO:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "instance": "/api/song",
  "errors": {
    "SongName": ["El nombre de la canción es obligatorio."],
    "Plays": ["El número de reproducciones debe ser un entero mayor o igual que cero."]
  },
  "traceId": "0HNQUO0NCQDDJ:00000001"
}
```

> Los errores estructurales de JSON (sintaxis, tipo incorrecto o propiedad desconocida) son generados por el enlazador de modelos de ASP.NET Core; los errores de negocio y de campos de los DTOs usan mensajes en español.

### Pruebas unitarias

El proyecto `MicroserviceSongControllerV5.Tests` contiene **35 pruebas**:

- `SongServiceTests` (10): listar ordenado/vacío, obtener existente/inexistente, crear con `plays` y con `null`, actualizar existente/inexistente sin cambiar `IdSong`, eliminar existente/inexistente.
- `SongControllerTests` (12): `200`, `201` con `CreatedAtAction`, `204`, `400`, `404` y verificación de que no se invoca el servicio ante IDs inválidos.
- `SongDtoValidationTests` (9): obligatoriedad, longitudes máximas, `plays` negativo, `plays` nulo y DTO de actualización.
- `SongConfigurationTests` (2): tabla, esquema, columnas, tipos `varchar(n)`, no Unicode, nulabilidad, clave primaria, identidad y conjunto exacto de propiedades.
- `GlobalExceptionMiddlewareTests` (2): `500` genérico sin filtrar el mensaje interno y `400` para solicitudes inválidas.

Ejecución:

```powershell
dotnet test MicroserviceSongControllerV5.Tests/MicroserviceSongControllerV5.Tests.csproj
```

Resultado de la última ejecución: **35 superadas, 0 con error, 0 omitidas**.

### Posibles errores y soluciones

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| `La cadena de conexión 'DefaultConnection' no está configurada` | Falta la sección `ConnectionStrings` o la variable de entorno | Revisar `appsettings.json`, User Secrets o `ConnectionStrings__DefaultConnection`. |
| `Login failed for user 'usr_polimusic'` / `Cannot open database` | Credenciales incorrectas, SQL Server detenido o base inexistente | Verificar servicio SQL Server, login y base `BDD_PoliMusic_Song`; el cliente recibe un `500` genérico. |
| `The SSL connection could not be established` | Certificado no confiable con `Encrypt=True` | En local usar `TrustServerCertificate=True`; en producción instalar un certificado válido. |
| `Failed to determine the https port for redirect` | Perfil `http` sin endpoint HTTPS | Usar el perfil `https`; la advertencia es benigna en `http`. |
| `Failed to bind to address ... address already in use` | Puerto `5290` o `7073` ocupado | Detener el proceso que usa el puerto o cambiar `applicationUrl` en `launchSettings.json`. |
| `404` en `/swagger` | Entorno `Production` | Swagger solo está habilitado en `Development`; usar `ASPNETCORE_ENVIRONMENT=Development` para documentación local. |
| `400` al enviar `idSong` en `POST`/`PUT` | El serializador rechaza propiedades no declaradas en los DTOs | No enviar la clave primaria; en `PUT` el ID va solo en la ruta. |
| `404` en `PUT /api/song/{id}` | No existe una canción con ese `ID_SONG` | Consultar `GET /api/song` y usar un ID existente. |
| `500` genérico con base caída | Error no controlado de SQL Server | Revisar logs del servidor; el cliente no recibe detalles internos. |

### Datos de prueba

Durante la verificación se crearon canciones de prueba (IDs generados `13` y `14`), se actualizaron y se eliminaron mediante `DELETE`. La tabla quedó nuevamente con **12 filas** (IDs `1` a `12`). El valor `IDENT_CURRENT` de la columna `IDENTITY` avanzó; los huecos de identidad son normales en SQL Server y no afectan la funcionalidad.

---

## FASE 6. Verificación final

| Comprobación | Resultado |
| --- | --- |
| `dotnet build` del proyecto principal | Correcto, 0 advertencias, 0 errores (verificado en Debug y Release). |
| `dotnet test` del proyecto de pruebas | 35 superadas, 0 con error, 0 omitidas. |
| Namespaces, clases y dependencias | Coherentes; compilación completa sin errores. |
| Registro DI | `AddDbContext<SongDbContext>` y `AddScoped<ISongService, SongService>()` registrados. |
| Mapeo EF Core | Validado por pruebas de metadatos y por CRUD real contra `dbo.TBL_SONG`. |
| Endpoints CRUD | 5 endpoints verificados en ejecución con `curl` y presentes en Swagger. |
| `POST` | `201`, `Location`, ID `IDENTITY` generado y `plays` opcional. |
| `PUT` | `200` con actualización persistida; `404` para ID inexistente; `400` para ID inválido o cuerpo con `idSong`. |
| `DELETE` | `204` sin cuerpo; segundo intento `404`. |
| Validaciones | `400` con `ValidationProblemDetails`; datos no válidos no persisten. |
| ProblemDetails | `application/problem+json` con `traceId`; `500` genérico sin detalles internos. |
| Swagger UI / OpenAPI | Disponible en Development; 5 operaciones con resúmenes, descripciones, esquemas y códigos documentados. |
| Swagger en Production | `/swagger/index.html` devuelve `404`. |
| Base de datos | No se agregaron migraciones ni llamadas a `EnsureCreated`/`Migrate`; estructura intacta y datos de prueba eliminados. |
| Credenciales | No se exponen en respuestas ni en logs; la contraseña no aparece en la salida de error. |

### Notas de entorno

- El proyecto fue compilado y probado en este entorno con .NET SDK `10.0.401`, SQL Server local `MSSQLSERVER` en ejecución y la base `BDD_PoliMusic_Song` accesible con el login proporcionado.
- La verificación de `500` en `Production` se realizó con una instancia temporal apuntando a una base inexistente; se confirmó que el cliente recibe únicamente `ProblemDetails` genérico y que `/swagger` no está expuesto.
- El perfil `https` usa `https://localhost:7073` y `http://localhost:5290`; el perfil `http` usa `http://localhost:5290`.
