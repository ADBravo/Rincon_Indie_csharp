<div align="center">

# 🎮 Rincón Indie

**Un blog de videojuegos indie con comunidad y una IA que te dice qué jugar.**

*[ 🌐 Ver el sitio en vivo → https://rincon-indie-webapp.netlify.app ]*

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Backend_&_Frontend-239120?logo=csharp&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)
![Firestore](https://img.shields.io/badge/DB-Firebase_Firestore-FFCA28?logo=firebase&logoColor=black)
![Gemini](https://img.shields.io/badge/AI-Google_Gemini-8E75B2?logo=googlebard&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-black?logo=jsonwebtokens&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)
![Netlify](https://img.shields.io/badge/Deploy-Netlify-00C7B7?logo=netlify&logoColor=white)

</div>

---

> 🕹️ _"Un rincón para celebrar lo creativo, lo diferente y lo hecho con pasión — con una comunidad que participa, no solo lee."_

---

## 💡 ¿Qué es Rincón Indie?

Es un **blog centrado en videojuegos independientes**, pero pensado para que la comunidad participe: los usuarios registrados comentan, suben capturas de sus juegos y pueden pedirle recomendaciones a una **IA especializada exclusivamente en videojuegos indie**.

**Ejemplo real de uso:** un usuario inicia sesión, comenta sobre un juego adjuntando una captura de pantalla, y si no sabe qué jugar le pregunta a la IA integrada — _"¿qué juegos indie recomiendas este mes?"_ — que responde enfocada solo en ese nicho.

El proyecto es además un **ejercicio de migración completa**: tanto el backend (Node.js/Express/Prisma) como el frontend (React + Vite) fueron reescritos desde cero a **C#/.NET**, como práctica de arquitectura por capas, CQRS y el ecosistema moderno de .NET.

---

## ✨ Funcionalidades

| | Funcionalidad | Detalle |
|:-:|---|---|
| 🏠 | **Inicio** | Hero, juegos destacados, categorías, publicaciones recientes y contador de visitas real |
| 📝 | **Contenido** | Reviews, noticias y guías con buscador y filtro por dificultad |
| 👤 | **Cuentas** | Registro, login (JWT), perfil editable (nombre, género favorito, fecha de nacimiento) |
| 💬 | **Comunidad** | Comentarios con imagen opcional (JPG/PNG, máx. 10 MB) |
| 🤖 | **IA Gaming** | Chat con una IA acotada por diseño al universo indie |
| ✉️ | **Contacto** | Formulario de contacto por correo + newsletter con correo de bienvenida |
| 📊 | **Visitas** | Contador global de visitas persistido en la base de datos |

---

## 🖥️ Las dos partes del proyecto

```
Rincón Indie
├── 🧠 Backend  →  API REST en ASP.NET Core (.NET 10)
└── 🎨 Frontend →  SPA en Blazor WebAssembly (.NET 10)
```

| | 🧠 Backend | 🎨 Frontend |
|---|---|---|
| **Qué es** | API REST con arquitectura por capas y CQRS | SPA interactiva que corre en el navegador |
| **Framework** | ASP.NET Core — Minimal APIs | Blazor WebAssembly (standalone) |
| **Base de datos** | Firebase Firestore (NoSQL) | — (consume la API) |
| **Auth** | JWT + BCrypt | Token en `localStorage`, `[Authorize]` en rutas |
| **Despliegue** | Docker (multi-stage) en VM Linux | Netlify + GitHub Actions (CI/CD) |
| **Origen** | Migrado de Node.js + Express + Prisma | Migrado de React + Vite |

> 🧩 **Un solo lenguaje:** no hay una línea de JavaScript escrita para este proyecto. La lógica es C# en ambos lados y el diseño es HTML + Tailwind CSS.

---

## 🏗️ Arquitectura

El backend sigue **Clean Architecture** con separación estricta de responsabilidades y **CQRS** vía MediatR:

```
                    ┌───────────────────────────┐
                    │        NAVEGADOR          │
                    │   Blazor WASM (C#→WASM)   │
                    └─────────────┬─────────────┘
                                  │  HTTPS + JWT
                                  ▼
┌─────────────────────────────────────────────────────────────┐
│                     API REST (.NET 10)                      │
│                                                             │
│   ┌──────────┐      ┌──────────────┐      ┌─────────────┐   │
│   │   Api    │─────▶│ Application  │─────▶│   Domain    │   │
│   │ Minimal  │      │ CQRS + MediatR      │ User·Comment│   │
│   │ APIs     │      │ + FluentValid. │    │  ·Visit     │   │
│   └──────────┘      └──────────────┘      └─────────────┘   │
│        │                     ▲                              │
│        ▼                     │                              │
│   ┌───────────────────────────────┐                         │
│   │        Infrastructure         │                         │
│   │ Firestore · JWT · Email · IA  │                         │
│   └───────────────────────────────┘                         │
└───────┬─────────────────┬────────────────┬──────────────────┘
        ▼                 ▼                ▼
   Firebase           Gemini API        SMTP (Gmail)
   Firestore          (recomendaciones)  (contacto/newsletter)
```

**Regla de dependencias:** `Api → Application → Domain` · `Infrastructure → Application/Domain`. La capa `Domain` no depende de nada.

**Detalles clave:**

- **ErrorOr** (Result pattern): las reglas de negocio fallan con resultados, no con excepciones.
- **FluentValidation** en el pipeline: los commands/queries se validan antes de llegar al handler.
- **Errores estandarizados** con *Problem Details* (RFC 9457).
- **Rate Limiting** por IP en todos los endpoints sensibles (auth, IA, email, comentarios).
- **Feature folders**: cada recurso (`Users`, `Comments`, `Visits`, `Emails`, `Ia`) vive en su propio módulo.

---

## 🤖 El toque diferencial: IA acotada al nicho

| Método | Endpoint |
|:------:|----------|
| POST | `/api/ia/answer` |

El módulo que más se aleja de un CRUD tradicional: consume la **API de Google Gemini** vía `HttpClient` tipado, con un prompt de sistema que restringe las respuestas **exclusivamente a videojuegos indie**. La salida se **sanitiza en el backend** (se eliminan restos de Markdown) y se incluyen defensas contra *prompt injection*, cubiertas por tests.

> A diferencia de un blog estático, parte del contenido de valor **se genera en el momento**, según lo que pregunte cada lector.

---

## 🛡️ Seguridad

- 🔑 Contraseñas hasheadas con **BCrypt** — jamás se devuelven en ninguna respuesta.
- 🪪 **JWT** con claim `userId`: cada usuario solo puede ver/editar su propio perfil (el id sale del token, nunca de un parámetro del cliente).
- 🔐 Secretos (JWT, Gemini, email, credenciales Firebase) fuera del repositorio: `user-secrets` en desarrollo, entorno/horneado controlado en producción.
- ⏱️ **Rate limiting** por IP: auth y email 5 req/5 min · IA y comentarios 10 req/1 min · global 100 req/1 min.
- 📖 Rutas públicas mínimas: solo visitas, contacto y newsletter. El resto exige sesión.

---

## 🚀 Estado del despliegue

| Parte | Estado | Dónde |
|---|:-:|---|
| 🎨 Frontend | ✅ **En línea** | [rincon-indie-webapp.netlify.app](https://rincon-indie-webapp.netlify.app) — deploy automático con GitHub Actions en cada push a `frontend` |
| 🧠 Backend | ✅ **En línea** | Docker en VM Linux, expuesto vía túnel de Cloudflare — ver [`DEPLOY_TUNNEL_CLOUDFLARE.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/DEPLOY_TUNNEL_CLOUDFLARE.md); la URL es efímera |
| 🔗 Conexión | ✅ **Activa** | `ApiBaseUrl` del front apunta al túnel; pendiente a futuro: dominio propio + CORS restringido |

---

## 🧪 Calidad

| Proyecto | Cubre |
|---|---|
| `RinconIndie.Application.Tests` | Handlers y validadores (unit) |
| `RinconIndie.Infrastructure.Tests` | Servicios externos: Gemini, anti prompt injection, sanitización (unit) |
| `RinconIndie.Api.IntegrationTests` | Endpoints completos + smoke tests + historias de usuario automatizadas |
| `RinconIndie.BddTests` | Escenarios Gherkin (Reqnroll) de las historias de usuario |
| `RinconIndie.PerformanceTests` | Carga NBomber (50 RPS, P95/P99, SLA) |
| `RinconIndie.Scripts` | Seed de datos, limpieza de DB, generación de JWT secret |

---

## 📚 Documentación

| Documento | Dónde vive | Qué contiene |
|---|---|---|
| **Índice de pruebas** | [`TESTING.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/TESTING.md) | Mapa de los 7 niveles de prueba: qué valida cada uno, comandos y links |
| **API — endpoints** | [`RinconIndie.Api/README.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Api/README.md) | Todos los endpoints, request/response de ejemplo, códigos de error |
| **Frontend** | [`README.md` (rama `frontend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/frontend/README.md) | Instalación, rutas, sesión, estructura y solución de problemas |
| **Despliegue backend (Docker)** | [`DEPLOY_DOCKER.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/DEPLOY_DOCKER.md) | Guía completa de Docker en VM Linux |
| **Despliegue backend (túnel)** | [`DEPLOY_TUNNEL_CLOUDFLARE.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/DEPLOY_TUNNEL_CLOUDFLARE.md) | Cómo está expuesta la API hoy (quick tunnel, URL efímera) |
| **Despliegue frontend** | [`DEPLOY_FRONTEND_NETLIFY.md` (rama `frontend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/frontend/DEPLOY_FRONTEND_NETLIFY.md) | Evidencia del proceso: opciones evaluadas, intentos y lecciones |
| **Tests detallados** | [`TESTING_APPLICATION.md`](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Application.Tests/TESTING_APPLICATION.md) · [`TESTING_INFRASTRUCTURE.md`](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md) · [`TESTING_API_INTEGRACION.md`](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md) · [`ACCEPTANCE_TESTS.md`](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md) | Cómo correr y qué valida cada suite |
| **Pruebas exploratorias** | [`TESTING_EXPLORATORIO.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/TESTING_EXPLORATORIO.md) | Bitácora SBTM: charters, hallazgos, acciones correctivas |
| **Desviaciones** | [`DESVIACIONES_ESTANDAR.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/DESVIACIONES_ESTANDAR.md) | Justificación técnica de desviaciones del estándar de entrega |
| **Scripts** | [`SCRIPTS.md` (rama `backend`)](https://github.com/ADBravo/Rincon_Indie_csharp/blob/backend/RinconIndie.Scripts/SCRIPTS.md) | Seed, clear-database, JWT secret, contador de visitas |

> 📎 El repositorio usa dos ramas: `backend` y `frontend`, una por cada parte del proyecto. Esta rama `main` es la portada del proyecto.

---

## 🎓 Por qué existe este proyecto

Más allá del producto, es un **portafolio de aprendizaje** con decisiones técnicas concretas:

- 🔄 **Migración total a un solo lenguaje**: de Node.js/Express/Prisma → ASP.NET Core, y de React + Vite → Blazor WASM, preservando el diseño y las funcionalidades.
- 🏛️ **Arquitectura por capas con CQRS**: separación Domain / Application / Infrastructure / Api, mediador, validación en pipeline y Result pattern.
- 🗄️ **NoSQL sin ORM**: Firestore con repositorios que mapean documentos a mano, respetando el encapsulamiento de las entidades — y lidiando con lo que NoSQL no da gratis (unicidad de email, integridad referencial).
- 🤖 **Integración de IA con criterio**: cliente tipado, sanitización de salida, anti prompt injection y rate limiting.
- 🚀 **DevOps de punta a punta**: CI/CD con GitHub Actions, Docker multi-stage, evaluación honesta de hosts (Azure SWA, GitHub Pages, Netlify) documentando por qué se descartó cada uno.

---

<div align="center">

**Rincón Indie** · hecho con C#, .NET 10 y cariño por los juegos indie 🕹️

</div>
