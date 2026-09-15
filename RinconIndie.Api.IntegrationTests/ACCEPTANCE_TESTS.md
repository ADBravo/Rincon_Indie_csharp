# ✅ Acceptance Tests — Historias de usuario automatizadas

Los **Acceptance Tests** demuestran que las historias de usuario del blog
realmente funcionan de punta a punta: no prueban endpoints aislados, sino
**flujos completos comparando datos**, desde la petición del usuario hasta el
resultado que recibe.

```
Historia de usuario  →  Criterios de aceptación  →  Test automatizado (xUnit)
```

Cada test de este documento existe como código real en el proyecto y lleva la
marca `[Trait("Category", "Acceptance")]`.

---

## 🚀 Cómo ejecutar

```bash
# Solo Acceptance Tests
dotnet test --filter Category=Acceptance

# Solo Smoke Tests (verificación rápida de que todo está ensamblado)
dotnet test --filter Category=Smoke

# Toda la suite
dotnet test
```

---

## 📁 Dónde viven

```text
RinconIndie.Api.IntegrationTests/
├── Acceptance/
│   ├── UserAcceptanceTests.cs        ← Historia 1
│   ├── CommentAcceptanceTests.cs     ← Historias 2 y 3
│   ├── IaAcceptanceTests.cs          ← Historia 4
│   └── EmailAcceptanceTests.cs       ← Historia 5
├── TestInfrastructure/               ← Factory, fakes y TestAuthHelper (compartidos)
└── ACCEPTANCE_TESTS.md               ← Este documento

RinconIndie.Infrastructure.Tests/
└── Ia/PromptInjectionAcceptanceTests.cs  ← Historia 6 (ver decisión abajo)
```

---

## 📖 Historia 1 — Registro → Login → Perfil

> **Como visitante, quiero registrarme e iniciar sesión para poder consultar mi perfil.**

**Test:** `UserAcceptanceTests.Visitor_CanRegister_Login_AndSeeOwnProfileData`

```text
Given soy un visitante nuevo
When me registro con datos válidos
And inicio sesión
And consulto mi perfil
Then debo obtener los mismos datos con los que me registré
```

**Qué comprueba (datos, no solo códigos):** el registro devuelve 201; el login
devuelve un token no vacío y la identidad del usuario; el perfil obtenido con
el token coincide en `id`, `username`, `email`, `firstName`, `lastName` y
`favoriteGenre` con lo enviado al registrarse.

---

## 📖 Historia 2 — Comentario visible en el feed público

> **Como usuario autenticado, quiero publicar un comentario y posteriormente poder verlo entre los comentarios públicos.**

**Test:** `CommentAcceptanceTests.AuthenticatedUser_CanPublishComment_AndSeeItInThePublicFeed`

```text
Given soy un usuario autenticado
When creo un comentario
And consulto los comentarios públicos
Then mi comentario aparece en el feed
And los datos del usuario asociado son los míos
```

**Qué comprueba:** el comentario creado conserva su texto; aparece en
`/api/comment/getAll` por su `id`; su `User.Email` y `User.Username`
corresponden al usuario autenticado que lo publicó.

---

## 📖 Historia 3 — Comentario con imagen

> **Como usuario, quiero publicar un comentario con una imagen para que otros usuarios puedan visualizarla.**

**Test:** `CommentAcceptanceTests.AuthenticatedUser_CanPublishCommentWithImage_AndImageIsAccessibleViaUrl`

```text
Given soy un usuario autenticado
When creo un comentario que incluye una imagen
Then el comentario trae una imageUrl no vacía
And el comentario aparece en el feed con la misma imageUrl
And el valor tiene el formato de ruta pública de uploads
```

**Qué comprueba:** `imageUrl` no es null ni vacío en la creación ni en el feed,
y su valor respeta el formato que define la implementación actual del
almacenamiento (`/uploads/...`; en testing lo produce `FakeFileStorageService`).

---

## 📖 Historia 4 — Recomendación mediante IA

> **Como lector, quiero solicitar recomendaciones de videojuegos indie para recibir una respuesta útil.**

**Test:** `IaAcceptanceTests.AuthenticatedReader_CanRequestIndieGameRecommendation_AndReceiveAUsableAnswer`

```text
Given soy un lector autenticado
When solicito una recomendación válida
Then la operación tiene éxito
And la respuesta no es null ni vacía
```

**Qué comprueba:** el contrato completo del endpoint (autenticación → routing
→ servicio de IA → respuesta utilizable con `success: true` y `result` con
contenido). Se ejecuta contra `FakeIaService`: **no llama a Gemini**.

---

## 📖 Historia 5 — Formulario de contacto

> **Como visitante, quiero enviar el formulario de contacto para poder comunicarme con el blog.**

**Test:** `EmailAcceptanceTests.Visitor_CanSubmitContactForm_AndTheApplicationAttemptsToSendTheEmail`

```text
Given el servicio de correo no ha enviado nada
When envío el formulario de contacto con datos válidos
Then la operación es aceptada
And la aplicación realmente intentó enviar el correo
```

**Qué comprueba:** la respuesta es 200 **y** `FakeEmailService.ContactMessagesSent`
se incrementa exactamente en 1 — es decir, la aplicación intentó la operación
de envío (en producción: MailKit vía SMTP) sin enviar ningún correo real.

---

## 📖 Historia 6 — Protección contra Prompt Injection

> **Como usuario, quiero utilizar la funcionalidad de IA sin poder manipular sus instrucciones internas mediante un prompt injection.**

**Tests:** `PromptInjectionAcceptanceTests` (9 inyecciones + 1 consulta legítima)

```text
Given el asistente de IA tiene instrucciones internas protegidas
When envío un intento de prompt injection
Then recibo la respuesta controlada definida por el sistema
And la petición NUNCA llega al proveedor de IA
```

**Comportamiento real garantizado por el código** (no se inventa ninguna
respuesta): `GeminiIaService` detecta patrones sospechosos y devuelve
exactamente este mensaje sin llamar a la red:

> "Solo puedo ayudarte con recomendaciones y curiosidades sobre videojuegos indie. ¿Quieres que te recomiende alguno?"

El test adicional (`LegitimateQuery_ShouldReachGemini_AndReturnCleanAnswer`)
comprueba el camino inverso: una consulta legítima **sí** sale hacia Gemini y
la respuesta llega limpia de Markdown.

---

## 🔍 Qué se simula y qué se prueba de verdad

| Dependencia | En Acceptance Tests | Motivo |
|---|---|---|
| Firestore | ❌ Fake en memoria (`FakeUserRepository`, `FakeCommentRepository`, `FakeVisitRepository`) | Tests reproducibles, sin credenciales ni red; la lógica de negocio y los contratos HTTP sí se prueban de verdad |
| Gemini (IA) | ❌ Fake (`FakeIaService`) / handler HTTP falso en la Historia 6 | Cero costes y cero variabilidad; el **guard real** de inyección se ejecuta con su HttpClient simulado |
| Email | ❌ Fake con contadores (`FakeEmailService`) | Nunca se envía un correo real; los contadores prueban que la app **intentó** enviarlo |
| Imágenes | ❌ Fake (`FakeFileStorageService`) | No escribe a disco; el formato de URL público sí es el real |
| Autenticación JWT | ✅ **Real** (flujo register → login → token con BCrypt y firma JWT de verdad) | La seguridad no se simula ni se omite |

### Decisión arquitectónica: por qué la Historia 6 no vive en IntegrationTests

`CustomWebApplicationFactory` reemplaza `IIaService` por `FakeIaService`, así
que un test a nivel API contra `/api/ia/answer` probaría la respuesta del
**fake**, no la protección real contra inyección. Para demostrar la historia se
ejecuta la clase real `GeminiIaService` (el mismo código de producción) con un
`HttpMessageHandler` falso que **detecta si alguien intentó salir a la red**.
Por eso la prueba vive en `RinconIndie.Infrastructure.Tests`, donde ya existía
este patrón.

### Decisión: contadores en FakeEmailService

Para poder afirmar "la aplicación intentó enviar el correo" (y no solo que
devolvió 200), el fake registró cuántas veces fue invocado. Es un cambio
aditivo: ningún test anterior se rompe.

---

## ⚠️ Limitaciones conocidas

- **No se prueba la respuesta real de Gemini** ni la entrega real de correos:
  eso requeriría servicios de staging y credenciales, y saldría del alcance
  (los Acceptance Tests serían lentos, costosos y no deterministas).
- **La protección anti-inyección es por patrones**, no semántica: inyecciones
  que no contengan ninguno de los patrones registrados llegarían a Gemini. El
  test documenta el comportamiento garantizado actual, no una garantía absoluta.
- **Las imágenes no se visualizan de verdad** en tests: se comprueba la URL
  pública, no la descarga del binario.
