# 🎮 Rincón Indie — ¿Qué es este proyecto?

---

## 💡 La idea

Un blog centrado en **videojuegos independientes**, con una comunidad que comenta, sube imágenes, y puede pedirle recomendaciones a una IA especializada solo en videojuegos indie — en vez de ser un blog estático de solo lectura.

> 🕹️ _"Un rincón para celebrar lo creativo, lo diferente y lo hecho con pasión — con una comunidad que participa, no solo lee."_

**Ejemplo real del proyecto:** un usuario registrado comenta sobre un juego, opcionalmente adjunta una captura de pantalla, y si tiene dudas sobre qué jugar puede preguntarle directamente a la IA integrada ("¿qué juegos indie recomiendas este mes?"), que responde enfocada exclusivamente en ese nicho.

Este repositorio es además el resultado de **migrar el backend original (Node.js/Express/Prisma) a C#/.NET**, como ejercicio de aprendizaje de arquitectura por capas, CQRS y patrones modernos del ecosistema .NET.

---

## 🎯 Alcance

| Aspecto                | Detalle                                                             |
| ---------------------- | ------------------------------------------------------------------- |
| 👤 Usuarios            | Registro, login (JWT), perfil editable                              |
| 💬 Comentarios         | Texto + imagen opcional, asociados a un usuario                     |
| 🤖 IA                  | Recomendaciones de videojuegos indie vía Gemini, acotada al dominio |
| 📊 Contador de visitas | Contador global simple (single-row counter)                         |
| 📧 Email               | Formulario de contacto + correo de bienvenida al suscribirse        |

---

## 🏗️ Backend: qué construye este repositorio

Este repo es **solo el backend** (API REST). No incluye frontend.

**📦 Stack**

| Capa                | Tecnología                                                       |
| ------------------- | ---------------------------------------------------------------- |
| Runtime / Framework | .NET 10 — ASP.NET Core Minimal APIs                              |
| Mediador (CQRS)     | MediatR                                                          |
| Validación          | FluentValidation (pipeline behavior)                             |
| Manejo de errores   | ErrorOr (Result pattern, sin excepciones para reglas de negocio) |
| Base de datos       | Firebase Firestore (NoSQL, documentos)                           |
| Cliente de datos    | `Google.Cloud.Firestore` (SDK oficial, sin ORM)                  |
| Autenticación       | JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`)            |
| Hashing de password | BCrypt.Net-Next                                                  |
| Email               | MailKit (SMTP)                                                   |
| IA                  | Google Gemini (API REST vía `HttpClient` tipado)                 |
| API Documentation   | OpenAPI (`Microsoft.AspNetCore.OpenApi`)                         |
| Rate Limiting       | `System.Threading.RateLimiting` (Fixed Window, por IP)           |

**🗂️ Arquitectura**

Arquitectura por capas (estilo Clean Architecture), con separación estricta de responsabilidades:

```
RinconIndie.Domain/          →  Entidades con estado encapsulado (Visit, User, Comment)
RinconIndie.Application/     →  Commands/Queries (CQRS) + Handlers + Validadores + interfaces
RinconIndie.Infrastructure/  →  Firestore, repositorios concretos, JWT, Email, IA, almacenamiento de archivos
RinconIndie.Api/             →  Minimal APIs (un IEndpointModule por recurso) + Program.cs
```

📎 Regla de dependencia: `Api → Application → Domain`, `Infrastructure → Application/Domain`. `Domain` no depende de ninguna otra capa.
📎 Sin ORM ni migraciones: Firestore no tiene esquema fijo — las colecciones (`users`, `comments`, `visits`) se crean solas al guardar el primer documento. Los repositorios leen/escriben campos manualmente (sin mapeo automático por atributos), para no romper el encapsulamiento de las entidades (`private set`).
📎 Cada recurso (`Visits`, `Users`, `Comments`, `Emails`, `Ia`) vive en su propia carpeta dentro de `Application`, siguiendo el patrón _feature folders_.

---

## 🧩 Modelo de dominio

Las piezas del sistema y cómo se conectan entre sí:

| Entidad        | ¿Qué es?                                                                                                                                                    |
| -------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 👤 **User**    | Se registra, hace login (JWT), tiene perfil editable (nombre, género favorito, fecha de nacimiento). `Id` es un string alfanumérico generado por Firestore. |
| 💬 **Comment** | Texto + imagen opcional, referencia a un `User` por `UserId` (string) — no es una FK real, se resuelve a mano en el repositorio.                            |
| 📊 **Visit**   | Contador global, guardado en un único documento fijo (`"counter"`) dentro de la colección `visits`.                                                         |

> ⚠️ **No existen colecciones separadas para "Email" ni "Ia"** — son servicios sin persistencia propia: Email envía correos vía SMTP sin guardar registro, e Ia consulta a Gemini sin guardar historial de preguntas.

> ⚠️ **Sin relaciones reales entre colecciones**: a diferencia de SQL, Firestore no valida que `Comment.UserId` apunte a un `User` existente, ni impide borrar un `User` que tenga comentarios. Esas garantías, si se necesitan, se implementan a mano en los Handlers.

---

## 🔒 Reglas de negocio importantes

- **Email único** — verificado explícitamente en `RegisterUserCommandHandler` (consulta previa por email) antes de crear el usuario. A diferencia de la versión SQL, Firestore **no tiene un índice `UNIQUE` como red de seguridad adicional** — esta verificación de aplicación es la única garantía.
- **El contador de visitas es un solo documento** — siempre el mismo ID fijo (`"counter"`) dentro de la colección `visits`; el repositorio lo crea la primera vez que se necesita (`GetOrCreateAsync`).
- **Las contraseñas nunca se devuelven** — el hash (`PasswordHash`) es una propiedad de la entidad `User`, pero ningún DTO de respuesta (`RegisterUserResult`, `UserProfileResult`, etc.) lo incluye.
- **La IA está acotada por prompt de sistema** — Gemini recibe instrucciones explícitas de responder únicamente sobre videojuegos indie, y la respuesta se sanitiza en el backend (se eliminan restos de Markdown) antes de devolverla al cliente.

---

## ⭐ El endpoint diferencial

| Método | Endpoint         |
| ------ | ---------------- |
| POST   | `/api/ia/answer` |

Recibe una pregunta libre del usuario y devuelve una recomendación generada por IA, acotada exclusivamente al dominio de videojuegos indie — a diferencia de un blog estático, el contenido de valor no está todo pre-escrito, parte también se genera dinámicamente según lo que pregunte cada lector.

> 🏆 Es el módulo que más se aleja de un CRUD tradicional: usa `HttpClient` tipado para consumir una API externa, maneja errores de red/formato con `ErrorOr`, y aplica una capa de sanitización de salida en Infrastructure.

---

## 🛡️ Seguridad

- 🔑 Contraseñas hasheadas con `BCrypt.Net-Next`, nunca se devuelven en ninguna respuesta.
- 🪪 Autenticación con JWT (`Authorization: Bearer <token>`), claim `userId` en el payload.
- 📖 `Visit`, `Email` (envío/notificación) son de acceso público; `User` (perfil/count), `Comment` e `Ia` requieren autenticación.
- 👤 Cada usuario solo puede ver/editar su propio perfil (el `userId` sale del token, no de un parámetro editable por el cliente).
- 🔐 Secretos (JWT secret, credenciales de email, API key de Gemini) gestionados con `dotnet user-secrets` en desarrollo — nunca en texto plano en `appsettings.json` ni en el repositorio.
- ⏱️ **Rate Limiting** implementado con Fixed Window por IP:
  - Auth (register/login): 5 req / 5 min
  - IA: 10 req / 1 min
  - Email: 5 req / 5 min
  - Comments: 10 req / 1 min
  - Global: 100 req / 1 min

---

## 🧪 Proyectos de test y utilidades

El repositorio incluye proyectos adicionales para testing y mantenimiento:

| Proyecto                            | Propósito                                                        | Documentación |
| ----------------------------------- | ---------------------------------------------------------------- | ------------- |
| `RinconIndie.Api.IntegrationTests`  | Smoke, Acceptance y tests de integración del API                 | [TESTING_API_INTEGRACION.md](RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md) · [ACCEPTANCE_TESTS.md](RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md) |
| `RinconIndie.Application.Tests`     | Tests unitarios de la capa Application (handlers, validadores)  | [TESTING_APPLICATION.md](RinconIndie.Application.Tests/TESTING_APPLICATION.md) |
| `RinconIndie.Infrastructure.Tests`  | Tests unitarios de la capa Infrastructure (servicios externos)  | [TESTING_INFRASTRUCTURE.md](RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md) |
| `RinconIndie.Scripts`               | Scripts de consola: seed de datos, limpieza, JWT secret, visitas| [SCRIPTS.md](RinconIndie.Scripts/SCRIPTS.md) |

---

## 📂 Estructura completa del repositorio

```
RinconIndie.slnx                         →  Solution file (unificado)
RinconIndie.Domain/                      →  Entidades (Visit, User, Comment)
RinconIndie.Application/                 →  Commands/Queries + Handlers + Validators + Interfaces
RinconIndie.Infrastructure/              →  Firestore, JWT, Email, IA, Storage, BCrypt
RinconIndie.Api/                         →  Minimal APIs + Program.cs + OpenAPI
RinconIndie.Api.IntegrationTests/        →  Tests (Smoke, Acceptance, integración)
RinconIndie.Application.Tests/           →  Tests unitarios de Application
RinconIndie.Infrastructure.Tests/        →  Tests unitarios de Infrastructure
RinconIndie.Scripts/                     →  Scripts de consola (seed, clear, etc.)
```

## 📚 Documentación del proyecto

| Documento | Ubicación | Contenido |
| --------- | --------- | ---------- |
| **API** | `RinconIndie.Api/README.md` | Documentación de todos los endpoints, cómo correr el proyecto, códigos de error |
| **Scripts** | `RinconIndie.Scripts/SCRIPTS.md` | Cómo ejecutar los scripts de consola (seed, clear, JWT, visitas) |
| **Tests Application** | `RinconIndie.Application.Tests/TESTING_APPLICATION.md` | Unit tests de la capa Application (handlers, validadores) |
| **Tests Infrastructure** | `RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md` | Unit tests de la capa Infrastructure (servicio Gemini, anti prompt injection) |
| **Tests API** | `RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md` | Tests de integración + Smoke Tests del API |
| **Tests Acceptance** | `RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md` | Historias de usuario automatizadas (criterios + código) |
| **Tests BDD** | `RinconIndie.BddTests/` | Escenarios Gherkin (Reqnroll) de las 6 historias de usuario; reporte HTML con el formatter nativo |
| **Tests Performance** | `RinconIndie.PerformanceTests/` | Pruebas de carga NBomber (50 RPS, P95/P99, SLA); reporte HTML en `reports/` |
| **Pruebas Exploratorias** | `TESTING_EXPLORATORIO.md` | Bitácora SBTM: charters, hallazgos clasificados y acciones correctivas |
| **Desviaciones** | `DESVIACIONES_ESTANDAR.md` | Justificación técnica de las desviaciones respecto al estándar de entrega |