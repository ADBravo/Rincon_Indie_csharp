# 🧪 Testing de la capa Application — Unit Tests

Tests unitarios de la capa `RinconIndie.Application`, que valida la lógica de negocio (handlers CQRS y validadores FluentValidation) **sin tocar base de datos ni servicios externos**.

---

## ⚙️ Requisitos

```bash
dotnet restore
```

---

## 🚀 Cómo ejecutar

```bash
# Ejecutar todos los tests de Application
dotnet test RinconIndie.Application.Tests

# Ejecutar un archivo específico (ej: solo validadores de User)
dotnet test RinconIndie.Application.Tests --filter "FullyQualifiedName~Users.Commands.RegisterUser"

# Ver resultado detallado
dotnet test RinconIndie.Application.Tests --verbosity normal
```

---

## 📁 Estructura del proyecto

```
RinconIndie.Application.Tests/
├── Users/
│   ├── Commands/
│   │   ├── RegisterUserCommandHandlerTests.cs      ← Handler de registro
│   │   ├── RegisterUserCommandValidatorTests.cs    ← Validador de registro
│   │   ├── LoginUserCommandHandlerTests.cs          ← Handler de login
│   │   └── UpdateUserProfileCommandHandlerTests.cs  ← Handler de actualizar perfil
│   └── Queries/
│       ├── GetUserProfileQueryHandlerTests.cs       ← Handler de obtener perfil
│       └── GetUserCountQueryHandlerTests.cs         ← Handler de contar usuarios
├── Comments/
│   ├── Commands/
│   │   ├── CreateCommentCommandHandlerTests.cs     ← Handler de crear comentario
│   │   └── CreateCommentCommandValidatorTests.cs   ← Validador de comentario
│   └── Queries/
│       ├── GetAllCommentsQueryHandlerTests.cs       ← Handler de listar comentarios
│       └── GetCommentCountQueryHandlerTests.cs      ← Handler de contar comentarios
├── Visits/
│   ├── Commands/
│   │   └── IncrementVisitCommandHandlerTests.cs    ← Handler de incrementar visitas
│   └── Queries/
│       └── GetVisitCountQueryHandlerTests.cs        ← Handler de contar visitas
├── Emails/
│   └── Commands/
│       ├── SendContactEmailCommandHandlerTests.cs   ← Handler de enviar email
│       ├── SendContactEmailCommandValidatorTests.cs ← Validador de email
│       ├── NotifyUserCommandHandlerTests.cs         ← Handler de notificar
│       └── NotifyUserCommandValidatorTests.cs       ← Validador de notificación
└── Ia/
    └── Commands/
        ├── AskIaQuestionCommandHandlerTests.cs      ← Handler de IA
        └── AskIaQuestionCommandValidatorTests.cs    ← Validador de IA
```

**Total: 18 archivos de test**

---

## 🧰 Stack de testing

| Paquete                      | Versión  | Propósito                                        |
| ---------------------------- | -------- | ------------------------------------------------ |
| `xunit`                      | 2.9.3    | Framework de testing                             |
| `xunit.runner.visualstudio`  | 3.1.4    | Integración con `dotnet test` y Visual Studio    |
| `Moq`                        | 4.20.72  | Mocking de interfaces (repos, servicios)         |
| `FluentAssertions`           | 8.10.0   | Aserciones legibles (`.Should().Be(...)`)        |
| `coverlet.collector`         | 6.0.4    | Cobertura de código                              |

---

## 🧠 ¿Qué se testea y por qué?

La capa Application es el **corazón del negocio**. Contiene:

### Commands (CQRS — escritura)
Cada operación que modifica datos (registrar usuario, crear comentario, etc.) es un **Command** con:
- Un **record** que define los datos de entrada
- Un **Handler** que contiene la lógica
- Un **Validator** (FluentValidation) que valida antes de llegar al Handler

### Queries (CQRS — lectura)
Cada operación de lectura (obtener perfil, contar usuarios, etc.) es un **Query** con:
- Un **record** que define los parámetros de búsqueda
- Un **Handler** que ejecuta la consulta

**Lo que se valida:**

| Tipo de test         | Qué verifica                                                    |
| -------------------- | --------------------------------------------------------------- |
| **Handler Tests**    | La lógica de negocio: ¿crea el usuario?, ¿rechaza email duplicado?, ¿hashea la contraseña? |
| **Validator Tests**  | Las reglas de validación: ¿email válido?, ¿password mínimo 6?, ¿campos obligatorios? |

---

## 🔬 Patrones de testing utilizados

### 1. Arrange / Act / Assert

Todos los tests siguen el patrón AAA:

```csharp
[Fact]
public async Task Handle_WhenEmailDoesNotExist_ShouldRegisterUserSuccessfully()
{
    // Arrange — preparar datos y configurar mocks
    var command = new RegisterUserCommand("GamerPro123", "user@test.com", ...);
    _userRepositoryMock
        .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
        .ReturnsAsync((User?)null);  // no existe → puede registrar

    // Act — ejecutar la operación
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert — verificar resultado
    result.IsError.Should().BeFalse();
    result.Value.Username.Should().Be("GamerPro123");
}
```

### 2. Mocking con Moq

Los repositorios y servicios se mockean para **aislar la lógica de negocio** de la infraestructura:

```csharp
// Mock de un repositorio — no toca Firestore
private readonly Mock<IUserRepository> _userRepositoryMock = new();
private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

// Configurar qué devuelve cuando lo llaman
_userRepositoryMock
    .Setup(r => r.GetByEmailAsync(email, It.IsAny<CancellationToken>()))
    .ReturnsAsync(existingUser);

// Verificar que fue llamado
_userRepositoryMock.Verify(
    r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
    Times.Once);
```

### 3. Theory con datos parametrizados

Los validadores se testean con múltiples inputs inválidos:

```csharp
[Theory]
[InlineData("")]                    // vacío
[InlineData("correo-sin-arroba")]   // sin @
[InlineData("correo@")]             // incompleto
public void Validate_WhenEmailIsInvalid_ShouldHaveError(string invalidEmail)
{
    var command = CreateValidCommand() with { Email = invalidEmail };
    var result = _validator.Validate(command);
    result.IsValid.Should().BeFalse();
}
```

---

## 📋 Resumen de tests por módulo

### 👤 Users (6 tests)

| Test | Qué valida |
|------|-----------|
| `Register_WhenEmailDoesNotExist` | Registro exitoso → retorna id, username, email |
| `Register_WhenEmailAlreadyExists` | Email duplicado → error 409 Conflict |
| `Login_WithCorrectCredentials` | Login válido → retorna JWT token |
| `Login_WithWrongPassword` | Contraseña incorrecta → error 401 |
| `UpdateProfile_ShouldUpdateFields` | Actualización parcial → solo cambia lo enviado |
| `GetProfile_ShouldReturnUser` | Perfil → retorna todos los campos |

### 💬 Comments (4 tests)

| Test | Qué valida |
|------|-----------|
| `CreateComment_WithoutImage` | Comentario sin imagen → imageUrl null |
| `CreateComment_WithValidImage` | Comentario con imagen → guarda y retorna URL |
| `CreateComment_WithInvalidImage` | Imagen no válida → error Validation, no crea comentario |
| `CreateComment_EmptyText` | Texto vacío → error de validación |

### 📊 Visits (2 tests)

| Test | Qué valida |
|------|-----------|
| `IncrementVisit_ShouldIncreaseCount` | Incremento → count aumenta en 1 |
| `GetVisitCount_ShouldReturnCurrentCount` | Consulta → retorna count actual |

### 📧 Emails (4 tests)

| Test | Qué valida |
|------|-----------|
| `SendContactEmail_ShouldCallService` | Envío válido → llama al servicio de email |
| `SendContactEmail_InvalidFields` | Campos vacíos → error de validación |
| `NotifyUser_ShouldCallService` | Notificación → llama al servicio |
| `NotifyUser_InvalidEmail` | Email inválido → error de validación |

### 🤖 IA (2 tests)

| Test | Qué valida |
|------|-----------|
| `AskIa_ShouldReturnAnswer` | Pregunta válida → retorna respuesta |
| `AskIa_EmptyQuery` | Query vacío → error de validación |

---

## 🔍 Ejemplo detallado: test de Handler

```csharp
// RegisterUserCommandHandlerTests.cs

[Fact]
public async Task Handle_WhenEmailAlreadyExists_ShouldReturnConflictError()
{
    // Arrange — el email ya está registrado
    var command = new RegisterUserCommand(
        "GamerPro123", "usuario@example.com", "Juan", "Pérez",
        new DateTime(1990, 5, 15), "Aventura", "MiClaveSegura123");

    var existingUser = User.Register(
        "OtroUsuario", command.Email, "Otro", "Usuario",
        new DateTime(1985, 1, 1), "RPG", "otro-hash");

    _userRepositoryMock
        .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
        .ReturnsAsync(existingUser);  // ← simula que ya existe

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert — debe fallar con Conflict
    result.IsError.Should().BeTrue();
    result.FirstError.Type.Should().Be(ErrorOr.ErrorType.Conflict);
    result.FirstError.Description.Should().Be("El usuario ya existe");

    // Y NUNCA debe intentar crear el usuario
    _userRepositoryMock.Verify(
        r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
        Times.Never);
}
```

---

## ❓ Preguntas frecuentes

**¿Por qué no se usa una base de datos real en estos tests?**
Porque los tests unitarios deben ser **rápidos y aislados**. Si tocaran Firestore, serían lentos, frágiles y dependerían de la red. El mocking permite testear solo la lógica de negocio.

**¿Qué cubren los validators vs los handlers?**
- **Validators**: solo reglas de formato (email válido, campos obligatorios, longitud mínima)
- **Handlers**: lógica de negocio completa (¿el email ya existe?, ¿hashear contraseña?, ¿guardar en repositorio?)

**¿Por qué se usa `Times.Never` en algunos asserts?**
Para verificar que ciertas acciones **no** se ejecutan cuando hay un error. Por ejemplo, si el email ya existe, el handler no debe llamar `AddAsync` — nunca debe intentar crear el usuario.
