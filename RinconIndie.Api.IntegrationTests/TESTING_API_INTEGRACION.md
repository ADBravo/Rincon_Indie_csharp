# 🧪 Testing de Integración del API — Integration Tests

Tests de integración del proyecto `RinconIndie.Api`, que validan el **flujo completo HTTP** de cada endpoint: desde la petición del cliente hasta la respuesta del servidor, pasando por autenticación, middleware, validación y handlers.

---

## ⚙️ Requisitos

```bash
dotnet restore
```

> 📌 **No se necesita Firestore, ni Gmail, ni API key de Gemini.** Todos los servicios externos se reemplazan por Fakes en memoria.

---

## 🚀 Cómo ejecutar

```bash
# Ejecutar todos los tests de integración
dotnet test RinconIndie.Api.IntegrationTests

# Ejecutar SOLO los Smoke Tests (útil como primer paso en CI/CD)
dotnet test --filter Category=Smoke

# Ejecutar tests de un módulo específico (ej: solo Users)
dotnet test RinconIndie.Api.IntegrationTests --filter "FullyQualifiedName~UserEndpoints"

# Ver resultado detallado
dotnet test RinconIndie.Api.IntegrationTests --verbosity normal
```

---

## 📁 Estructura del proyecto

```
RinconIndie.Api.IntegrationTests/
├── TestInfrastructure/
│   ├── CustomWebApplicationFactory.cs    ← Factory que levanta el API con Fakes
│   ├── TestAuthHelper.cs                 ← Helper register → login → token para tests autenticados
│   └── Fakes/
│       ├── FakeUserRepository.cs         ← Repositorio de usuarios en memoria
│       ├── FakeCommentRepository.cs      ← Repositorio de comentarios en memoria
│       ├── FakeVisitRepository.cs        ← Repositorio de visitas en memoria
│       ├── FakeEmailService.cs           ← Servicio de email que no envía nada
│       ├── FakeIaService.cs              ← Servicio de IA que retorna respuestas fijas
│       └── FakeFileStorageService.cs     ← Servicio de archivos que no guarda nada
├── Endpoints/
│   ├── UserEndpointsTests.cs             ← Tests de /api/user/*
│   ├── CommentEndpointsTests.cs          ← Tests de /api/comment/*
│   ├── VisitEndpointsTests.cs            ← Tests de /api/visit/*
│   ├── EmailEndpointsTests.cs            ← Tests de /api/email/*
│   ├── IaEndpointsTests.cs               ← Tests de /api/ia/*
│   └── SmokeTests.cs                     ← Pruebas de humo ([Trait("Category", "Smoke")])
└── Acceptance/
    ├── UserAcceptanceTests.cs            ← Historia: registro → login → perfil
    ├── CommentAcceptanceTests.cs         ← Historias: comentario público + comentario con imagen
    ├── IaAcceptanceTests.cs              ← Historia: recomendación de IA
    └── EmailAcceptanceTests.cs           ← Historia: formulario de contacto
```

**Total: 17 archivos de código** (7 infraestructura + 6 tests de endpoints/smoke + 4 acceptance). Las historias de usuario están documentadas en [ACCEPTANCE_TESTS.md](ACCEPTANCE_TESTS.md).

---

## 🧰 Stack de testing

| Paquete                           | Versión  | Propósito                                             |
| --------------------------------- | -------- | ----------------------------------------------------- |
| `xunit`                           | 2.9.3    | Framework de testing                                  |
| `xunit.runner.visualstudio`       | 3.1.4    | Integración con `dotnet test`                         |
| `FluentAssertions`                | 8.10.0   | Aserciones legibles                                   |
| `Microsoft.AspNetCore.Mvc.Testing`| 10.0.12  | Levanta el servidor web en memoria para tests         |
| `coverlet.collector`              | 6.0.4    | Cobertura de código                                   |

---

## 🧠 ¿Qué es un test de integración?

A diferencia de los **unit tests** (que testean una función aislada), los tests de integración **levantan el servidor web completo** y hacen peticiones HTTP reales:

```
Test                              Producción
─────                             ──────────
HttpClient ──→ [Servidor en       Cliente ──→ [Servidor real
                memoria]                       en la nube]
                   │                              │
              ┌────┴────┐                    ┌────┴────┐
              │  Fakes  │                    │ Firestore│
              │ (memory)│                    │ MailKit  │
              └─────────┘                    │ Gemini   │
                                             └─────────┘
```

**Qué se valida:**
- El **enrutamiento** funciona (`/api/user/register` llega al handler correcto)
- La **autenticación JWT** bloquea endpoints protegidos
- El **middleware** de Rate Limiting está configurado (desactivado en Testing)
- La **serialización JSON** funciona (camelCase, Problem Details)
- La **validación** retorna 400 cuando corresponde
- Los **handlers** ejecutan la lógica completa con los Fakes

---

## 🏗️ Cómo funciona el CustomWebApplicationFactory

El componente central es `CustomWebApplicationFactory`, que **reemplaza todos los servicios reales por Fakes**:

```csharp
public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");  // ← activa appsettings.Testing.json

        builder.ConfigureServices(services =>
        {
            // Reemplazar cada servicio real por su Fake
            services.RemoveAll<IUserRepository>();
            services.AddSingleton<IUserRepository, FakeUserRepository>();

            services.RemoveAll<ICommentRepository>();
            services.AddSingleton<ICommentRepository, FakeCommentRepository>();

            services.RemoveAll<IVisitRepository>();
            services.AddSingleton<IVisitRepository, FakeVisitRepository>();

            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService, FakeEmailService>();

            services.RemoveAll<IIaService>();
            services.AddSingleton<IIaService, FakeIaService>();

            services.RemoveAll<IFileStorageService>();
            services.AddSingleton<IFileStorageService, FakeFileStorageService>();
        });
    }
}
```

**Puntos clave:**
- `UseEnvironment("Testing")` activa `appsettings.Testing.json` (JWT secret para tests, sin Rate Limiting)
- `RemoveAll` + `AddSingleton` reemplaza cada implementación real por un Fake en memoria
- Cada test recibe una instancia fresca de la factory → **los tests no comparten datos**

---

## 🔬 Los Fakes — reemplazos en memoria

### FakeUserRepository

```csharp
public sealed class FakeUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new();

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        Task.FromResult(_users.Values.FirstOrDefault(u => u.Email == email));

    public Task<User> AddAsync(User user, CancellationToken ct)
    {
        var id = $"fake-user-{Interlocked.Increment(ref _nextId)}";
        user.AssignId(id);
        _users[id] = user;
        return Task.FromResult(user);
    }
    // ...
}
```

Guarda todo en un `ConcurrentDictionary` en memoria. Parecido a Firestore pero sin red ni configuración.

### FakeIaService

Retorna una respuesta fija sin llamar a Gemini:

```csharp
public Task<ErrorOr<string>> AskAsync(string query, CancellationToken ct)
{
    var answer = $"Respuesta fake sobre videojuegos indie para: {query}";
    return Task.FromResult<ErrorOr<string>>(answer);
}
```

### FakeEmailService / FakeFileStorageService

No hacen nada — solo registran que fueron llamados (para poder hacer asserts).

---

## 📋 Tests por módulo

### 👤 UserEndpointsTests (11 tests)

| Test | Qué valida |
|------|-----------|
| `Register_WithValidData_ShouldReturn201` | Registro válido → 201 Created con id |
| `Register_WithDuplicateEmail_ShouldReturn409` | Email duplicado → 409 Conflict |
| `Register_WithInvalidEmail_ShouldReturn400` | Email inválido → 400 Bad Request |
| `Login_WithCorrectCredentials_ShouldReturn200WithToken` | Login válido → 200 con JWT |
| `Login_WithWrongPassword_ShouldReturn401` | Contraseña incorrecta → 401 Unauthorized |
| `Login_WithNonExistentEmail_ShouldReturn404` | Email no existe → 404 Not Found |
| `GetProfile_WithoutToken_ShouldReturn401` | Sin token → 401 Unauthorized |
| `GetProfile_WithValidToken_ShouldReturn200` | Con token → 200 con perfil |
| `UpdateProfile_WithValidToken_ShouldUpdateOnlyProvidedFields` | PUT parcial → solo cambia lo enviado |
| `GetCount_WithoutToken_ShouldReturn401` | Sin token → 401 |
| `GetCount_WithValidToken_ShouldReturn200` | Con token → 200 con total |

### 💬 CommentEndpointsTests (6 tests)

| Test | Qué valida |
|------|-----------|
| `PostComment_WithoutToken_ShouldReturn401` | Sin token → 401 |
| `PostComment_WithTextOnly_ShouldReturn201WithNullImageUrl` | Solo texto → 201, imageUrl null |
| `PostComment_WithImage_ShouldReturn201WithImageUrl` | Con imagen → 201, imageUrl presente |
| `PostComment_WithEmptyText_ShouldReturn400` | Texto vacío → 400 |
| `GetAll_ShouldReturnCommentsOrderedByCreatedAtDescending` | Listar → orden descendente |
| `GetCount_ShouldReturnTotalCount` | Contar → retorna total |

### 📊 VisitEndpointsTests (2 tests)

| Test | Qué valida |
|------|-----------|
| `Increment_ShouldReturnNewCount` | Incrementar → count + 1 |
| `GetCount_ShouldReturnCurrentCount` | Consultar → retorna count |

### 📧 EmailEndpointsTests (4 tests)

| Test | Qué valida |
|------|-----------|
| `Send_WithValidData_ShouldReturn200` | Envío válido → 200 |
| `Send_WithMissingFields_ShouldReturn400` | Campos faltantes → 400 |
| `Notify_WithValidEmail_ShouldReturn200` | Notificación válida → 200 |
| `Notify_WithInvalidEmail_ShouldReturn400` | Email inválido → 400 |

### 🤖 IaEndpointsTests (3 tests)

| Test | Qué valida |
|------|-----------|
| `Answer_WithoutToken_ShouldReturn401` | Sin token → 401 |
| `Answer_WithValidQuery_ShouldReturn200WithResult` | Con token → 200 con respuesta fake |
| `Answer_WithEmptyQuery_ShouldReturn400` | Query vacío → 400 |

---

## 🚨 Smoke Tests — la primera línea de defensa

Los **Smoke Tests** (`Endpoints/SmokeTests.cs`) son pruebas pocas, rápidas y superficiales a propósito: verifican que lo fundamental del API está **correctamente ensamblado**. Si algo de esto falla, no tiene sentido ejecutar el resto de la suite — algo está roto de raíz.

```bash
# Ejecutarlos solos (ideal como primer paso en un pipeline de CI/CD)
dotnet test --filter Category=Smoke

# Ejecutar toda la suite
dotnet test
```

Están marcados con `[Trait("Category", "Smoke")]` a nivel de clase, así que el filtro los selecciona sin tocar el resto de los tests.

### Qué cubren

| Test | Qué valida |
|------|-----------|
| `Health_ShouldReturn200AndConfirmDataLayerResponds` | `GET /health` → la app arrancó **y** la capa de datos responde |
| `Root_ShouldReturn404` | `GET /` → documenta el comportamiento real (el API no define ruta raíz) |
| `VisitCount_ShouldRespond200` | Routing anónimo + capa de datos (`GET /api/visit/count`) |
| `UserCount_WithRealAuthFlow_ShouldRespond200` | Flujo completo **register → login → token → endpoint** (`GET /api/user/count`) |
| `CommentCount_WithRealAuthFlow_ShouldRespond200` | Autenticación + autorización en Comment (`GET /api/comment/count`) |
| `IaAnswer_WithoutToken_ShouldReturn401` | `POST /api/ia/answer` protegido: routing + auth sin llamar a IA |
| `EmailSend_WithInvalidPayload_ShouldReturn400` | Validación de `POST /api/email/send` rechaza antes de invocar el servicio de correo |

### Decisiones arquitectónicas

- **`GET /health` no toca Firestore directamente.** Reutiliza `GetUserCountQuery`, que pasa por `IUserRepository`: en Testing responde el `FakeUserRepository`, en producción el `VisitRepository`/`UserRepository` real contra Firestore. Así el smoke test comprueba que la app puede comunicarse con su capa de datos sin introducir dependencias externas. (Si el query falla, `/health` responde 503.)
- **No se agregó endpoint raíz.** `GET /` no existe en el API y no se añadió solo para que un checklist pasara; el smoke test valida el comportamiento real (404).
- **Email e Ia nunca se invocan con éxito.** El módulo Email no requiere autenticación, así que el smoke test usa un payload inválido (el validador devuelve 400 antes de llegar al servicio). Para Ia se verifica el 401 sin token: comprueba routing + autenticación sin generar costes de IA.

### Qué NO hacen los Smoke Tests

- ❌ No dependen de Firestore real — usan los Fakes de `CustomWebApplicationFactory`.
- ❌ No envían correos reales — no ejecutan llamadas exitosas a `/api/email/*`.
- ❌ No realizan llamadas reales a proveedores de IA — solo comprueban el 401 sin token.
- ❌ No hacen bypass de seguridad — la autenticación usa el flujo real del API vía `TestAuthHelper` (register → login → token).

---

## 🔍 Anatomía de un test de integración

```csharp
public class UserEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    // IClassFixture: xUnit crea UNA factory para todos los tests de la clase
    public UserEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();  // ← HttpClient que apunta al servidor en memoria
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturn201()
    {
        // Act — hacer una petición HTTP real al servidor en memoria
        var response = await _client.PostAsJsonAsync("/api/user/register", new
        {
            username = "GamerPro123",
            email = "nuevo@example.com",
            firstName = "Juan",
            lastName = "Pérez",
            birthDate = "1990-05-15",
            favoriteGenre = "Aventura",
            password = "MiClaveSegura123",
        });

        // Assert — verificar código de respuesta
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        // Assert — verificar cuerpo de respuesta
        var body = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        body!.User.Username.Should().Be("GamerPro123");
        body.User.Id.Should().NotBeNullOrEmpty();
    }
}
```

**Flujo completo que ejecuta el test:**

```
1. POST /api/user/register (JSON)
   ↓
2. ASP.NET Core Routing → UserEndpointModule.MapPost("/register")
   ↓
3. RegisterUserCommandValidator.Validate() → ¿campos válidos?
   ↓
4. RegisterUserCommandHandler.Handle()
   ├── _userRepositoryMock.GetByEmailAsync() → ¿email existe? (FakeUserRepository)
   ├── _passwordHasher.Hash() → hashear contraseña (BCrypt real)
   └── _userRepositoryMock.AddAsync() → guardar usuario (FakeUserRepository)
   ↓
5. Results.Created(201) → serializar a JSON
   ↓
6. Test recibe HttpResponseMessage → verificar status y body
```

---

## ⚙️ Configuración de Testing

### appsettings.Testing.json

```json
{
  "Jwt": {
    "Secret": "1f254e27c6aa1a4382445337e3f94c8c5a9cd0cf4667b0a606d8cc7a700c5600",
    "ExpiresInMinutes": 60
  }
}
```

- JWT secret fijo para tests (no depende de user-secrets)
- **Sin Rate Limiting** (configurado en `Program.cs` con `IsEnvironment("Testing")`)
- **Sin Firebase** (reemplazado por FakeUserRepository)

### Rate Limiting desactivado

```csharp
// En Program.cs
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddApiRateLimiting();  // ← no se registra en Testing
}

// ...
if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseRateLimiter();  // ← no se activa en Testing
}
```

Esto permite ejecutar muchos tests rápidamente sin que el Rate Limiting bloquee las peticiones.

---

## 🔄 Patrón: Register + Login para tests autenticados

Muchos tests necesitan un token JWT. El helper compartido `TestAuthHelper.RegisterAndLoginAsync` encapsula el patrón registrar un usuario y hacer login (los tests más antiguos tienen su propia copia privada con el mismo comportamiento):

```csharp
private async Task<string> RegisterAndLoginAsync(string email)
{
    // 1. Registrar usuario
    await _client.PostAsJsonAsync("/api/user/register", new
    {
        username = "GamerPro123",
        email,
        firstName = "Juan",
        lastName = "Pérez",
        birthDate = "1990-05-15",
        favoriteGenre = "Aventura",
        password = "MiClaveSegura123",
    });

    // 2. Login para obtener token
    var loginResponse = await _client.PostAsJsonAsync("/api/user/login", new
    {
        email,
        password = "MiClaveSegura123",
    });

    var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
    return body!.Token;
}

// Uso en un test:
var token = await RegisterAndLoginAsync("test@example.com");
_client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token);
```

---

## 🤔 ¿Unit Tests vs Integration Tests?

| Aspecto           | Unit Tests (Application)           | Integration Tests (API)              |
| ----------------- | ---------------------------------- | ------------------------------------ |
| **Alcance**       | 1 función/handler                  | Flujo HTTP completo                  |
| **Velocidad**     | Muy rápidos (~ms)                  | Rápidos (~segundos)                  |
| **Dependencias**  | Mocked (Moq)                      | Fakes en memoria                     |
| **Qué valida**    | Lógica de negocio aislada          | Enrutamiento + middleware + auth     |
| **Necesita base de datos** | No                          | No (usa Fakes)                       |
| **Necesita red**  | No                                | No (servidor en memoria)             |
| **Cuándo usar**   | Para lógica compleja y edge cases  | Para validar que los endpoints responden correctamente |

**Usar ambos:** los unit tests cubren la lógica profunda, los integration tests cubren que todo está conectado correctamente.

---

## ❓ Preguntas frecuentes

**¿Por qué `IClassFixture<CustomWebApplicationFactory>`?**
Es un patrón de xUnit. La factory se crea **una vez** para todos los tests de la clase, y se inyecta en el constructor. Cada test recibe un `HttpClient` nuevo, pero los Fakes se reinician (porque son Singleton y la factory se reconstruye).

**¿Los tests comparten datos entre sí?**
No. Cada `CustomWebApplicationFactory` crea sus propios Fakes en memoria. Los `ConcurrentDictionary` de los repositorios están vacíos al inicio de cada test.

**¿Puedo ejecutar estos tests contra Firestore real?**
No está diseñado para eso. Si quieres testear con Firestore, configura el entorno de testing con credenciales reales y cambia los Fakes por implementaciones reales. Pero eso haría los tests lentos y frágiles.

**¿Por qué se desactiva el Rate Limiting en Testing?**
Porque los tests hacen muchas peticiones rápidas al mismo endpoint. Sin desactivarlo, el Rate Limiting bloquearía las peticiones y los tests fallarían aleatoriamente.

**¿Qué pasa si un test falla?**
xUnit muestra el nombre del test fallido, la excepción, y el stack trace. Los asserts de FluentAssertions muestran mensajes descriptivos como: *"Expected response to be 201 Created, but found 400 Bad Request"*.
