# 🚀 Evidencia de despliegue — Frontend Blazor WASM en Netlify

Este documento registra **todo el proceso** que siguió el proyecto para llevar el frontend
(`RinconIndie.Web`, Blazor WebAssembly) de estar solo en `localhost` a estar **publicado en
internet de forma gratuita**, incluyendo los intentos que no funcionaron y por qué.

> 🌐 **Resultado final:** https://rincon-indie-webapp.netlify.app
> 🔧 Panel de administración: https://app.netlify.com/projects/rincon-indie-webapp
> 📅 Fecha: septiembre de 2026 · Rama: `frontend`

---

## 📑 Contenido

1. [Punto de partida](#-punto-de-partida)
2. [Por qué no se pudo usar Vercel (el plan original)](#-por-qué-no-se-pudo-usar-vercel-el-plan-original)
3. [Opciones evaluadas](#-opciones-evaluadas)
4. [Intento 1: Azure Static Web Apps (descartado)](#-intento-1-azure-static-web-apps-descartado)
5. [Intento 2: GitHub Pages (descartado)](#-intento-2-github-pages-descartado)
6. [Elección final: Netlify](#-elección-final-netlify)
7. [Archivos que se crearon/modificaron en el repo](#-archivos-que-se-crearonmodificaron-en-el-repo)
8. [Primer deploy manual con netlify-cli](#-primer-deploy-manual-con-netlify-cli)
9. [El problema del 401 "Login Redirect" y su solución](#-el-problema-del-401-login-redirect-y-su-solución)
10. [Deploy automático con GitHub Actions](#-deploy-automático-con-github-actions)
11. [Lecciones de seguridad aprendidas](#-lecciones-de-seguridad-aprendidas)
12. [Pendientes para cuando el backend esté desplegado](#-pendientes-para-cuando-el-backend-esté-desplegado)
13. [Comandos útiles](#-comandos-útiles)
14. [Resumen de commits](#-resumen-de-commits)

---

## 📍 Punto de partida

El proyecto vive en un solo repositorio de GitHub con las ramas:

| Rama | Contenido | Carpeta local |
| ---- | --------- | ------------- |
| `backend` | API ASP.NET Core (Minimal APIs, Firestore, JWT, Gemini) | `Rincon_Indie_csharp/` |
| `frontend` | SPA en Blazor WebAssembly (.NET 10) | `Rincon_Indie_frontend/` |

💡 **Aprendizaje 1 — `git worktree`:** en lugar de clonar el repo dos veces, se usó
`git worktree` para tener las dos ramas checked out en dos carpetas hermanas al mismo
tiempo. Comparten el mismo `.git`, así que no se descarga nada dos veces y los push de
ambas carpetas llegan al mismo GitHub:

```bash
git worktree add ../Rincon_Indie_frontend frontend   # desde la carpeta del backend
```

El frontend consume la API por HTTP (login JWT, comentarios con imagen, chat de IA,
newsletter, contador de visitas). La URL de la API se configura en
`wwwroot/appsettings.json` (`ApiBaseUrl`), que en desarrollo apunta a
`https://localhost:7142/`.

---

## ❌ Por qué no se pudo usar Vercel (el plan original)

En el front anterior (React + Vite) el deploy era en **Vercel**: conectas el repo, detecta
`npm run build` y publica. Se quiso repetir el mismo flujo, pero:

> ⚠️ **Vercel no puede compilar proyectos .NET.** Su sistema de builds está pensado para
> Node.js. Un Blazor WASM *sí* termina siendo una carpeta de archivos estáticos, pero
> obtenerla requiere `dotnet publish` con el SDK 10, algo que Vercel no provee.

Solo habría funcionado compilando localmente y subiendo la carpeta a mano (perdiendo el
deploy automático por push), así que se descartó y se buscaron alternativas.

**Aprendizaje 2:** "es una SPA de archivos estáticos" no significa "cualquier host
estático sirve". Hay que preguntarse *quién genera* esos archivos y *en qué subcarpeta*
se van a servir.

---

## 🔍 Opciones evaluadas

| Servicio | Gratis sin tarjeta | Compila .NET | SPA fallback | Veredicto |
| -------- | ------------------ | ------------ | ------------ | --------- |
| Azure Static Web Apps | ❌ pide tarjeta | ✅ nativo | ✅ automático | Intentado, descartado |
| GitHub Pages | ✅ | ✅ (vía Actions) | ❌ manual + subdirectorio | Descartado |
| Netlify | ✅ | ✅ (vía Actions) | ✅ `_redirects` | **Elegido** |
| Cloudflare Pages | ✅ | ⚠️ build custom | ⚠️ manual | Alternativa |
| Render Static Site | ✅ | ⚠️ build custom | ⚠️ manual | Alternativa |

---

## 🅰️ Intento 1: Azure Static Web Apps (descartado)

Primera recomendación técnica, porque es el host "oficial" de Blazor: detecta el proyecto
.NET, ejecuta `dotnet publish` y resuelve el fallback de rutas solo. Se dejó todo
preparado en el repo:

- `wwwroot/staticwebapp.config.json` (config propia de Azure para el fallback SPA)
- Workflow de GitHub Actions con `Azure/static-web-apps-deploy@v1` y un secret
  `AZURE_STATIC_WEB_APPS_API_TOKEN_FRONTEND`

**Por qué falló:** al crear la cuenta, Azure exige verificar una tarjeta de crédito para
confirmar identidad (aunque el plan *Free* de Static Web Apps no cobre). Sin tarjeta no
hay cuenta → no hay recurso → no hay token. **Se eliminó `staticwebapp.config.json`** y
se reescribió el workflow para el siguiente candidato.

**Aprendizaje 3:** el "gratis" de las nubes grandes suele tener una frontera: la
verificación de identidad. Si el requisito es *gratis y sin tarjeta*, hay que filtrar
los servicios por ese criterio desde el inicio.

---

## 🅱️ Intento 2: GitHub Pages (descartado)

GitHub Pages no pide nada extra (ya se usa GitHub) y el build se controla con una
GitHub Action que sí instala .NET 10 (`actions/setup-dotnet@v4`). Se verificó
localmente que `dotnet publish` genera el sitio estático completo:

```bash
dotnet publish RinconIndie.Web.csproj -c Release -o publish
# → publish/wwwroot con _framework/, index.html, css, appsettings, etc.
```

El problema apareció al analizar **cómo** se sirve:

- En un *site de proyecto*, la web queda en un **subdirectorio**:
  `https://adbravo.github.io/Rincon_Indie_csharp/`
- Eso obliga a reescribir el `<base href="/"` del `index.html` a
  `/Rincon_Indie_csharp/` (se intentó con la propiedad MSBuild
  `StaticWebAssetBasePath`, que existe pero el `index.html` del SDK 10 no se
  reescribe solo).
- Y aun resolviendo eso, quedan los **enlaces internos** de la app: en el código hay
  `href="/login"`, `href="/profile"`, `Nav.NavigateTo("/")`... todos asumen la raíz
  del dominio. En Pages llevarían a `https://adbravo.github.io/login` → 404.
- El workaround clásico (copiar `index.html` como `404.html`) no soluciona la parte de
  los enlaces.

Reescribir decenas de rutas en los `.razor` solo por el host era demasiado frágil:
**descartado**.

**Aprendizaje 4:** GitHub Pages sirve sitios de proyecto bajo un subpath. Las SPAs
están acostumbradas a vivir en la raíz (`base href="/"`); cambiar eso toca router,
enlaces y assets. Preferible un host que sirva en la raíz de un subdominio propio.

---

## ✅ Elección final: Netlify

Netlify cumplió los tres requisitos que Azure y GitHub Pages no:

1. **Gratis y sin tarjeta** (solo cuenta de GitHub).
2. **Sirve el sitio en la raíz** del subdominio (`https://rincon-indie-webapp.netlify.app/`)
   → `base href="/"` funciona tal cual, cero cambios en el código.
3. **Fallback SPA nativo** con un simple archivo `_redirects`.

Y el build se delega a GitHub Actions (igual que en la opción anterior): la Action
instala el SDK de .NET 10, compila y sube el resultado a Netlify con `netlify-cli`.

---

## 📂 Archivos que se crearon/modificaron en el repo

### 1. `RinconIndie.Web/wwwroot/appsettings.Production.json` (nuevo)

```json
{
  "ApiBaseUrl": "https://URL-DE-TU-BACKEND-AQUI/"
}
```

Blazor WASM carga `appsettings.json` y, si el entorno es Production, **encima** carga
`appsettings.Production.json`. Así conviven dos mundos con el mismo código:

| Archivo | Quién lo usa | Valor |
| ------- | ------------ | ----- |
| `appsettings.json` | desarrollo local | `https://localhost:7142/` |
| `appsettings.Production.json` | el sitio publicado | URL real del backend (pendiente) |

Sin esto, apuntar a producción habría roto el desarrollo local (y viceversa).

### 2. `RinconIndie.Web/wwwroot/_redirects` (nuevo)

```
/*    /index.html   200
```

El fallback SPA: cualquier ruta que no exista como archivo (`/login`, `/reviews`,
`/community`...) sirve el `index.html`, y el router de Blazor resuelve la ruta en el
navegador. Sin esto, recargar la página en `/reviews` daría **404**.

> Nota: se excluyen implícitamente los archivos reales porque Netlify sirve primero
> lo que existe; `/*` solo aplica cuando no hay archivo.

### 3. `.github/workflows/deploy-frontend.yml` (nuevo)

```yaml
name: Deploy frontend a Netlify

on:
  push:
    branches: [frontend]   # cada push a la rama frontend
  workflow_dispatch:        # y botón manual en la pestaña Actions

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Publish
        run: dotnet publish RinconIndie.Web/RinconIndie.Web.csproj -c Release -o publish

      - name: Deploy a Netlify
        run: npx netlify-cli@latest deploy --dir publish/wwwroot --prod --message "Deploy desde GitHub Actions"
        env:
          NETLIFY_AUTH_TOKEN: ${{ secrets.NETLIFY_AUTH_TOKEN }}
          NETLIFY_SITE_ID: ${{ secrets.NETLIFY_SITE_ID }}
```

Lectura del workflow, paso a paso:

- **`on: push: branches: [frontend]`** — el trigger: cada `git push` a esa rama lo ejecuta.
- **`actions/setup-dotnet@v4`** — instala el SDK 10 en el runner (la pieza que Vercel
  no tiene).
- **`dotnet publish -c Release`** — genera los archivos estáticos en `publish/wwwroot`
  (incluye el precompresión `.br`/`.gz` que Netlify sirve automáticamente).
- **`netlify-cli deploy --dir publish/wwwroot --prod`** — sube esa carpeta como
  deploy de producción.
- **`secrets.*`** — las credenciales NO van en el código: GitHub las inyecta como
  variables de entorno en tiempo de ejecución.

### 4. `.gitignore` (modificado)

```
# Netlify CLI
.netlify/
```

El CLI de Netlify crea una carpeta local `.netlify/` con metadata (id del sitio
vinculado, cache). No debe versionarse.

### Eliminados del intento de Azure

- `RinconIndie.Web/wwwroot/staticwebapp.config.json` (formato de Azure SWA).

---

## 🖥️ Primer deploy manual con netlify-cli

Antes de dejar el flujo automático, se hizo **un deploy manual** para validar el sitio
de punta a punta (y porque los secrets aún no estaban configurados). El CLI se usó con
Node (ya instalado), sin `netlify login` (interactivo), pasando el token por variable
de entorno:

```bash
# 1. Publicar la app localmente
dotnet publish RinconIndie.Web.csproj -c Release -o publish-netlify

# 2. Crear el sitio en Netlify
npx netlify-cli@latest sites:create --name rincon-indie-webapp

# 3. Subir la carpeta generada como deploy de producción
npx netlify-cli@latest deploy \
  --dir publish-netlify/wwwroot \
  --prod \
  --site <SITE_ID>
```

Salida clave del paso 2:

```
Project Created
Admin URL:  https://app.netlify.com/projects/rincon-indie-webapp
URL:        https://rincon-indie-webapp.netlify.app
Project ID: ab4fdaae-e7d1-45c1-b306-cc3e61adec89
```

Y del paso 3:

```
Deploy complete
Production URL: https://rincon-indie-webapp.netlify.app
```

**Aprendizaje 5:** un "deploy" en estos servicios es siempre lo mismo: *generar una
carpeta de archivos estáticos* + *subirla con credenciales válidas*. El servicio se
encarga de CDN, HTTPS y caché. `--prod` publica en la URL principal; sin él, crea un
deploy de preview con URL temporal.

---

## 🔒 El problema del 401 "Login Redirect" y su solución

Después del primer deploy, el sitio respondía **HTTP 401** con una página
`<title>Login Redirect</title>` que redirigía a `app.netlify.com/edge-access`.
Diagnóstico con `curl`:

```bash
curl -s -o /dev/null -w "%{http_code}" https://rincon-indie-webapp.netlify.app/
# → 401  (¡no era un error de la app!)
```

**Causa:** Netlify activa por defecto en los proyectos nuevos una protección de
acceso (solo usuarios autenticados del "equipo" pueden ver el sitio). Es intencional:
evita exponer al mundo algo que todavía no se quería mostrar. La app estaba bien
publicada; solo estaba "detrás de una cortina".

**Solución:** en el panel de Netlify →

> **Project configuration → Project visibility → Public**

Después de eso, verificación final:

```bash
curl -s -o /dev/null -w "%{http_code}" https://rincon-indie-webapp.netlify.app/          # → 200
curl -s -o /dev/null -w "%{http_code}" https://rincon-indie-webapp.netlify.app/login     # → 200
curl -s -o /dev/null -w "%{http_code}" https://rincon-indie-webapp.netlify.app/reviews   # → 200
```

**Aprendizaje 6:** cuando un deploy "no carga", revisar primero *qué* responde
(código HTTP y cuerpo) antes de asumir que el build salió mal. Un 401 con un HTML
distinto al de la app apuntaba a la plataforma, no al código.

---

## 🤖 Deploy automático con GitHub Actions

El primer run del workflow falló con:

```
Error: Authentication required. NETLIFY_AUTH_TOKEN is not set
```

El log mostraba las variables vacías (`NETLIFY_AUTH_TOKEN: `) — los **secrets** del
repo no existían aún. La corrección:

1. En GitHub: **Settings → Secrets and variables → Actions → New repository secret**
2. Crear dos secrets:

| Name | Valor | De dónde sale |
| ---- | ----- | ------------- |
| `NETLIFY_AUTH_TOKEN` | token personal de Netlify (`nfp_...`) | Netlify → User settings → Applications → Personal access tokens |
| `NETLIFY_SITE_ID` | `ab4fdaae-e7d1-45c1-b306-cc3e61adec89` | Netlify → Site configuration → Site details (o la salida de `sites:create`) |

3. Pestaña **Actions** → run fallido → **Re-run all jobs** → ✅ verde.

Desde entonces el flujo es idéntico al de Vercel con React:

```text
git push origin frontend
      │
      ▼
GitHub Actions (runner ubuntu)
  ├── checkout del código
  ├── instala .NET 10
  ├── dotnet publish → publish/wwwroot
  └── netlify-cli deploy --prod
        │
        ▼
https://rincon-indie-webapp.netlify.app actualizado (~2-3 min)
```

**Aprendizaje 7:** los *secrets* de GitHub no se pueden leer después de crearlos (solo
actualizar) — y si un workflow dice `X is not set`, el nombre del secret casi nunca
coincide exactamente con el que el workflow espera. Mayúsculas y guiones bajos
importan.

---

## 🔐 Lecciones de seguridad aprendidas

1. **Nunca pegar tokens en chats, capturas o correos.** Durante el proceso un token de
   Netlify quedó expuesto en una conversación → se trató como comprometido:
   revocarlo en Netlify y crear uno nuevo. Regla del proyecto: *si una credencial
   salió del lugar donde debía vivir, ya está comprometida; se revoca y se rota.*
2. **Las credenciales viven en GitHub Secrets**, nunca en el código ni en el repo.
   El workflow solo referencia `${{ secrets.NETLIFY_AUTH_TOKEN }}`.
3. El **Site ID no es un secreto** (es un identificador público del sitio); el
   **Auth Token sí**.
4. El JWT de la sesión del usuario sigue en `localStorage` (como en el front de
   React original): práctico, pero exige mantener controladas las dependencias.

---

## ⏳ Pendientes para cuando el backend esté desplegado

El frontend ya está en internet, pero las funciones conectadas a la API (login,
comentarios, IA, newsletter, visitas) necesitan la API viva:

- [ ] **Desplegar el backend** con HTTPS (el repo del backend ya tiene `Dockerfile`,
      lo que facilita desplegarlo en Render/Railway/Fly.io/App Service).
- [ ] **Actualizar `ApiBaseUrl`** en `appsettings.Production.json` con la URL real de
      la API → un push y la web se reconstruye sola.
- [ ] **CORS del backend:** configurar `Cors:AllowedOrigins`
      (en `appsettings.json` o variables de entorno del backend) con
      `https://rincon-indie-webapp.netlify.app`. El `Program.cs` del backend ya lee
      esa clave: si está vacía permite *cualquier* origen (útil en dev, no ideal en
      producción).
- [ ] **Secretos del backend en su entorno** (`Jwt:Secret`, `Gemini:ApiKey`,
      `Email:User`/`Email:Password`, credenciales de Firebase).
- [ ] *(Opcional)* Compilar Tailwind en lugar del CDN de desarrollo; dominio
      personalizado en Netlify.

---

## 🛠️ Comandos útiles

```bash
# Publicar localmente (la carpeta que se sube a cualquier host estático)
dotnet publish RinconIndie.Web.csproj -c Release -o publish

# Probar el publish con cualquier servidor estático antes de subirlo
npx serve publish/wwwroot

# Deploy manual a Netlify (sin push)
npx netlify-cli@latest deploy --dir publish/wwwroot --prod --site <SITE_ID>

# Deploy de preview (URL temporal, no toca producción)
npx netlify-cli@latest deploy --dir publish/wwwroot --site <SITE_ID>

# Disparar el workflow sin hacer push (pestaña Actions → Run workflow)
gh workflow run deploy-frontend.yml

# Verificar el sitio desde la terminal
curl -s -o /dev/null -w "%{http_code}\n" https://rincon-indie-webapp.netlify.app/
curl -s https://rincon-indie-webapp.netlify.app/ | grep -o "<title>[^<]*</title>"
```

---

## 📌 Resumen de commits

| Commit | Contenido |
| ------ | --------- |
| `478c54d` | Config inicial para Azure SWA (appsettings.Production, staticwebapp.config, workflow) |
| `f55021c` | Pivot a Netlify: `_redirects`, workflow con netlify-cli, se elimina config de Azure |
| `a69d350` | `.gitignore` con `.netlify/` |
| *(este)* | Documento de evidencia del despliegue |

## 🎯 Conclusión

El despliegue terminó siendo el clásico de cualquier SPA moderna —
*push → build → archivos estáticos → CDN* — con dos particularidades de Blazor WASM:
el **build es `dotnet publish`** (no `npm run build`) y **no hay que reescribir
nada del código** si el host sirve el sitio en la raíz. Los dos intentos descartados
(Azure por la tarjeta, GitHub Pages por el subdirectorio) dejaron aprendizajes tan
valiosos como la solución final: saber *por qué* Netlify funciona hace que el
conocimiento sea transferible a cualquier otro host.

---

*Documento generado como evidencia de aprendizaje del curso/proyecto **Rincón Indie**.*
