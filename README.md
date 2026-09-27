# Rincón Indie — qué es este proyecto

Un blog de videojuegos independientes con comunidad activa: la gente comenta, sube
capturas de pantalla, y puede preguntarle a una IA especializada en indies qué jugar,
en vez de limitarse a leer contenido estático.

Este repo es además el resultado de migrar el backend original (Node.js/Express/Prisma)
a C#/.NET, como ejercicio de arquitectura por capas, CQRS y patrones del ecosistema .NET.

## Alcance

| Aspecto | Detalle |
|---|---|
| Usuarios | Registro, login (JWT), perfil editable |
| Comentarios | Texto + imagen opcional, asociados a un usuario |
| IA | Recomendaciones de indies vía Gemini, acotada al dominio |
| Contador de visitas | Contador global simple (single-row) |
| Email | Formulario de contacto + correo de bienvenida al suscribirse |

## Backend: qué construye este repositorio

Es solo la API REST, sin frontend.

| Capa | Tecnología |
|---|---|
| Runtime / Framework | .NET 10 — ASP.NET Core Minimal APIs |
| Mediador (CQRS) | MediatR |
| Validación | FluentValidation (pipeline behavior) |
| Manejo de errores | ErrorOr (Result pattern, sin excepciones para reglas de negocio) |
| Base de datos | Firebase Firestore |
| Cliente de datos | `Google.Cloud.Firestore` (SDK oficial, sin ORM) |
| Autenticación | JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`) |
| Hashing de password | BCrypt.Net-Next |
| Email | MailKit (SMTP) |
| IA | Google Gemini, vía `HttpClient` tipado |
| Documentación de API | OpenAPI (`Microsoft.AspNetCore.OpenApi`) |
| Rate Limiting | `System.Threading.RateLimiting`, Fixed Window por IP |

### Arquitectura

Clean Architecture con separación estricta de responsabilidades:

```
RinconIndie.Domain/          →  Entidades con estado encapsulado (Visit, User, Comment)
RinconIndie.Application/     →  Commands/Queries (CQRS) + Handlers + Validadores + interfaces
RinconIndie.Infrastructure/  →  Firestore, repositorios concretos, JWT, Email, IA, storage
RinconIndie.Api/             →  Minimal APIs (un IEndpointModule por recurso) + Program.cs
```

Regla de dependencia: `Api → Application → Domain`, `Infrastructure → Application/Domain`.
`Domain` no depende de ninguna otra capa.

Sin ORM ni migraciones: Firestore no tiene esquema fijo, las colecciones (`users`,
`comments`, `visits`) se crean solas al guardar el primer documento. Los repositorios
leen y escriben campos a mano (sin mapeo automático) para no romper el encapsulamiento
de las entidades (`private set`).

Cada recurso (`Visits`, `Users`, `Comments`, `Emails`, `Ia`) vive en su propia carpeta
dentro de `Application`, siguiendo feature folders.

## Modelo de dominio

| Entidad | Qué es |
|---|---|
| User | Se registra, hace login (JWT), tiene perfil editable (nombre, género favorito, fecha de nacimiento). `Id` es un string alfanumérico generado por Firestore. |
| Comment | Texto + imagen opcional, referencia a un User por `UserId` (string) — no es una FK real, se resuelve a mano en el repositorio. |
| Visit | Contador global en un único documento fijo (`"counter"`) dentro de la colección `visits`. |

No hay colecciones para "Email" ni "Ia" — son servicios sin persistencia: Email manda
correos por SMTP sin guardar registro, Ia consulta a Gemini sin guardar historial.

Tampoco hay relaciones reales entre colecciones: a diferencia de SQL, Firestore no valida
que `Comment.UserId` apunte a un User existente, ni impide borrar un User con comentarios.
Esas garantías, si hacen falta, se implementan a mano en los Handlers.

## Reglas de negocio importantes

- **Email único**: se verifica explícitamente en `RegisterUserCommandHandler` (consulta
  previa por email) antes de crear el usuario. A diferencia de SQL, Firestore no tiene un
  índice `UNIQUE` como red de seguridad adicional — esta verificación de aplicación es la
  única garantía.
- **El contador de visitas** vive en un solo documento con ID fijo (`"counter"`); el
  repositorio lo crea la primera vez que se necesita (`GetOrCreateAsync`).
- **Las contraseñas nunca se devuelven**: el hash (`PasswordHash`) es una propiedad de
  `User`, pero ningún DTO de respuesta lo incluye.
- **La IA está acotada por prompt de sistema**: Gemini recibe instrucciones explícitas de
  responder solo sobre videojuegos indie, y la respuesta se sanitiza en el backend (se
  eliminan restos de Markdown) antes de devolverla al cliente.

## El endpoint diferencial

`POST /api/ia/answer` recibe una pregunta libre y devuelve una recomendación generada por
IA, acotada al dominio de videojuegos indie — a diferencia de un blog estático, parte del
contenido de valor se genera dinámicamente según lo que pregunte cada lector.

Es el módulo que más se aleja de un CRUD tradicional: usa `HttpClient` tipado para
consumir una API externa, maneja errores de red/formato con `ErrorOr`, y aplica una capa
de sanitización de salida en Infrastructure.

## Seguridad

- Contraseñas hasheadas con `BCrypt.Net-Next`, nunca se devuelven en ninguna respuesta.
- JWT (`Authorization: Bearer <token>`), claim `userId` en el payload.
- `Visit` y `Email` son de acceso público; `User`, `Comment` e `Ia` requieren autenticación.
- Cada usuario solo puede ver/editar su propio perfil — el `userId` sale del token, no de
  un parámetro editable por el cliente.
- Secretos (JWT secret, credenciales de email, API key de Gemini) gestionados con
  `dotnet user-secrets` en desarrollo, nunca en texto plano en `appsettings.json` ni en
  el repositorio.
- Rate Limiting (Fixed Window por IP):
  - Auth (register/login): 5 req / 5 min
  - IA: 10 req / 1 min
  - Email: 5 req / 5 min
  - Comments: 10 req / 1 min
  - Global: 100 req / 1 min

## Proyectos de test y utilidades

| Proyecto | Propósito | Documentación |
|---|---|---|
| `RinconIndie.Api.IntegrationTests` | Smoke, Acceptance y tests de integración del API | [TESTING_API_INTEGRACION.md](RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md) · [ACCEPTANCE_TESTS.md](RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md) |
| `RinconIndie.Application.Tests` | Tests unitarios de Application (handlers, validadores) | [TESTING_APPLICATION.md](RinconIndie.Application.Tests/TESTING_APPLICATION.md) |
| `RinconIndie.Infrastructure.Tests` | Tests unitarios de Infrastructure (servicios externos) | [TESTING_INFRASTRUCTURE.md](RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md) |
| `RinconIndie.Scripts` | Scripts de consola: seed, limpieza, JWT secret, visitas | [SCRIPTS.md](RinconIndie.Scripts/SCRIPTS.md) |

## Estructura completa del repositorio

```
RinconIndie.slnx                         →  Solution file (unificado)
RinconIndie.Domain/                      →  Entidades (Visit, User, Comment)
RinconIndie.Application/                 →  Commands/Queries + Handlers + Validators + Interfaces
RinconIndie.Infrastructure/              →  Firestore, JWT, Email, IA, Storage, BCrypt
RinconIndie.Api/                         →  Minimal APIs + Program.cs + OpenAPI
RinconIndie.Api.IntegrationTests/        →  Tests (Smoke, Acceptance, integración)
RinconIndie.Application.Tests/           →  Tests unitarios de Application
RinconIndie.Infrastructure.Tests/        →  Tests unitarios de Infrastructure
RinconIndie.BddTests/                    →  Escenarios Gherkin (Reqnroll)
RinconIndie.PerformanceTests/            →  Pruebas de carga (NBomber)
RinconIndie.Scripts/                     →  Scripts de consola (seed, clear, etc.)
TESTING.md                               →  Mapa de todos los niveles de prueba
```

## Documentación del proyecto

| Documento | Ubicación | Contenido |
|---|---|---|
| Índice de pruebas | `TESTING.md` | Mapa de todos los niveles de prueba: qué valida cada uno, comandos y links |
| Despliegue | `DEPLOY_DOCKER.md` | Despliegue en VM Linux con Docker (secrets horneados, HTTPS, operación) |
| Túnel Cloudflare | `DEPLOY_TUNNEL_CLOUDFLARE.md` | Cómo está expuesta la API hoy (quick tunnel) y su rotación de URL |
| API | `RinconIndie.Api/README.md` | Endpoints, cómo correr el proyecto, códigos de error |
| Scripts | `RinconIndie.Scripts/SCRIPTS.md` | Cómo ejecutar seed, clear, JWT, visitas |
| Tests Application | `RinconIndie.Application.Tests/TESTING_APPLICATION.md` | Unit tests de Application |
| Tests Infrastructure | `RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md` | Unit tests de Infrastructure (Gemini, anti prompt injection) |
| Tests API | `RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md` | Integración + Smoke Tests |
| Tests Acceptance | `RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md` | Historias de usuario automatizadas |
| Tests BDD | [TESTING.md · BDD](TESTING.md#bdd--reqnroll-gherkin-en-español) | Escenarios Gherkin (Reqnroll) en `RinconIndie.BddTests/`, reporte HTML |
| Tests Performance | [TESTING.md · Performance](TESTING.md#performance--nbomber) | Pruebas de carga NBomber en `RinconIndie.PerformanceTests/` (50 RPS, P95/P99, SLA) |
| Pruebas Exploratorias | `TESTING_EXPLORATORIO.md` | Bitácora SBTM: charters, hallazgos, acciones correctivas |
| Desviaciones | `DESVIACIONES_ESTANDAR.md` | Justificación técnica de desviaciones del estándar de entrega |
| Despliegue Docker | `DEPLOY_DOCKER.md` | Guía de despliegue en VM Linux con Docker |
| Túnel Cloudflare | `DEPLOY_TUNNEL_CLOUDFLARE.md` | Exposición actual de la API (quick tunnel, URL efímera) |
