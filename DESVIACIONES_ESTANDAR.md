# 📐 Desviaciones justificadas respecto al estándar de entrega

Este proyecto cumple los requisitos cuantitativos del estándar (suite de humo,
integración, BDD, rendimiento, cobertura >80% en Domain/Application, CI/CD,
`TreatWarningsAsErrors`, bitácora exploratoria). Las desviaciones técnicas
respecto de los ejemplos del estándar se listan aquí con su justificación.

---

## 1. Base de datos: Firestore (NoSQL) en lugar de EF Core + SQL

| | Estándar (ejemplos) | Este proyecto |
|---|---|---|
| Persistencia | EF Core, `DbContext`, Testcontainers Postgres/MsSql, Respawn | Firestore (SDK `Google.Cloud.Firestore`), repositorios manuales |

**Justificación.** El estándar exige *persistencia real en contenedor* cuando
se usan características nativas de EF (JSON columns, secuencias) — este
proyecto no usa EF ni SQL, por lo que ese requisito específico no aplica. La
equivalencia funcional de "base de datos real, no en memoria" se cumple en el
sistema desplegado (Firestore en producción, verificado por `/health`), y las
suites automatizadas usan fakes **por diseño**: garantizan reproducibilidad,
cero coste y cero credenciales, mientras el código de negocio (handlers,
validadores, autenticación JWT y hashing BCrypt reales) sí se ejecuta de
verdad. La desviación es de *infraestructura de prueba*, no de cobertura de
pruebas.

---

## 2. Estructura de carpetas: solución plana en lugar de `/src` + `/tests`

**Justificación.** La separación que exige el estándar existe **lógicamente**:
4 proyectos de código (`Domain`, `Application`, `Infrastructure`, `Api`) y 4 de
pruebas (`Application.Tests`, `Infrastructure.Tests`,
`Api.IntegrationTests`, `BddTests`) en `RinconIndie.slnx`, con reglas de
dependencia estrictas (`Api → Application → Domain`; `Infrastructure →
Application/Domain`). No se adoptó la carpeta física `/src` porque el despliegue
Docker documentado (`DEPLOY_DOCKER.md`) y los scripts de consola dependen de las
rutas actuales; el beneficio era cosmético y el riesgo, real.

---

## 3. Health check: endpoint propio en `/health` en lugar de `/healthz` nativo

**Justificación.** El endpoint existe, responde `200` con payload JSON
(`status`, `database`, `totalUsers`) y verifica que **la capa de datos
realmente responde** (ejecuta una consulta), que es el objetivo del estándar.
No se usa `Microsoft.Extensions.Diagnostics.HealthChecks` porque la comprobación
pertinente no es un `DbContext` sino una consulta vía repositorio; el contrato
(`/health` + JSON) es equivalente y está cubierto por smoke tests.

---

## 4. Payload de health sin campo de caché

**Justificación.** El estándar pide detallar "DB y Cache". El sistema no tiene
capa de caché (decisión de diseño: Firestore en lectura directa y rate limiting
por IP). No se reporta un estado de caché inexistente para no inducir a error;
el campo `database` sí se reporta porque hay algo real que comprobar.

---

## 5. Carga medida contra host en memoria; escenario de login a 5 RPS

**Justificación.**
- *Host en memoria:* permite evidencia reproducible y comparable (mismo
  hardware, sin red ni rate limiting externos). El runner admite `--url <api>`
  para repetir la medición contra un despliegue real; en ese modo el rate
  limiting de producción (100 req/min por IP) condicionará los resultados por
  diseño.
- *Login a 5 RPS:* el hashing BCrypt (work factor 11) consume ~2×150 ms de CPU
  por iteración; a 50 RPS la CPU satura y las latencias dejan de medir el
  sistema para medir la saturación. El escenario corre a la tasa sostenible y
  separado de las lecturas; la conclusión y la recomendación (escalado
  horizontal) están en la bitácora exploratoria (Hallazgo 2).

---

## 6. Reporte BDD con el formatter HTML nativo de Reqnroll

**Justificación.** El estándar menciona "LivingDoc o Allure" como ejemplos de
reporte HTML de BDD. Se usa el **reporte HTML nativo de Reqnroll v3**
(`bdd_report.html`), que es el mecanismo oficial y actual del framework
(SpecFlow/LivingDoc están en fin de vida y Allure requiere tooling externo).
El entregable cumple el objetivo: HTML con el 100% de los escenarios.
