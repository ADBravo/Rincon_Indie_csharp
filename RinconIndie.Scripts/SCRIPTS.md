# 🔧 RinconIndie.Scripts — Guía de ejecución

Proyecto de consola con utilidades de mantenimiento para la base de datos de Firestore y configuración de seguridad. No es una API — se ejecuta directamente desde la línea de comandos.

---

## ⚙️ Requisitos previos

1. **Archivo de credenciales de Firebase** en `RinconIndie.Api/firebase-credentials.json`
2. El proyecto debe haber sido restaurado al menos una vez:

```bash
dotnet restore
```

---

## 🚀 Cómo ejecutar

La sintaxis general es:

```bash
dotnet run --project RinconIndie.Scripts -- <comando> [argumentos]
```

> ⚠️ El separador `--` es obligatorio. Sin él, `dotnet run` no pasa los argumentos al script.

Si no se pasa ningún comando, se muestra la ayuda:

```bash
dotnet run --project RinconIndie.Scripts
```

---

## 📋 Comandos disponibles

### 1. `generate-jwt` — Generar secret para JWT

Genera un string aleatorio de 32 bytes en formato hexadecimal, ideal para usar como `Jwt:Secret` en los user-secrets.

```bash
dotnet run --project RinconIndie.Scripts -- generate-jwt
```

**Salida:**

```
JWT_SECRET generado:

a1b2c3d4e5f6...  (64 caracteres hex)
```

> 📌 **No necesita conexión a Firestore** — este comando corre de forma aislada, sin levantar el contenedor de dependencias.
>
> 📌 Copia el resultado y guárdalo con:
> ```bash
> dotnet user-secrets set "Jwt:Secret" "<el-valor-generado>" --project RinconIndie.Api
> ```

---

### 2. `seed` — Poblar la base de datos

Crea datos de prueba en Firestore: **3 usuarios** con contraseñas hasheadas y **3 comentarios** asociados.

```bash
dotnet run --project RinconIndie.Scripts -- seed
```

**Usuarios creados:**

| Username       | Email                           | Género favorito |
| -------------- | ------------------------------- | --------------- |
| `marcos92`     | `marcos.santana92@gmail.com`    | Roguelike       |
| `diegorivera`  | `diegorivera.juegos@outlook.com`| Indie           |
| `lauramendoza` | `laura_mendoza87@hotmail.com`   | Plataformas     |

**Contraseñas de prueba:**
- `marcos92` → `clave123`
- `diegorivera` → `clave456`
- `lauramendoza` → `clave789`

**Salida esperada:**

```
✅ Usuarios creados: marcos.santana92@gmail.com, diegorivera.juegos@outlook.com, laura_mendoza87@hotmail.com
✅ Comentarios creados correctamente
```

> ⚠️ **No valida si los usuarios ya existen.** Si ejecutas `seed` dos veces, se duplicarán. Usa `clear-database` antes si quieres empezar de cero.

---

### 3. `set-visit-count <número>` — Fijar contador de visitas

Establece el contador global de visitas a un número específico. Si no se pasa número, usa `50` por defecto.

```bash
# Fijar a 1000
dotnet run --project RinconIndie.Scripts -- set-visit-count 1000

# Fijar al valor por defecto (50)
dotnet run --project RinconIndie.Scripts -- set-visit-count
```

**Salida esperada:**

```
✅ Contador actualizado a: 1000
```

> 📌 Sobreescribe el valor actual — no es un incremento, es un reemplazo directo.

---

### 4. `clear-database` — Limpiar todas las colecciones

Elimina **todos** los documentos de las colecciones `users`, `comments` y `visits`. Solicita confirmación antes de ejecutar.

```bash
dotnet run --project RinconIndie.Scripts -- clear-database
```

**Flujo:**

```
⚠️  Esto va a borrar TODOS los documentos de: users, comments, visits
⚠️  Proyecto de Firestore: rincon-indie
Escribe 'si' para confirmar: 
```

- Escribe `si` → se borran todos los documentos
- Cualquier otra cosa → se cancela la operación

**Salida esperada (tras confirmar):**

```
✅ users: 3 documento(s) eliminado(s)
✅ comments: 3 documento(s) eliminado(s)
✅ visits: 1 documento(s) eliminado(s)
✅ Base de datos limpiada correctamente
```

> 📌 **Este proceso es irreversible.** No hay forma de deshacerlo una vez confirmado.
>
> 📌 Firestore permite máximo 500 operaciones por batch. El script divide automáticamente en chunks si hay más de 500 documentos.

---

## 🏗️ Cómo funciona internamente

### Arquitectura del Program.cs

```
generate-jwt  ──→  Ejecución directa (sin DI, sin Firestore)
                      │
seed           ──→  ┌─ Contenedor DI (Host) ──→ Infrastructure ──→ Firestore
set-visit      ──→  │
clear-database ──→  └─
```

1. **`generate-jwt`** se ejecuta antes de construir el `Host` — no necesita conexión a Firestore ni dependencias.

2. **Los demás comandos** construyen un `Host` con el mismo sistema de dependencias que la API (`AddInfrastructure`), lo que les da acceso a:
   - `FirestoreDb` (conexión a Firebase)
   - `IUserRepository`, `ICommentRepository`, `IVisitRepository`
   - `IPasswordHasher` (BCrypt)

3. **El `ContentRootPath`** se resuelve con `Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."))` para que `appsettings.json` del proyecto Scripts se encuentre correctamente (está en `CopyToOutputDirectory: PreserveNewest`).

### Configuración (appsettings.json)

```json
{
  "Firebase": {
    "ProjectId": "rincon-indie",
    "CredentialsFileName": "../RinconIndie.Api/firebase-credentials.json"
  }
}
```

> 📌 Las credenciales de Firebase se apuntan al archivo del proyecto `RinconIndie.Api` — no hay duplicación. Si mueves o renombras `firebase-credentials.json`, también debes actualizar esta ruta.

---

## 🔄 Flujo típico de trabajo

```bash
# 1. Generar el JWT secret (la primera vez)
dotnet run --project RinconIndie.Scripts -- generate-jwt
# → Copiar el resultado y guardarlo con dotnet user-secrets

# 2. Poblar datos de prueba
dotnet run --project RinconIndie.Scripts -- seed

# 3. Si quieres resetear todo y empezar de cero
dotnet run --project RinconIndie.Scripts -- clear-database
dotnet run --project RinconIndie.Scripts -- seed

# 4. Ajustar el contador de visitas (opcional)
dotnet run --project RinconIndie.Scripts -- set-visit-count 100
```

---

## ⚠️ Errores comunes

| Error | Causa | Solución |
|-------|-------|----------|
| `No such file or directory` (credenciales) | Falta `firebase-credentials.json` o ruta mal configurada | Verificar que el archivo existe en `RinconIndie.Api/` y que `appsettings.json` apunta correctamente |
| `Firebase project ID not found` | Falta `Firebase:ProjectId` en configuración | Verificar el `appsettings.json` del proyecto Scripts |
| `dotnet run` no ejecuta el script | Falta el separador `--` | Usar: `dotnet run --project RinconIndie.Scripts -- <comando>` |
| Seed duplica datos | Se ejecutó `seed` más de una vez | Ejecutar `clear-database` antes de `seed` |
