# 🎮 Rincón Indie — Frontend (Blazor WebAssembly)

Interfaz web del blog de **videojuegos indie** Rincón Indie. Es una aplicación **Blazor WebAssembly** (C# / .NET 10) que consume la API REST del repositorio del backend (`Rincon_Indie_csharp-backend`).

Es la adaptación a **C# / Blazor** de un front hecho originalmente en React + Vite: mismo diseño, mismas pantallas y los mismos textos, pero con toda la lógica escrita en C#.

> 🧩 **Sin JavaScript propio.** No hay ningún archivo `.js` escrito para este proyecto: la lógica es C# y el diseño es HTML + clases de Tailwind. (Blazor y Tailwind, como librerías, sí traen su propio JavaScript por dentro.)

---

## 📑 Contenido

1. [Qué incluye](#-qué-incluye)
2. [Requisitos](#-requisitos)
3. [Instalación y ejecución](#-instalación-y-ejecución)
4. [Configuración](#-configuración)
5. [Rutas y pantallas](#-rutas-y-pantallas)
6. [Herramientas y tecnologías](#-herramientas-y-tecnologías)
7. [Estructura del proyecto](#-estructura-del-proyecto)
8. [Cómo funciona por dentro](#-cómo-funciona-por-dentro)
9. [Backend: lo que necesita configurado](#-backend-lo-que-necesita-configurado)
10. [Equivalencias con el front de React](#-equivalencias-con-el-front-de-react)
11. [Cómo agregar una página nueva](#-cómo-agregar-una-página-nueva)
12. [Comandos útiles](#-comandos-útiles)
13. [Solución de problemas](#-solución-de-problemas)
14. [Pendiente antes de publicar](#-pendiente-antes-de-publicar)
15. [Seguridad](#-seguridad)

---

## ✨ Qué incluye

| Área | Detalle |
| ---- | ------- |
| 🏠 Inicio | Hero, juegos destacados, categorías, publicaciones recientes, contador de visitas real y newsletter |
| 📝 Contenido | Reviews, Noticias y Guías (con buscador y filtro por dificultad) |
| 🔐 Cuentas | Registro, inicio de sesión (JWT), perfil editable y cierre de sesión |
| 💬 Comunidad | Comentarios con imagen opcional (JPG/PNG, máx. 10 MB) |
| 🤖 IA Gaming | Chat con la IA especializada en videojuegos indie |
| ✉️ Contacto | Formulario de contacto por correo |

> 📍 **Estado:** las 10 pantallas están terminadas. **IA Gaming, Contacto y Newsletter** ya están conectados a la API, pero solo responden cuando el backend tiene sus claves (`Gemini:ApiKey` y `Email:User`/`Email:Password`). Sin ellas muestran un mensaje de error, y el resto de la aplicación funciona con normalidad.

### ⚡ Inicio rápido

Con el SDK de .NET 10 instalado y el backend ya configurado:

```powershell
# Terminal 1: la API
cd "ruta\a\Rincon_Indie_csharp-backend"
dotnet run --project RinconIndie.Api --launch-profile https

# Terminal 2: el front
cd "ruta\a\Rincon_Indie_csharp-frontend"
dotnet run --project RinconIndie.Web
```

Abre `http://localhost:5277`. Los detalles de cada paso están más abajo.

Las dos carpetas van una junto a la otra:

```
mi-proyecto/
├── Rincon_Indie_csharp-backend/     → la API (.NET 10)
└── Rincon_Indie_csharp-frontend/    → este proyecto
```

---

## 🧰 Requisitos

| Herramienta | Versión | Para qué |
| ----------- | ------- | -------- |
| **.NET SDK** | **10.0** o superior | Compilar y ejecutar el front (y el backend) |
| **Backend corriendo** | `Rincon_Indie_csharp-backend` | El front no funciona sin la API |
| **Navegador moderno** | Chrome, Edge o Brave recomendados | Ejecutar WebAssembly |
| **Conexión a internet** | — | Carga Tailwind desde su CDN y las imágenes de juegos/noticias desde sitios externos |
| **Editor** (opcional) | VS Code con la extensión *C# Dev Kit*, Visual Studio o Rider | Editar el código |

Comprueba tu versión de .NET:

```powershell
dotnet --version        # debe empezar con 10.
dotnet --list-sdks      # muestra todos los SDK instalados
```

Si no tienes el SDK 10, instálalo (conviven con versiones anteriores sin problema):

```powershell
winget install Microsoft.DotNet.SDK.10
```

o descárgalo desde https://dotnet.microsoft.com/download/dotnet/10.0 (elige el **SDK**, no el "Runtime"). Después **cierra y vuelve a abrir la terminal**.

> ℹ️ No hace falta Node.js ni npm: este front no los usa.

---

## 🚀 Instalación y ejecución

Necesitas **dos terminales**: una para la API y otra para el front.

### 1. Confiar en el certificado HTTPS de desarrollo (una sola vez)

```powershell
dotnet dev-certs https --trust
```

Acepta la ventana de Windows y **reinicia el navegador**. Sin esto, el navegador bloquea las llamadas del front a la API por HTTPS (`Failed to fetch`).

### 2. Arrancar el backend (terminal 1)

Desde la carpeta del backend:

```powershell
cd "ruta\a\Rincon_Indie_csharp-backend"
dotnet run --project RinconIndie.Api --launch-profile https
```

Espera a ver `Application started` y las direcciones:

```
Now listening on: https://localhost:7142
Now listening on: http://localhost:5238
```

Antes de la primera vez, el backend necesita su configuración (Firebase y secretos). Mira la sección [Backend: lo que necesita configurado](#-backend-lo-que-necesita-configurado).

### 3. Arrancar el front (terminal 2)

```powershell
cd "ruta\a\Rincon_Indie_csharp-frontend\RinconIndie.Web"
dotnet run
```

La primera vez descarga los paquetes NuGet automáticamente (`dotnet restore` se ejecuta solo). Cuando termine verás:

```
Now listening on: http://localhost:5277
```

### 4. Abrir la aplicación

```
http://localhost:5277
```

Si el navegador muestra una versión vieja, recarga sin caché con `Ctrl + F5`.

---

## ⚙️ Configuración

### Dirección de la API

Está en `RinconIndie.Web/wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "https://localhost:7142/"
}
```

- Debe terminar en `/` y apuntar al backend **por HTTPS** (`7142`). Si usas `http://localhost:5238`, el backend redirige a HTTPS y el navegador bloquea la petición.
- Para publicar el front, solo cambia este valor por la URL real de tu API.

### Puerto del front

Está en `RinconIndie.Web/Properties/launchSettings.json` (por defecto `5277`). El CORS del backend acepta **cualquier `localhost`, con cualquier puerto**, así que puedes cambiarlo sin tocar el backend.

---

## 🗺️ Rutas y pantallas

| Ruta | Página | Acceso | Endpoints que usa |
| ---- | ------ | ------ | ----------------- |
| `/` | Inicio | 🌐 Pública | `GET /api/visit/increment`, `GET /api/visit/count`, `POST /api/email/notify` |
| `/login` | Iniciar sesión | 🌐 Pública | `POST /api/user/login` |
| `/register` | Crear cuenta | 🌐 Pública | `POST /api/user/register` (+ login automático) |
| `/contact` | Contacto | 🌐 Pública | `POST /api/email/send` |
| `/reviews` | Reviews | 🔒 Con sesión | — (datos fijos en el front) |
| `/news` | Noticias | 🔒 Con sesión | — (datos fijos en el front) |
| `/guides` | Guías | 🔒 Con sesión | — (datos fijos en el front) |
| `/community` | Comunidad | 🔒 Con sesión | `GET /api/comment/getAll`, `POST /api/comment/post`, `GET /api/comment/count`, `GET /api/user/count` |
| `/ai` | IA Gaming | 🔒 Con sesión | `POST /api/ia/answer` |
| `/profile` | Mi perfil | 🔒 Con sesión | `GET/PUT /api/user/profile` |

Las rutas 🔒 llevan `@attribute [Authorize]`: si entras sin sesión, te redirige a `/login`.

---

## 🛠️ Herramientas y tecnologías

| Tecnología | Uso |
| ---------- | --- |
| **.NET 10 / C#** | Lenguaje y plataforma |
| **Blazor WebAssembly** (standalone) | Framework del front: la aplicación corre en el navegador |
| **Razor Components** (`.razor`) | Pantallas y componentes |
| **Tailwind CSS v3** | Estilos, mediante su script de desarrollo (CDN) |
| **Lucide** (v0.525.0) | Iconos, incluidos como SVG dentro de `Components/Icon.razor` |
| **`Microsoft.AspNetCore.Components.Authorization`** | Páginas protegidas (`[Authorize]`, `AuthorizeRouteView`) |
| **`HttpClient` + `DelegatingHandler`** | Llamadas a la API con el token JWT agregado automáticamente |
| **`localStorage` del navegador** | Guardar la sesión, mediante `IJSRuntime` (sin JS propio) |

Paquetes NuGet: los de la plantilla Blazor WebAssembly más `Microsoft.AspNetCore.Components.Authorization`. No se usa MudBlazor ni Blazored.

---

## 📂 Estructura del proyecto

```
Rincon_Indie_csharp-frontend/
├── README.md                           ← este archivo
└── RinconIndie.Web/
    ├── RinconIndie.Web.csproj          → definición del proyecto y paquetes
    ├── Program.cs                      → arranque y registro de servicios
    ├── App.razor                       → router + protección de rutas
    ├── _Imports.razor                  → using globales de los componentes
    │
    ├── Properties/
    │   └── launchSettings.json         → puerto del front (5277)
    │
    ├── Layout/
    │   ├── MainLayout.razor            → estructura general: barra + contenido + footer
    │   ├── Navigation.razor            → barra superior (escritorio y móvil, menú de usuario)
    │   └── Footer.razor                → pie de página con ventanas informativas
    │
    ├── Pages/                          → una pantalla por archivo (cada una con su @page)
    │   ├── Home.razor                  → /
    │   ├── Login.razor                 → /login
    │   ├── Register.razor              → /register
    │   ├── Reviews.razor               → /reviews
    │   ├── News.razor                  → /news
    │   ├── Guides.razor                → /guides
    │   ├── Community.razor             → /community
    │   ├── AI.razor                    → /ai
    │   ├── Profile.razor               → /profile
    │   └── Contact.razor               → /contact
    │
    ├── Components/                     → piezas reutilizables
    │   ├── Icon.razor                  → iconos SVG (Lucide)
    │   ├── FadeIn.razor                → animación de entrada
    │   ├── Hero.razor
    │   ├── FeaturedGames.razor
    │   ├── Categories.razor
    │   ├── RecentPosts.razor
    │   ├── Stats.razor                 → contador de visitas
    │   ├── Newsletter.razor
    │   ├── ChatBubble.razor            → burbuja del chat de IA
    │   └── RedirectToLogin.razor       → redirige a /login desde rutas protegidas
    │
    ├── Models/                         → clases que describen los datos de la API
    │   ├── AuthModels.cs               → usuario, login, registro y perfil
    │   ├── CommunityModels.cs          → comentarios y contadores
    │   ├── EmailModels.cs              → newsletter y contacto
    │   ├── IaModels.cs                 → chat con la IA
    │   └── GameData.cs                 → datos fijos de juegos, categorías y posts
    │
    ├── Services/                       → lógica de acceso a la API y a la sesión
    │   ├── SessionState.cs             → token + usuario (memoria y localStorage)
    │   ├── BrowserStorage.cs           → acceso a localStorage desde C#
    │   ├── SessionAuthenticationStateProvider.cs → dice a Blazor quién es el usuario
    │   ├── ApiAuthorizationHandler.cs  → agrega el token a cada petición
    │   ├── ApiErrors.cs                → convierte errores de la API en mensajes
    │   ├── AuthService.cs              → login, registro y logout
    │   ├── ProfileService.cs
    │   ├── CommunityService.cs
    │   ├── IaService.cs
    │   ├── ContactService.cs
    │   └── VisitService.cs
    │
    └── wwwroot/                        → archivos públicos
        ├── index.html                  → página base (carga Blazor y Tailwind)
        ├── appsettings.json            → URL de la API
        └── css/app.css                 → animaciones propias
```

---

## 🔍 Cómo funciona por dentro

### Sesión y autenticación

1. Al iniciar sesión, la API devuelve un **JWT** y los datos básicos del usuario.
2. `SessionState` los guarda en memoria y en el `localStorage` (claves `token` y `user`), así la sesión **sobrevive a recargar la página**.
3. `ApiAuthorizationHandler` agrega `Authorization: Bearer <token>` a **todas** las peticiones. Si la API responde `401` con una sesión iniciada (token vencido), cierra la sesión automáticamente.
4. `SessionAuthenticationStateProvider` le informa a Blazor quién es el usuario. Con eso, `AuthorizeRouteView` en `App.razor` bloquea las páginas `[Authorize]` y redirige a `/login`.
5. El registro no devuelve token, así que después de registrarte el front inicia sesión solo.

### Errores de la API

El backend usa **Problem Details (RFC 9457)**: el mensaje del error viene en el campo `title` (no en `message`). `ApiErrors` lo lee y además traduce el `429` (rate limiting) a un mensaje claro.

### Imágenes de los comentarios

La API las sirve en `/uploads/...`. El front completa la dirección con `ApiBaseUrl`. Antes de enviarlas valida el tipo (JPG/PNG) y el tamaño (10 MB), y las manda como `multipart/form-data`.

### Animaciones sin JavaScript

- **Aparición al hacer scroll** (`FadeIn`): animación CSS con `animation-timeline: view()`. Los navegadores que no la soportan muestran una animación normal al cargar.
- **Parallax del Hero:** `background-attachment: fixed` (`bg-fixed`).
- **Chat de IA anclado abajo:** `flex-direction: column-reverse`.

### Datos que se guardan en el navegador

| Clave (`localStorage`) | Contenido |
| ---------------------- | --------- |
| `token` | JWT de la sesión |
| `user` | Datos básicos del usuario (JSON) |
| `lastVisit` | Momento de la última visita contada (una cada 5 minutos por navegador) |

---

## 🔧 Backend: lo que necesita configurado

El front solo es la interfaz; casi todo depende del backend. Para que funcione completo, la API necesita:

| Necesita | Para qué | Cómo |
| -------- | -------- | ---- |
| `Firebase:ProjectId` y `firebase-credentials.json` | Base de datos (Firestore) | En `RinconIndie.Api/appsettings.json` y el archivo en la carpeta `RinconIndie.Api` |
| `Jwt:Secret` | Firmar los tokens de sesión | `dotnet user-secrets` |
| `Email:User` y `Email:Password` | Contacto y Newsletter | `dotnet user-secrets` (contraseña de aplicación de Gmail) |
| `Gemini:ApiKey` | Chat con la IA | `dotnet user-secrets` (clave de Google AI Studio) |
| CORS | Que el navegador permita al front llamar a la API | Política `Front` en `Program.cs` del backend (acepta cualquier `localhost`) |

Ejemplo de configuración de secretos (desde la carpeta del backend):

```powershell
dotnet user-secrets init --project RinconIndie.Api

# Clave de firma del JWT (se genera aleatoria)
$bytes = New-Object byte[] 64
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:Secret" ([Convert]::ToBase64String($bytes)) --project RinconIndie.Api

# Correo y IA
dotnet user-secrets set "Email:User" "tu-correo@gmail.com" --project RinconIndie.Api
dotnet user-secrets set "Email:Password" "CONTRASEÑA-DE-APLICACION" --project RinconIndie.Api
dotnet user-secrets set "Gemini:ApiKey" "TU-CLAVE-DE-GEMINI" --project RinconIndie.Api
```

Después de cambiar secretos, **reinicia la API**.

### Límites de peticiones (Rate Limiting)

El backend limita las peticiones por IP. Si te pasas, el front muestra "Demasiadas solicitudes. Espera un momento…":

| Grupo | Límite |
| ----- | ------ |
| Registro y login | 5 por 5 minutos |
| Email (contacto y newsletter) | 5 por 5 minutos |
| Chat con la IA | 10 por minuto |
| Comentarios | 10 por minuto |
| Global | 100 por minuto |

---

## 🔄 Equivalencias con el front de React

Este proyecto es la adaptación a Blazor de un front hecho con React + Vite. Dónde quedó cada pieza:

| En React | En Blazor |
| -------- | --------- |
| `App.jsx` (rutas) y `ProtectedRoute.jsx` | `App.razor` + `@attribute [Authorize]` + `Components/RedirectToLogin.razor` |
| `context/AuthContext.jsx` | `Services/SessionState.cs`, `AuthService.cs` y `SessionAuthenticationStateProvider.cs` |
| `config/api.js` + Axios | `wwwroot/appsettings.json` + `HttpClient` con `ApiAuthorizationHandler` |
| `pages/*Page.jsx` | `Pages/*.razor` |
| `Navigation.jsx` y `Footer.jsx` | `Layout/Navigation.razor` y `Layout/Footer.razor` |
| `Hero`, `FeaturedGames`, `Categories`, `RecentPosts`, `Stats`, `Newsletter` | Componentes con el mismo nombre en `Components/` |
| `FadeInOnScroll.jsx` | `Components/FadeIn.razor` + animaciones en `wwwroot/css/app.css` |
| `data/gameData.js` | `Models/GameData.cs` |
| `lucide-react` | `Components/Icon.razor` |
| Tailwind (`className`) | Las mismas clases, en el atributo `class` |

**No se portó, a propósito:**
- `AntiCopyWrapper.jsx`, que bloqueaba `F12`, copiar y el clic derecho. Se descartó para poder depurar y hacer pruebas de software.
- Electron, Docker, Vercel y el ofuscador de código: eran empaquetado de React y no aplican en Blazor.

---

## ➕ Cómo agregar una página nueva

1. **Crea la página** en `Pages/`. La ruta se define dentro del propio archivo:

   ```razor
   @page "/mi-ruta"
   @attribute [Authorize]        @* quítalo si la página debe ser pública *@

   <PageTitle>Mi página - El Rincon Indie</PageTitle>

   <div class="pt-20 min-h-screen bg-gray-900 text-white">
       <h1 class="text-4xl font-bold">Hola</h1>
   </div>
   ```

   El `pt-20` deja espacio para la barra superior, que es fija.

2. **Si necesita datos de la API**, crea en `Models/` las clases que describen el JSON, y en `Services/` un servicio que use `HttpClient` (siguiendo el patrón de `ProfileService.cs`). Los errores se convierten en mensajes con `ApiErrors.ReadAsync(...)`.

3. **Registra el servicio** en `Program.cs`:

   ```csharp
   builder.Services.AddScoped<MiServicio>();
   ```

4. **Agrega el enlace** en la barra: en `Layout/Navigation.razor`, dentro de `@code`, añade una línea a `PublicItems` o `ProtectedItems`:

   ```csharp
   new("Mi página", "/mi-ruta"),
   ```

5. **Iconos:** se usan con `<Icon Name="Star" Class="h-4 w-4" />`. Los disponibles están en el diccionario de `Components/Icon.razor`. Si necesitas otro, agrega su SVG ahí.

---

## ⌨️ Comandos útiles

Todos desde `RinconIndie.Web`:

| Comando | Qué hace |
| ------- | -------- |
| `dotnet run` | Compila y arranca el front en `http://localhost:5277` |
| `dotnet watch` | Igual, pero recompila y recarga solo al guardar cambios |
| `dotnet build` | Solo compila (útil para revisar errores) |
| `dotnet clean` | Borra los archivos compilados |
| `dotnet restore` | Descarga los paquetes NuGet |
| `dotnet list package` | Lista los paquetes instalados |
| `dotnet publish -c Release -o publish` | Genera los archivos finales en `publish/wwwroot` |
| `dotnet new gitignore` | Crea un `.gitignore` para proyectos .NET |

---

## 🩺 Solución de problemas

| Síntoma | Causa probable | Solución |
| ------- | -------------- | -------- |
| `Failed to fetch` en la consola | La API no está corriendo, el certificado no es de confianza o `ApiBaseUrl` es incorrecta | Arranca la API, ejecuta `dotnet dev-certs https --trust`, reinicia el navegador y revisa `wwwroot/appsettings.json` |
| `ERR_CONNECTION_REFUSED` al abrir la API | La API se cerró | Vuelve a ejecutar `dotnet run --project RinconIndie.Api --launch-profile https` |
| Error `500` al cargar el inicio (visitas) | Falta la configuración de Firebase en el backend | Revisa `Firebase:ProjectId` y `firebase-credentials.json`; mira el error en la terminal de la API |
| `IDX10703 … key length is zero` en la API | Falta `Jwt:Secret` | Configúralo con `dotnet user-secrets` y reinicia la API |
| "Hubo un error al enviar el correo" / "No se pudo enviar el mensaje" | Faltan `Email:User` y `Email:Password` en el backend | Configúralos y reinicia la API |
| El chat de IA responde con burbuja roja | Falta `Gemini:ApiKey` o no es válida | Genera una clave en Google AI Studio, guárdala y reinicia la API |
| "Demasiadas solicitudes" | Superaste el límite del backend | Espera un minuto |
| Pantalla en blanco | Error al cargar Blazor | Abre `F12` → **Consola** y revisa el error; prueba `Ctrl + F5` |
| Los estilos no cargan | Sin internet (Tailwind se descarga de un CDN) | Comprueba tu conexión |
| Cambios que no se ven | Caché del navegador o servidor con código viejo | Detén con `Ctrl + C`, ejecuta `dotnet run` y recarga con `Ctrl + F5` |
| Te desloguea al poco rato | El token del backend dura 30 minutos (`Jwt:ExpiresInMinutes`) | Vuelve a iniciar sesión |
| Algunas imágenes no cargan | Vienen de sitios externos (Steam, noticias) que pueden haber cambiado | Reemplaza la URL en `Models/GameData.cs` o en `Pages/News.razor` |
| `dotnet --version` muestra 9.x | El SDK 10 no está instalado o hay un `global.json` | Instala el SDK 10 y revisa `dotnet --list-sdks` |
| `dotnet add package` dice "no hay ninguna versión disponible" | Caché o configuración de NuGet, o un paquete que no soporta .NET 10 | `dotnet nuget locals http-cache --clear` y reintenta; si persiste, revisa la conexión o busca otro paquete |

---

## 📌 Pendiente antes de publicar

- [ ] **Tailwind compilado:** hoy se carga con el script de desarrollo (`cdn.tailwindcss.com`), que no está pensado para producción. Hay que reemplazarlo por un CSS compilado.
- [ ] **URL de la API** de producción en `wwwroot/appsettings.json`.
- [ ] **CORS de producción** en el backend: cambiar la política `Front` (que hoy acepta cualquier `localhost`) por el dominio real del front.
- [ ] **Hosting con reescritura a `index.html`:** al ser una SPA, el servidor debe devolver `index.html` para rutas como `/reviews`.
- [ ] Claves reales de **Gemini** y del **correo** en el entorno de producción.
- [ ] Volver a la página que se intentaba abrir después de iniciar sesión (hoy siempre lleva al inicio).
- [ ] Enlaces reales para las cuatro noticias pequeñas de `Pages/News.razor` (hoy solo la destacada tiene enlace).
- [ ] Conectar los botones decorativos (me gusta, responder, compartir, guardar) si se quieren como función real.

---

## 🔒 Seguridad

- ❌ **Nunca subas al repositorio** `firebase-credentials.json`, las contraseñas ni las API keys.
- ✅ En desarrollo, los secretos van en `dotnet user-secrets` (se guardan en tu carpeta de usuario, fuera del proyecto).
- ⚠️ Si una clave o contraseña se pegó en un chat, un correo o una captura, **considérala comprometida**: revócala y crea otra.
- El token JWT se guarda en `localStorage`, como en el front original. Es práctico, pero cualquier script que se ejecute en la página podría leerlo, así que conviene mantener las dependencias controladas.
- El front nunca envía el `userId` en las peticiones: la API lo toma del token.

---

## 🔗 Proyecto relacionado

- **Backend:** `Rincon_Indie_csharp-backend` (.NET 10, ASP.NET Core Minimal APIs, Firebase Firestore, JWT). Su documentación de endpoints está en `RinconIndie.Api/README.md`.
