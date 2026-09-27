# RinconIndie.Scripts — guía de ejecución

Proyecto de consola con utilidades de mantenimiento para Firestore y configuración de
seguridad. No es una API, se corre desde línea de comandos.

## Requisitos

1. `firebase-credentials.json` en `RinconIndie.Api/`.
2. Haber restaurado el proyecto al menos una vez: `dotnet restore`.

## Cómo ejecutar

```bash
dotnet run --project RinconIndie.Scripts -- <comando> [argumentos]
```

El `--` es obligatorio: sin él, `dotnet run` no pasa los argumentos al script. Si no
pasas ningún comando, se muestra la ayuda.

## Comandos

### `generate-jwt`

Genera un string aleatorio de 32 bytes en hex, para usar como `Jwt:Secret`.

```bash
dotnet run --project RinconIndie.Scripts -- generate-jwt
```

No necesita conexión a Firestore, corre de forma aislada. Guarda el resultado con:

```bash
dotnet user-secrets set "Jwt:Secret" "<el-valor-generado>" --project RinconIndie.Api
```

### `seed`

Crea 3 usuarios (con contraseñas hasheadas) y 3 comentarios asociados.

```bash
dotnet run --project RinconIndie.Scripts -- seed
```

| Username | Email | Género favorito | Password |
|---|---|---|---|
| `marcos92` | marcos.santana92@gmail.com | Roguelike | `clave123` |
| `diegorivera` | diegorivera.juegos@outlook.com | Indie | `clave456` |
| `lauramendoza` | laura_mendoza87@hotmail.com | Plataformas | `clave789` |

No valida si los usuarios ya existen — correrlo dos veces duplica los datos. Usa
`clear-database` antes si quieres empezar de cero.

### `set-visit-count <número>`

Fija el contador global de visitas (por defecto 50 si no se pasa número).

```bash
dotnet run --project RinconIndie.Scripts -- set-visit-count 1000
dotnet run --project RinconIndie.Scripts -- set-visit-count   # usa 50
```

Sobreescribe el valor actual, no es un incremento.

### `clear-database`

Borra todos los documentos de `users`, `comments` y `visits`. Pide confirmación:

```bash
dotnet run --project RinconIndie.Scripts -- clear-database
```

```
⚠️  Esto va a borrar TODOS los documentos de: users, comments, visits
⚠️  Proyecto de Firestore: rincon-indie
Escribe 'si' para confirmar:
```

Cualquier respuesta distinta de `si` cancela la operación. Es irreversible una vez
confirmado. Firestore permite máximo 500 operaciones por batch; el script divide
automáticamente en chunks si hay más documentos que eso.

## Cómo funciona internamente

`generate-jwt` corre antes de construir el `Host` — no necesita Firestore ni DI. Los
demás comandos (`seed`, `set-visit-count`, `clear-database`) levantan un `Host` con el
mismo sistema de dependencias que la API (`AddInfrastructure`), lo que les da acceso a
`FirestoreDb`, los repositorios (`IUserRepository`, `ICommentRepository`,
`IVisitRepository`) y `IPasswordHasher`.

El `ContentRootPath` se resuelve con
`Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."))` para que
`appsettings.json` de Scripts se encuentre correctamente (está marcado como
`CopyToOutputDirectory: PreserveNewest`).

`appsettings.json` apunta las credenciales al proyecto `RinconIndie.Api` para no
duplicarlas:

```json
{
  "Firebase": {
    "ProjectId": "rincon-indie",
    "CredentialsFileName": "../RinconIndie.Api/firebase-credentials.json"
  }
}
```

Si mueves o renombras `firebase-credentials.json`, hay que actualizar esta ruta.

## Flujo típico

```bash
dotnet run --project RinconIndie.Scripts -- generate-jwt
# copiar el resultado y guardarlo con user-secrets

dotnet run --project RinconIndie.Scripts -- seed

# resetear todo si hace falta
dotnet run --project RinconIndie.Scripts -- clear-database
dotnet run --project RinconIndie.Scripts -- seed

dotnet run --project RinconIndie.Scripts -- set-visit-count 100
```

## Errores comunes

| Error | Causa | Solución |
|---|---|---|
| `No such file or directory` (credenciales) | Falta `firebase-credentials.json` o ruta mal configurada | Verificar que el archivo existe en `RinconIndie.Api/` y que `appsettings.json` apunta bien |
| `Firebase project ID not found` | Falta `Firebase:ProjectId` en configuración | Verificar `appsettings.json` de Scripts |
| `dotnet run` no ejecuta el script | Falta el `--` | Usar `dotnet run --project RinconIndie.Scripts -- <comando>` |
| Seed duplica datos | Se ejecutó `seed` más de una vez | Correr `clear-database` antes de `seed` |
