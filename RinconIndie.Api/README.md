# 📚 Documentación de la API — Rincón Indie (C# / .NET)

Puerto: `5238` (HTTP) / `7142` (HTTPS)
Base URL: `http://localhost:5238`

Todas las rutas están bajo el prefijo `/api`.

---

## 🧭 Descripción del proyecto

API REST de un blog de videojuegos indie, migrada desde Node.js/Express a **C# / .NET 10**, siguiendo arquitectura por capas (**Domain → Application → Infrastructure → Api**) con **CQRS (MediatR)**, **ErrorOr** para el manejo de errores, **FluentValidation**, **Firebase Firestore** (NoSQL), autenticación **JWT**, **Rate Limiting** y documentación **OpenAPI**.

---

## ⚙️ Cómo correr el proyecto

```bash
dotnet restore
dotnet watch run --project RinconIndie.Api --launch-profile https
```

📎 El servidor corre en `http://localhost:5238` (o el valor configurado en `launchSettings.json`).
📎 No hay migraciones que correr — Firestore crea las colecciones (`visits`, `users`, `comments`) automáticamente al guardar el primer documento en cada una.
📎 Documentación OpenAPI disponible en `http://localhost:5238/openapi/v1.json` (solo en desarrollo).

### 🔑 Configuración de desarrollo (`appsettings.Development.json`)

> ⚠️ **Este archivo NO viene en el repositorio** (está en `.gitignore` porque contiene secretos) — **hay que crearlo a mano** la primera vez que se clona el proyecto. Ambos perfiles de `launchSettings.json` arrancan con `ASPNETCORE_ENVIRONMENT=Development`, así que .NET lo carga automáticamente en local (y `appsettings.json` sirve como plantilla con los campos vacíos).

Crea `RinconIndie.Api/appsettings.Development.json` usando la estructura de `RinconIndie.Api/appsettings.json`

📎 Valores requeridos: `Firebase:ProjectId`, `Jwt:Secret`, `Email:User`, `Email:Password` y `Gemini:ApiKey` — el resto puede quedar como en la plantilla.
📎 Además del JSON, se necesita el archivo de credenciales `firebase-credentials.json` (Service Account de Firebase) en la raíz de `RinconIndie.Api` — también está gitignoreado.
📎 `Cors:AllowedOrigins` vacío = permite cualquier origen (solo para desarrollo).

---

## ⚠️ Diferencias importantes frente a la versión Node/Express original

> ⚠️ **Formato de errores**: a diferencia de la API de Node (que devolvía `{ "message": "..." }`), esta API usa el estándar **RFC 9457 Problem Details** de ASP.NET Core. Un error luce así:
> ```json
> {
>   "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
>   "title": "El usuario ya existe",
>   "status": 409,
>   "traceId": "00-abc123...-01"
> }
> ```
> El mensaje descriptivo va en el campo `title`, no en `message`.

> ⚠️ **Naming**: los cuerpos JSON usan `camelCase` (igual que en la versión Node), gracias a la configuración por defecto de System.Text.Json en ASP.NET Core.

> ⚠️ **Autenticación**: el header sigue siendo `Authorization: Bearer <token>`, pero el claim interno del JWT se llama `userId` (mismo nombre que usabas en tu payload de `jsonwebtoken`).

> ⚠️ **IDs**: la base de datos es **Firestore** (no SQL), así que todos los `id` (de `User` y `Comment`) son **strings alfanuméricos generados por Firestore** (ej: `"kyGl9mngeyse9Sy7h79N"`), no números autoincrementales. `Visit` no tiene `id` — es un contador de documento único interno, no expuesto en la respuesta.

> ⚠️ **Rate Limiting**: está implementado con Fixed Window por IP. Si recibes un `429 Too Many Requests`, espera un momento antes de reintentar.

---

## 📋 Códigos de error comunes

| Código | Significado                                                            |
| ------ | ----------------------------------------------------------------------- |
| `400`  | Validación fallida (FluentValidation) — `Problem Details` con `title`   |
| `401`  | Falta el token, es inválido/expiró, o credenciales incorrectas          |
| `403`  | Token válido, pero no tienes permiso para esta acción                   |
| `404`  | El recurso no existe                                                     |
| `409`  | Conflicto (ej. email/usuario ya existe)                                  |
| `429`  | Rate Limiting — exceso de solicitudes (Fixed Window por IP)              |
| `500`  | Error interno del servidor                                               |

---

## 📁 Ruta de Salud (`/health`)

### ❤️ Health check

| Método | Endpoint  |
| ------ | --------- |
| GET    | `/health` |

**📥 Response** `200 OK`

```json
{
  "status": "Healthy",
  "database": "Responsive",
  "totalUsers": 15200
}
```

📎 Comprueba que la API arrancó **y** que la capa de datos realmente responde: ejecuta una consulta real a través del repositorio de usuarios (en producción, contra Firestore).
⚠️ `503 Service Unavailable` si la capa de datos no responde.

---

## 📁 Rutas de Autenticación / Usuario (`/api/user`)

### 📝 Registrar nuevo usuario

| Método | Endpoint              |
| ------ | --------------------- |
| POST   | `/api/user/register`  |

**📥 Ejemplo de Request**

```json
{
  "username": "GamerPro123",
  "email": "usuario@example.com",
  "firstName": "Juan",
  "lastName": "Pérez",
  "birthDate": "1990-05-15",
  "favoriteGenre": "Aventura",
  "password": "MiClaveSegura123"
}
```

**📥 Response** `201 Created`

```json
{
  "user": {
    "id": "kyGl9mngeyse9Sy7h79N",
    "username": "GamerPro123",
    "email": "usuario@example.com"
  }
}
```

📎 Validado con FluentValidation: `username`, `firstName`, `lastName`, `favoriteGenre` obligatorios; `email` debe ser válido; `password` mínimo 6 caracteres.
📎 Rate Limiting: 5 requests por 5 minutos por IP.
⚠️ `400` (Problem Details) si algún campo no pasa la validación. `409` ("El usuario ya existe") si el email ya está registrado.

---

### 🔑 Iniciar sesión

| Método | Endpoint          |
| ------ | ----------------- |
| POST   | `/api/user/login` |

**📥 Ejemplo de Request**

```json
{
  "email": "usuario@example.com",
  "password": "MiClaveSegura123"
}
```

**📥 Response** `200 OK`

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "kyGl9mngeyse9Sy7h79N",
    "username": "GamerPro123",
    "email": "usuario@example.com"
  }
}
```

📎 Rate Limiting: 5 requests por 5 minutos por IP.
⚠️ `404` ("Usuario no encontrado") si el email no existe. `401` ("Credenciales inválidas") si la contraseña no coincide.

---

### 👤 Obtener perfil de usuario

| Método | Endpoint             |
| ------ | -------------------- |
| GET    | `/api/user/profile`  |

🔐 Requiere autenticación

**📥 Response** `200 OK`

```json
{
  "profile": {
    "id": "kyGl9mngeyse9Sy7h79N",
    "username": "adrian_dev",
    "email": "adrian@example.com",
    "firstName": "Adrián",
    "lastName": "Gómez",
    "birthDate": "1990-05-12T00:00:00",
    "favoriteGenre": "Sci-Fi"
  }
}
```

⚠️ `404` ("Perfil no encontrado") si el `userId` del token no existe (caso extremo, no debería pasar en uso normal).

---

### ✏️ Actualizar perfil de usuario

| Método | Endpoint             |
| ------ | -------------------- |
| PUT    | `/api/user/profile`  |

🔐 Requiere autenticación

**📥 Ejemplo de Request** (todos los campos son opcionales; solo se actualizan los enviados)

```json
{
  "username": "adrian_dev",
  "firstName": "Adrián",
  "lastName": "Gómez",
  "birthDate": "1990-05-12",
  "favoriteGenre": "Thriller"
}
```

**📥 Response** `200 OK`

```json
{
  "user": {
    "id": "kyGl9mngeyse9Sy7h79N",
    "username": "adrian_dev",
    "email": "adrian@example.com",
    "firstName": "Adrián",
    "lastName": "Gómez",
    "birthDate": "1990-05-12T00:00:00",
    "favoriteGenre": "Thriller"
  }
}
```

---

### 👥 Obtener cantidad total de usuarios

| Método | Endpoint          |
| ------ | ----------------- |
| GET    | `/api/user/count` |

🔐 Requiere autenticación

**📥 Response** `200 OK`

```json
{
  "success": true,
  "totalUsers": 15200
}
```

---

## 📁 Rutas de Comentarios (`/api/comment`)

### 📝 Crear nuevo comentario

| Método | Endpoint            |
| ------ | ------------------- |
| POST   | `/api/comment/post` |

🔐 Requiere autenticación
📎 Body en `multipart/form-data` (no JSON)
📎 Campo `image` opcional (tipo File, JPG/JPEG/PNG, máximo 10MB)

**📥 Ejemplo de Request** (form-data)

| Campo   | Tipo | Valor                      |
| ------- | ---- | -------------------------- |
| `text`  | Text | `"Este es mi comentario"`  |
| `image` | File | `imagen.jpg` (opcional)    |

**📥 Response** `201 Created`

```json
{
  "success": true,
  "comment": {
    "id": "7oiRzXu4fXLZlJffDauJ",
    "text": "Este es mi comentario",
    "imageUrl": "/uploads/1789019803809-imagen.jpg",
    "createdAt": "2026-09-10T05:56:43.812341Z",
    "userId": "kyGl9mngeyse9Sy7h79N",
    "user": {
      "id": "kyGl9mngeyse9Sy7h79N",
      "email": "usuario@example.com",
      "username": "GamerPro"
    }
  }
}
```

⚠️ `400` si `text` está vacío, o si `image` no es JPG/JPEG/PNG o supera los 10MB.

---

### 📚 Obtener todos los comentarios

| Método | Endpoint               |
| ------ | ---------------------- |
| GET    | `/api/comment/getAll`  |

🔐 Requiere autenticación

**📥 Response** `200 OK`

```json
{
  "success": true,
  "comments": [
    {
      "id": "7oiRzXu4fXLZlJffDauJ",
      "text": "Este es mi comentario",
      "imageUrl": "/uploads/1789019803809-imagen.jpg",
      "createdAt": "2026-09-10T05:56:43.812341Z",
      "userId": "kyGl9mngeyse9Sy7h79N",
      "user": {
        "id": "kyGl9mngeyse9Sy7h79N",
        "email": "usuario@example.com",
        "username": "GamerPro"
      }
    }
  ]
}
```

📎 Ordenado por `createdAt` descendente (más recientes primero).
📎 Rate Limiting: 10 requests por 1 minuto por IP.

---

### 🧮 Obtener cantidad total de comentarios

| Método | Endpoint              |
| ------ | --------------------- |
| GET    | `/api/comment/count`  |

🔐 Requiere autenticación

**📥 Response** `200 OK`

```json
{
  "success": true,
  "totalComments": 42
}
```

---

## 📁 Rutas de Contador de Visitas (`/api/visit`)

### 🔄 Incrementar visitas

| Método | Endpoint               |
| ------ | ---------------------- |
| GET    | `/api/visit/increment` |

**📥 Response** `200 OK`

```json
{
  "visits": 42
}
```

📎 Es un contador global único (documento fijo `counter` dentro de la colección `visits`), no una fila autoincremental.

---

### 📊 Obtener número de visitas

| Método | Endpoint           |
| ------ | ------------------ |
| GET    | `/api/visit/count` |

**📥 Response** `200 OK`

```json
{
  "visits": 42
}
```

---

## 📁 Rutas de Email (`/api/email`)

### ✉️ Enviar mensaje de contacto

| Método | Endpoint          |
| ------ | ----------------- |
| POST   | `/api/email/send` |

**📥 Ejemplo de Request**

```json
{
  "name": "Juan Pérez",
  "email": "juan@example.com",
  "subject": "Consulta sobre colaboraciones",
  "message": "Hola, estoy interesado en colaborar con ustedes..."
}
```

**📥 Response** `200 OK`

```json
{
  "message": "Correo enviado con éxito"
}
```

📎 Enviado vía MailKit (SMTP de Gmail), reemplazo directo de Nodemailer.
📎 Rate Limiting: 5 requests por 5 minutos por IP.
⚠️ `400` (Problem Details) si falta algún campo obligatorio. `500` si falla la conexión SMTP.

---

### 📬 Notificar al usuario por correo

| Método | Endpoint            |
| ------ | ------------------- |
| POST   | `/api/email/notify` |

**📥 Ejemplo de Request**

```json
{
  "email": "usuario@example.com"
}
```

**📥 Response** `200 OK`

```json
{
  "message": "Correo enviado correctamente"
}
```

📎 Rate Limiting: 5 requests por 5 minutos por IP.

---

## 📁 Rutas de Inteligencia Artificial (`/api/ia`)

### 🤖 Respuesta IA

| Método | Endpoint         |
| ------ | ---------------- |
| POST   | `/api/ia/answer` |

🔐 Requiere autenticación

**📥 Ejemplo de Request**

```json
{
  "query": "¿Qué juegos indie recomiendas para este mes?"
}
```

**📥 Response** `200 OK`

```json
{
  "success": true,
  "result": "Para este mes, te recomiendo Hades, un roguelike de acción con una narrativa brillante..."
}
```

📎 Consume la API REST de Gemini vía `HttpClient` tipado. El modelo se toma **únicamente** de `Gemini:Model` en `appsettings.json` (actualmente `gemini-3.5-flash-lite`, el sucesor económico de `gemini-2.5-flash-lite`) — no hay ningún modelo hardcodeado en el código: cambiar esa línea cambia el modelo que se usa.
📎 La respuesta se sanitiza en el backend (se eliminan asteriscos/Markdown), sin depender únicamente del prompt.
📎 Rate Limiting: 10 requests por 1 minuto por IP.
⚠️ `400` si `query` está vacío. `500` ("Error al procesar la pregunta con la IA.") si Gemini no responde o devuelve un formato inesperado.

---

## 📁 Proyectos adicionales

### 🧪 Tests

| Proyecto                            | Propósito                                                        |
| ----------------------------------- | ---------------------------------------------------------------- |
| `RinconIndie.Api.IntegrationTests`  | Tests de integración del API (endpoints completos)               |
| `RinconIndie.Application.Tests`     | Tests unitarios de la capa Application (handlers, validadores)  |
| `RinconIndie.Infrastructure.Tests`  | Tests unitarios de la capa Infrastructure (servicios externos)  |

### 🔧 Scripts

| Proyecto              | Propósito                                           |
| --------------------- | --------------------------------------------------- |
| `RinconIndie.Scripts` | Seed de datos, limpieza de DB, JWT secret, visitas  |

---

## 🏗️ Arquitectura de referencia

```
RinconIndie.Domain/          → Entidades (Visit, User, Comment)
RinconIndie.Application/     → CQRS (Commands/Queries + Handlers), FluentValidation, ErrorOr
RinconIndie.Infrastructure/  → Firestore, MailKit, Gemini HttpClient, BCrypt, JWT, FileStorage
RinconIndie.Api/             → Minimal APIs (IEndpointModule por recurso), Program.cs, OpenAPI
```

📎 Regla de dependencia: `Api → Application → Domain`, y `Infrastructure → Application/Domain`. `Domain` no depende de nada.