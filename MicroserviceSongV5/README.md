# MicroserviceSongV5

A production-ready **ASP.NET Core Minimal Web API** on **.NET 10 LTS** that provides CRUD operations for songs stored in the existing SQL Server table `dbo.TBL_SONG` of the `BDD_PoliMusic_Song` database.

- **Framework:** ASP.NET Core 10 Minimal APIs
- **ORM:** Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`)
- **Database:** Microsoft SQL Server (existing database and table, no migrations)
- **Documentation:** Swagger / OpenAPI via Swashbuckle (Development only)
- **Pattern:** asynchronous endpoints, built-in dependency injection, ProblemDetails error handling

---

## 1. Project creation commands (.NET CLI)

The project was created and configured with the .NET 10 SDK:

```powershell
# 1. Create the Minimal Web API project (the template already targets net10.0)
dotnet new webapi -n MicroserviceSongV5 -o MicroserviceSongV5 --no-openapi

# 2. Add the SQL Server EF Core provider
dotnet add MicroserviceSongV5/MicroserviceSongV5.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16

# 3. Add Swagger / OpenAPI generation and the Swagger UI
dotnet add MicroserviceSongV5/MicroserviceSongV5.csproj package Swashbuckle.AspNetCore --version 10.3.1

# 4. Enable .NET User Secrets for local development
dotnet user-secrets init --project MicroserviceSongV5/MicroserviceSongV5.csproj
```

### Required NuGet packages

| Package | Version | Purpose |
| --- | --- | --- |
| `Microsoft.EntityFrameworkCore.SqlServer` | `10.0.16` | EF Core 10 SQL Server provider (also brings `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.Relational`) |
| `Swashbuckle.AspNetCore` | `10.3.1` | Swagger/OpenAPI document generation and Swagger UI |

No `Microsoft.EntityFrameworkCore.Design` package and no migrations are used, because the database and `TBL_SONG` already exist and must not be modified.

---

## 2. Project structure

```text
MicroserviceSongV5/
├── Data/
│   └── SongDbContext.cs
├── Endpoints/
│   └── SongEndpoints.cs
├── Models/
│   ├── Song.cs
│   └── SongRequest.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.Development.json
├── appsettings.json
├── MicroserviceSongV5.csproj
├── MicroserviceSongV5.http
├── Program.cs
└── README.md
```

| File | Responsibility |
| --- | --- |
| `Models/Song.cs` | Entity mapped to `dbo.TBL_SONG` (`ID_SONG`, `SONG_NAME`, `SONG_PATH`, `PLAYS`) |
| `Models/SongRequest.cs` | Request DTO for `POST`/`PUT` with DataAnnotations validation and no `ID_SONG` (prevents overposting) |
| `Data/SongDbContext.cs` | `DbContext` with explicit Fluent API mapping to the existing table |
| `Endpoints/SongEndpoints.cs` | All five Minimal API endpoints, validation, metadata, and error helpers |
| `Program.cs` | Configuration, DI registration, Swagger, global exception handling, endpoint mapping |
| `appsettings.json` | Connection string and logging configuration |
| `Properties/launchSettings.json` | `http` and `https` development profiles (Swagger opens automatically) |

---

## 3. Database assumptions (existing schema)

The service expects the database `BDD_PoliMusic_Song` and the following pre-existing table. **It never creates or alters the database or table.**

```sql
CREATE TABLE [TBL_SONG](
    [ID_SONG] [int] IDENTITY(1,1) NOT NULL,
    [SONG_NAME] [varchar](50) NOT NULL,
    [SONG_PATH] [varchar](255) NOT NULL,
    [PLAYS] [int] NULL,
    CONSTRAINT [PK_TBL_SONG] PRIMARY KEY CLUSTERED
    (
        [ID_SONG] ASC
    )
);
```

---

## 4. Database connection and security

The connection string is read from configuration through `IConfiguration` (`GetConnectionString("DefaultConnection")`) and registered with `AddDbContext<SongDbContext>(...)` using `UseSqlServer(...)`. It is never hardcoded in application classes. The application never logs the connection string or passwords, and API error responses never include SQL, stack traces, or connection data.

`appsettings.json` contains the development connection string supplied for this project:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;TrustServerCertificate=True;"
  }
}
```

### Moving credentials out of `appsettings.json`

For shared environments or production, remove the credentials from `appsettings.json` and supply the value through a secret source. `IConfiguration` resolves it automatically with higher precedence than `appsettings.json`.

**Option A — .NET User Secrets (local development):**

```powershell
cd MicroserviceSongV5
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
```

**Option B — Environment variable (containers, CI, production):**

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
dotnet run --project MicroserviceSongV5/MicroserviceSongV5.csproj
```

For production, store the connection string in the platform's secret manager (Azure Key Vault, AWS Secrets Manager, Kubernetes Secrets, etc.), use a least-privilege SQL login, and use `Encrypt=True` with a valid server certificate (`Encrypt=False;TrustServerCertificate=True` is for local development only).

Additional protections in the code:

- EF Core SQL command logging is set to `Warning` to avoid logging statement parameters.
- The global exception handler logs full exceptions only on the server and returns a generic `500` ProblemDetails body (`"An unexpected error occurred."`) without SQL, stack traces, or connection data.
- `IncludeXmlComments` only adds XML documentation from this assembly to Swagger.

---

## 5. Entity Framework Core mapping

`SongDbContext.OnModelCreating` maps `Song` explicitly to the existing schema:

| Property | Column | SQL type | Rules |
| --- | --- | --- | --- |
| `ID_SONG` | `ID_SONG` | `int` | Primary key `PK_TBL_SONG`, `IDENTITY(1,1)` via `UseIdentityColumn(1, 1)` |
| `SONG_NAME` | `SONG_NAME` | `varchar(50)` | Required, non-Unicode, max length 50 |
| `SONG_PATH` | `SONG_PATH` | `varchar(255)` | Required, non-Unicode, max length 255 |
| `PLAYS` | `PLAYS` | `int` | Nullable (`IsRequired(false)`) |

- Table: `entity.ToTable("TBL_SONG", "dbo")`
- No `EnsureCreated`, `Migrate`, or migrations are called by the application.
- All endpoint database calls are asynchronous and receive the request `CancellationToken`: `ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `SaveChangesAsync`.
- `EnableRetryOnFailure()` adds transient SQL Server retry behavior suitable for a microservice.

---

## 6. API endpoints

Base route: `/api/songs`

| Method | Route | Description | Success | Errors |
| --- | --- | --- | --- | --- |
| `GET` | `/api/songs` | Retrieve all songs ordered by `ID_SONG` | `200 OK` (empty array when none) | `500` |
| `GET` | `/api/songs/{id}` | Retrieve one song by `ID_SONG` | `200 OK` | `400` invalid id, `404` not found, `500` |
| `POST` | `/api/songs` | Create a song; `ID_SONG` is generated by IDENTITY | `201 Created` + `Location` header + created body | `400` validation, `500` |
| `PUT` | `/api/songs/{id}` | Update `SONG_NAME`, `SONG_PATH`, `PLAYS` by route id | `204 No Content` | `400` validation/invalid id, `404` not found, `500` |
| `DELETE` | `/api/songs/{id}` | Delete a song by `ID_SONG` | `204 No Content` | `400` invalid id, `404` not found, `500` |

JSON property names match the database columns: `ID_SONG`, `SONG_NAME`, `SONG_PATH`, `PLAYS`. ASP.NET Core's default case-insensitive JSON binding also accepts lower-case variants such as `song_name`.

### Validation rules

| Field | Rule | Error message |
| --- | --- | --- |
| `SONG_NAME` | Required, not blank, max 50 characters | `SONG_NAME is required.` / `SONG_NAME cannot exceed 50 characters.` |
| `SONG_PATH` | Required, not blank, max 255 characters | `SONG_PATH is required.` / `SONG_PATH cannot exceed 255 characters.` |
| `PLAYS` | Optional/nullable, must be `>= 0` | `PLAYS cannot be negative.` |
| route `id` | Positive integer (`> 0`) | `ID_SONG must be a positive integer.` |

Validation failures return `400 Bad Request` as `ValidationProblemDetails`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "SONG_NAME": ["SONG_NAME is required."],
    "PLAYS": ["PLAYS cannot be negative."]
  },
  "traceId": "00-00000000000000000000000000000000-0000000000000000-00"
}
```

Malformed JSON, an empty body, or wrong JSON value types also return `400` with a generic ProblemDetails payload (`title: "Invalid request."`), never internal exception details.

---

## 7. Build and run

### Prerequisites

- .NET 10 SDK (developed with SDK `10.0.401`, runtime `10.0.12`)
- Access to SQL Server with the existing `BDD_PoliMusic_Song` database and `dbo.TBL_SONG` table
- Visual Studio 2022 (latest) or Visual Studio Code with the C# Dev Kit (optional)

### Commands

```powershell
# From the repository root
dotnet restore MicroserviceSongV5/MicroserviceSongV5.csproj
dotnet build MicroserviceSongV5/MicroserviceSongV5.csproj

# HTTPS profile: https://localhost:7072 and http://localhost:5289
dotnet run --project MicroserviceSongV5/MicroserviceSongV5.csproj --launch-profile https

# HTTP-only profile: http://localhost:5289
dotnet run --project MicroserviceSongV5/MicroserviceSongV5.csproj --launch-profile http
```

- Swagger UI (Development only): `https://localhost:7072/swagger` or `http://localhost:5289/swagger`
- OpenAPI JSON: `/swagger/v1/swagger.json`
- If the HTTPS development certificate is not trusted yet: `dotnet dev-certs https --trust`
- The HTTP-only profile logs a harmless `Failed to determine the https port for redirect` warning because `UseHttpsRedirection` has no HTTPS endpoint to redirect to; use the `https` profile to exercise HTTPS redirects.

In Visual Studio, set `MicroserviceSongV5` as the startup project and press `F5`; the `https` profile launches the browser on the Swagger UI. In VS Code, use the built-in C# debugger or `dotnet run`.

---

## 8. Testing every endpoint with Swagger UI

1. Start the API with the `https` (or `http`) profile and open `/swagger`.
2. **GET `/api/songs`** — expand the operation, click **Try it out**, click **Execute**. Expect `200` and the list of songs (or `[]` if the table is empty).
3. **POST `/api/songs`** — click **Try it out**, replace the request body with the example below, click **Execute**. Expect `201 Created`, a `Location` header, and the created song with its generated `ID_SONG`. Copy that id.
4. **GET `/api/songs/{id}`** — enter the new id and execute. Expect `200` with the created song.
5. **PUT `/api/songs/{id}`** — enter the same id and a valid body with updated values, execute. Expect `204 No Content`.
6. **GET `/api/songs/{id}`** again to verify the updated values.
7. **DELETE `/api/songs/{id}`** — execute. Expect `204 No Content`; repeat to confirm `404 Not Found`.
8. Try invalid payloads (missing `SONG_NAME`, `PLAYS: -1`, a 51-character name, an id of `0`) to verify `400` ValidationProblemDetails responses.
9. In non-Development environments Swagger is intentionally not mapped and `/swagger` returns `404`.

The repository also includes `MicroserviceSongV5.http` with ready-to-send requests for Visual Studio and VS Code REST Client users.

---

## 9. Example request and response payloads

### GET `/api/songs` — `200 OK`

```json
[
  {
    "ID_SONG": 1,
    "SONG_NAME": "Adventure",
    "SONG_PATH": "~/songFiles/bensound-adventure.mp3",
    "PLAYS": 1
  },
  {
    "ID_SONG": 2,
    "SONG_NAME": "Dreams",
    "SONG_PATH": "~/songFiles/bensound-dreams.mp3",
    "PLAYS": 1
  }
]
```

### GET `/api/songs/{id}` — `200 OK`

Request:

```http
GET /api/songs/1 HTTP/1.1
Host: localhost:5289
Accept: application/json
```

Response:

```json
{
  "ID_SONG": 1,
  "SONG_NAME": "Adventure",
  "SONG_PATH": "~/songFiles/bensound-adventure.mp3",
  "PLAYS": 1
}
```

Not found (`404 Not Found`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Song not found.",
  "status": 404,
  "detail": "No song was found with ID_SONG 999.",
  "traceId": "00-00000000000000000000000000000000-0000000000000000-00"
}
```

### POST `/api/songs`

Request:

```http
POST /api/songs HTTP/1.1
Host: localhost:5289
Content-Type: application/json

{
  "SONG_NAME": "My New Song",
  "SONG_PATH": "~/songFiles/my-new-song.mp3",
  "PLAYS": 0
}
```

Response (`201 Created`, `Location: http://localhost:5289/api/songs/6`):

```json
{
  "ID_SONG": 6,
  "SONG_NAME": "My New Song",
  "SONG_PATH": "~/songFiles/my-new-song.mp3",
  "PLAYS": 0
}
```

`PLAYS` is optional: omit it (or send `null`) and the column is stored as `NULL`:

```json
{
  "SONG_NAME": "Instrumental",
  "SONG_PATH": "~/songFiles/instrumental.mp3"
}
```

Response:

```json
{
  "ID_SONG": 7,
  "SONG_NAME": "Instrumental",
  "SONG_PATH": "~/songFiles/instrumental.mp3",
  "PLAYS": null
}
```

`ID_SONG` is never accepted from the body; if a client sends it, it is ignored and SQL Server IDENTITY generates the real value.

### PUT `/api/songs/{id}`

Request:

```http
PUT /api/songs/1 HTTP/1.1
Host: localhost:5289
Content-Type: application/json

{
  "SONG_NAME": "Adventure (Remastered)",
  "SONG_PATH": "~/songFiles/bensound-adventure-remastered.mp3",
  "PLAYS": 15
}
```

Response: `204 No Content` with an empty body. A non-existent id returns `404 Not Found`; invalid fields return `400 Bad Request` and no changes are saved. The route id is the only identifier used, so `ID_SONG` cannot be modified.

### DELETE `/api/songs/{id}`

Request:

```http
DELETE /api/songs/6 HTTP/1.1
Host: localhost:5289
```

Response: `204 No Content` with an empty body. Deleting a non-existent id returns `404 Not Found`.

---

## 10. Architecture and implementation decisions

- **Minimal APIs without extra layers.** For a single-table CRUD microservice, adding repositories, services, or generic abstractions would add indirection without value. `SongEndpoints` contains cohesive endpoint handlers, `SongDbContext` is the data-access boundary, and `SongRequest` keeps the API contract separate from the persistence entity.
- **Explicit Fluent API mapping.** Every table, column, type, length, nullability, primary key and identity setting is configured in `SongDbContext.OnModelCreating` so the mapping matches the existing SQL Server schema exactly and does not rely on conventions.
- **Separate request DTO (`SongRequest`).** Prevents clients from writing `ID_SONG` (overposting). Updates always use the route id, satisfying the "do not allow modification of ID_SONG" rule.
- **DataAnnotations validation.** Validation rules are declared once on `SongRequest` and evaluated with `Validator.TryValidateObject`, returning standard `ValidationProblemDetails` keyed by property name. The same rules serve `POST` and `PUT`.
- **Consistent error handling.** `AddProblemDetails()` and a terminal `UseExceptionHandler` handle unexpected failures, while `RouteHandlerOptions.ThrowOnBadRequest = true` routes malformed JSON/type errors through the same handler as a `400` ProblemDetails response. Internal exceptions are logged server-side only.
- **Asynchronous end-to-end.** Every database operation is awaited with `CancellationToken` support from the HTTP request; read-only list queries use `AsNoTracking()`.
- **Swagger in Development only.** `AddEndpointsApiExplorer` + `AddSwaggerGen` include XML documentation, `.WithSummary`/`.WithDescription`, request/response models, and all documented status codes. `SupportNonNullableReferenceTypes` and `NonNullableReferenceTypesAsRequired` keep the generated schemas accurate.
- **Connection string via configuration.** Read once at startup from `IConfiguration`; a clear startup error is thrown if `DefaultConnection` is missing, without printing its value.
- **JSON naming.** `[JsonPropertyName]` attributes expose the exact database column names (`ID_SONG`, `SONG_NAME`, `SONG_PATH`, `PLAYS`), which keeps API payloads aligned with the existing schema and the Swagger schemas consistent with runtime output.

### Assumptions

- The target SQL Server has the `BDD_PoliMusic_Song` database and `dbo.TBL_SONG` table already created exactly as shown above; the local development server used for verification exposed the same `dbo.TBL_SONG` schema in `BDD_PoliMusic`, so runtime checks were performed with a temporary `ConnectionStrings__DefaultConnection` override while keeping the requested connection string in `appsettings.json`.
- The `TBL_SONG` table has no additional mandatory columns or foreign keys that would require extra mapping.
- `PLAYS` may be omitted, sent as `null`, or set to any non-negative 32-bit integer.
- `PUT` is a full replacement of the editable fields (`SONG_NAME`, `SONG_PATH`, `PLAYS`); clients must send `SONG_NAME` and `SONG_PATH` on every update.
- No authentication/authorization is required by the specification; in production this API should sit behind the platform's API gateway or authentication middleware.
- Swagger is intentionally disabled outside Development.

---

## 11. Verification checklist

- [x] `dotnet build` completes with 0 warnings and 0 errors.
- [x] `GET /api/songs` returns `200` with the existing rows.
- [x] `GET /api/songs/{id}` returns `200`, `400` for id `<= 0`, and `404` for an unknown id.
- [x] `POST /api/songs` returns `201`, `Location` header, generated `ID_SONG`, and ignores any client-supplied `ID_SONG`; omitted `PLAYS` stores `NULL`.
- [x] `PUT /api/songs/{id}` returns `204` and persists changes; returns `404` for unknown id and `400` for invalid data without saving.
- [x] `DELETE /api/songs/{id}` returns `204`; repeating it or using an unknown id returns `404`.
- [x] Required/length/negative-value validation returns structured `400` ProblemDetails.
- [x] Malformed JSON, empty body, and wrong JSON types return `400` ProblemDetails without internal details.
- [x] Swagger UI loads in Development and `/swagger/v1/swagger.json` exposes all five operations, summaries, models and response codes.
- [x] In Production, Swagger endpoints return `404` and a database connectivity failure returns only a generic `500` ProblemDetails payload (verified against an unavailable database; server-side logs contained no password or connection string).
