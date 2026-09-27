# 🔍 Bitácora de Pruebas Exploratorias — Rincón Indie

Pruebas exploratorias organizadas bajo el modelo **SBTM (Session-Based Test
Management)**: sesiones con misión definida (*charter*), tiempo boxeado y
registro cronológico de rutas, hallazgos y acciones correctivas.

> 📎 Cada hallazgo se clasifica como **Bloqueante / Funcional / UX / Seguridad**
> e incluye los pasos de reproducción exactos para poder convertirlo en una
> prueba automatizada en C# cuando aplique.

---

## 📋 Matriz de hallazgos y defectos

| # | Sesión (Charter) | Duración | Hallazgo | Clasificación | Estado | Acción correctiva |
|---|---|---|---|---|---|---|
| 1 | Flujo de contacto bajo paralelismo de tests | ~90 min (diagnóstico) | Falso fallo intermitente en test de contacto (1/13 ejecuciones) | Funcional | ✅ Resuelto | Registro process-wide + email único por escenario (`e8eb379`) |
| 2 | Estrés del flujo de autenticación | ~60 min (análisis) | Latencia de login limitada por diseño por BCrypt (P95 ≈ 306 ms a 5 RPS) | Funcional (rendimiento) | 📌 Documentado | Dimensionamiento horizontal del servicio; SLA revisado por escenario |
| 3 | *Charters pendientes* (ver abajo) | 45–90 min c/u | — | — | ⏳ Abierto | — |

---

## 🧭 Hallazgo 1 — Falso fallo intermitente en el escenario de contacto

**Charter:** *"Explorar el módulo de contacto enviando formularios repetidos
mientras la suite de pruebas ejecuta otros flujos en paralelo."*
**Tester & duración:** Buffy (agente) + validación del desarrollador · ~90 min
**Time-box:** diagnótico abierto hasta capturar el error real.

**Comportamiento anómalo.**
El escenario BDD *"Envío del formulario de contacto"* falló 1 vez en ~13
ejecuciones de la suite completa con:

```
Expected value to be 1, but found 0 (difference of -1).
```

…a pesar de que la API respondía `200 OK`. El fallo era imposible de
reproducir de forma determinista.

**Pasos de reproducción.**
1. Ejecutar la solución completa: `dotnet test -c Release`
2. Repetir hasta ~13 veces (el fallo aparece de forma intermitente)
3. El log completo de la corrida que lo capturó queda en
   `TestResults/FlakeDiag/exp_1.log` (no versionado)

**Diagnóstico (instrumentación real, no conjeturas).**
- Hipótesis inicial — visibilidad de memoria entre hilos: **falsada**
  experimentalmente (el fallo persistió tras añadir `Interlocked`/`Volatile`).
- Se instrumentó `FakeEmailService` con IDs de instancia y registro de
  invocaciones. La corrida que falló mostró:

  ```
  fakeAlGiven=inst1, fakeAlPost=inst1, contadorTrasPost=0, status=200,
  llamadasTotalesProceso=1, log=[ llamada -> inst2 en hilo 22 ]
  ```

- **Causa raíz:** xUnit ejecuta los proyectos de prueba en paralelo y hay **dos
  hosts en memoria en el mismo proceso**. El host que atendió la petición usó
  la instancia `inst2` del fake, pero el test observaba la `inst1` vía
  `factory.Services`: el contador del fake de inst1 nunca se incrementó.

**Acción correctiva (commit `e8eb379`).**
- `FakeEmailService` mantiene un registro **global y thread-safe** de los
  emails de contacto recibidos.
- El escenario BDD y el test xUnit de aceptación afirman contra un **email
  único por escenario** (Guid) en lugar de un delta de contador.
- **Verificación:** 15/15 ejecuciones completas de la suite en verde.

**Lección:** bajo ejecución paralela, los asserts sobre estado de instancia a
través del contenedor son frágiles; la evidencia debe ser identificable de
forma única.

---

## 🧭 Hallazgo 2 — Latencia del login acotada por el hashing de contraseñas

**Charter:** *"Estresar el flujo de autenticación (registro + login) y
caracterizar la latencia y estabilidad del sistema bajo carga sostenida."*
**Tester & duración:** Buffy (agente) · ~60 min de ejecuciones y análisis.

**Comportamiento observado.**

| Escenario | Carga | P95 | P99 | Errores |
|---|---|---|---|---|
| `health_read_50rps` | 50 RPS × 30 s | 0.5 ms | 1.1 ms | 0% |
| `visit_count_read_50rps` | 50 RPS × 30 s | 0.5 ms | 1.1 ms | 0% |
| `register_login_flow_5rps` | 5 RPS × 30 s | ~306 ms | ~478 ms | 0% |

**Diagnóstico.**
- Primera medición con logging INFO en consola y 50 RPS de login: P95 de
  **segundos**. Reducido el ruido de medición (logging silenciado) y separada
  la presión CPU-bound de las lecturas, el flujo es **estable** (0% errores)
  pero su latencia está dominada por **BCrypt (work factor 11 ≈ 2 hashes ×
  ~150 ms de CPU por iteración)**.
- No es un defecto: es el *tradeoff* deliberado seguridad/rendimiento del
  diseño. El cuello de botella es CPU, no I/O.

**Acción correctiva / recomendación.**
- SLA evaluado por tipo de endpoint: lecturas `P95 < 200 ms` (cumplido con
  amplio margen) y flujo de login con latencia documentada y escalado
  horizontal recomendado.
- Opciones futuras: ajustar work factor, mover hashing a un worker dedicado,
  cachear verificaciones recientes.

**Evidencia:** reporte HTML de NBomber en
`RinconIndie.PerformanceTests/reports/` (se regenera en cada ejecución).

---

## ⏳ Charters sugeridos para próximas sesiones (time-box 45–90 min)

| Charter | Heurística a aplicar |
|---|---|
| Explotar los límites del formulario de contacto (longitudes extremas, caracteres unicode, 0 y N bytes) | Límites extremos / sanidad |
| Manipular el payload JSON del login (campos extra, tipos incorrectos, ausentes) | Manipulación de payloads |
| Interrumpir la sesión: usar un token expirado (30 min) en rutas protegidas del front y del API | Pérdida de sesión / timeouts |
| Subir imágenes no válidas (GIF renombrado, >10 MB, nombre con caracteres especiales) | Límites extremos / datos inválidos |
| Explorar el chat de IA con preguntas en el límite del dominio (juegos AAA, doble intención) | Anti prompt-injection / dominio |
| Registrar el mismo email con variaciones (mayúsculas, `+tag`) y verificar unicidad | Reglas de negocio |
