# Testing — mapa general de pruebas

Este proyecto tiene cinco niveles de prueba más una bitácora de pruebas exploratorias.
Cada nivel vive en su propio proyecto con su documentación detallada; este documento es
el mapa: qué existe, qué valida cada cosa y cómo correrla.

## La estrategia en una frase

Cada nivel prueba cosas distintas y se complementa: los unit tests cubren la lógica de
negocio aislada, los de integración cubren que todo está bien conectado por HTTP, los BDD
traducen las historias de usuario a escenarios ejecutables, las pruebas de rendimiento
miden el comportamiento bajo carga, y la bitácora exploratoria documenta lo que ninguna
suite automatizada encuentra (y las que sí, nacieron de ahí).

## Tabla-maestro

| Nivel | Proyecto | Qué valida | Comando | Doc detallado |
|---|---|---|---|---|
| Unit — Application | `RinconIndie.Application.Tests` | Handlers CQRS y validadores FluentValidation con Moq, sin BD ni red | `dotnet test RinconIndie.Application.Tests` | [TESTING_APPLICATION.md](RinconIndie.Application.Tests/TESTING_APPLICATION.md) |
| Unit — Infrastructure | `RinconIndie.Infrastructure.Tests` | `GeminiIaService` con handler HTTP falso (anti prompt-injection incluido) | `dotnet test RinconIndie.Infrastructure.Tests` | [TESTING_INFRASTRUCTURE.md](RinconIndie.Infrastructure.Tests/TESTING_INFRASTRUCTURE.md) |
| Integración + Smoke | `RinconIndie.Api.IntegrationTests` | Flujo HTTP completo contra host en memoria con Fakes; humo filtrable con `Category=Smoke` | `dotnet test RinconIndie.Api.IntegrationTests` | [TESTING_API_INTEGRACION.md](RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md) |
| Acceptance | `RinconIndie.Api.IntegrationTests` (carpeta `Acceptance/`) | Las 6 historias de usuario de punta a punta, comparando datos | `dotnet test --filter Category=Acceptance` | [ACCEPTANCE_TESTS.md](RinconIndie.Api.IntegrationTests/ACCEPTANCE_TESTS.md) |
| BDD (Reqnroll) | `RinconIndie.BddTests` | Los mismos 6 flujos como escenarios Gherkin en español | `dotnet test RinconIndie.BddTests` | [§ BDD](#bdd--reqnroll-gherkin-en-español) |
| Performance (NBomber) | `RinconIndie.PerformanceTests` | Carga 50 RPS en lecturas, flujo de login a 5 RPS; veredicto SLA P95/P99 < 200 ms | `dotnet run --project RinconIndie.PerformanceTests -c Release` | [§ Performance](#performance--nbomber) |
| Exploratorio (SBTM) | — (bitácora, no suite) | Hallazgos manuales con charter, hallazgos clasificados y acciones correctivas | — | [TESTING_EXPLORATORIO.md](TESTING_EXPLORATORIO.md) |

## Correr todo en local

```bash
dotnet test RinconIndie.Application.Tests
dotnet test RinconIndie.Infrastructure.Tests
dotnet test RinconIndie.Api.IntegrationTests
dotnet test RinconIndie.BddTests
# Performance es un runner, no xUnit:
dotnet run --project RinconIndie.PerformanceTests -c Release
```

En CI (`.github/workflows/ci.yml`) el orden es: build Release → humo → unit + integración
con cobertura → BDD → reportes (coverlet + ReportGenerator + HTML de BDD).

## BDD — Reqnroll (Gherkin en español)

Vive en `RinconIndie.BddTests`. Son las mismas 6 historias de usuario de los Acceptance
Tests, escritas como features Gherkin (`# language: es`) con bindings en C#. La app corre
en memoria vía la misma `CustomWebApplicationFactory` de los tests de integración, y cada
escenario recibe una instancia fresca (aislamiento total).

| Feature | Escenarios |
|---|---|
| `GestionUsuarios.feature` | Registro → login → consulta de perfil |
| `GestionComentarios.feature` | Publicar y ver comentarios en el feed |
| `RecomendacionesIa.feature` | Consulta a la IA acotada a indies |
| `FormularioContacto.feature` | Envío del formulario de contacto |
| `ProteccionPromptInjection.feature` | 9 intentos de inyección bloqueados (Scenario Outline) + 1 consulta legítima que sí llega a Gemini con un handler falso |

El reporte HTML lo genera el formatter nativo de Reqnroll v3 (`bdd_report.html`); el CI lo
publica como artefacto. Decisión documentada en
[DESVIACIONES_ESTANDAR.md](DESVIACIONES_ESTANDAR.md) (sección 6).

Duplicar Acceptance y BDD es deliberado: los Acceptance Tests prueban el flujo con asserts
de datos exactos; los Gherkin sirven como especificación ejecutable legible por no
desarrolladores. Ambos corren en CI.

## Performance — NBomber

Vive en `RinconIndie.PerformanceTests`. Es un proyecto de consola (no xUnit): corre tres
escenarios y evalúa el SLA del documento de entrega (P95/P99 < 200 ms, errores < 0.5%).

| Escenario | Carga | Qué ejercita |
|---|---|---|
| `health_read_50rps` | 50 RPS × 30 s | Routing + capa de datos |
| `visit_count_read_50rps` | 50 RPS × 30 s | Lectura anónima con repositorio |
| `register_login_flow_5rps` | 5 RPS × 30 s | Registro + login con BCrypt real (~2 hashes × 150 ms de CPU por iteración; a 5 RPS es la tasa sostenible sin saturar) |

Dos modos:

```bash
# Host en memoria (default): fakes, sin rate limiting — evidencia reproducible
dotnet run --project RinconIndie.PerformanceTests -c Release

# Contra una API real ya corriendo (el rate limiting de producción condiciona resultados)
dotnet run --project RinconIndie.PerformanceTests -c Release -- --url https://localhost:7142
```

El reporte HTML queda en `RinconIndie.PerformanceTests/reports/` (gitignoreado, se
regenera en cada ejecución). El login corre a 5 RPS por diseño y la separación con las
lecturas está justificada en [TESTING_EXPLORATORIO.md](TESTING_EXPLORATORIO.md) (Hallazgo 2)
y [DESVIACIONES_ESTANDAR.md](DESVIACIONES_ESTANDAR.md) (sección 5).

## Convenciones

- **Fakes vs Moq**: los unit tests de Application mockean dependencias con Moq; la
  integración, acceptance y BDD usan Fakes en memoria (repositorios completos). Ambos
  enfoques conviven a propósito — ver la sección "Unit Tests vs Integration Tests" de
  [TESTING_API_INTEGRACION.md](RinconIndie.Api.IntegrationTests/TESTING_API_INTEGRACION.md).
- **Rate Limiting desactivado en Testing**: configurado por entorno en `Program.cs`, para
  que las suites no fallen por `429`.
- **Autenticación siempre real**: en todos los niveles que la necesitan, el JWT se obtiene
  con el flujo register → login de verdad (BCrypt y firma JWT reales); nunca se simula.
- **Trazabilidad con hallazgos**: los hallazgos de la bitácora exploratoria se convierten
  en tests automatizados cuando aplica (ej. Hallazgo 1 → fix en `e8eb379`).
