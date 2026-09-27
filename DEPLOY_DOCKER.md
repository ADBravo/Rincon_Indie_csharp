# Despliegue con Docker — Rincón Indie API

Esta guía asume una VM Linux con Docker y usa la estrategia de **secrets horneados**:
`appsettings.Production.json` y `firebase-credentials.json` se copian dentro de la imagen
antes del build, así el arranque queda en un solo `docker run`.

Ambos archivos están gitignoreados (no llegan a GitHub), pero eso significa que la imagen
resultante **contiene tus claves**. No la subas a Docker Hub ni la compartas. Si en algún
momento necesitas distribuir la imagen, hay que migrar a secrets en runtime (env file +
volume mount) — los cambios quedan anotados como comentarios en el propio `Dockerfile`.

## Requisitos

```bash
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER   # cerrar sesión y volver a entrar
```

## 1. Llevar el proyecto a la VM

`appsettings.Production.json` y `firebase-credentials.json` no están en el repo, así que
hay que copiarlos aparte. Dos formas:

```bash
# Clonar y copiar solo los secretos
git clone https://github.com/ADBravo/Rincon_Indie_csharp.git
cd Rincon_Indie_csharp
scp RinconIndie.Api/appsettings.Production.json RinconIndie.Api/firebase-credentials.json \
    usuario@mi-vm:/ruta/Rincon_Indie_csharp/RinconIndie.Api/

# O copiar todo el proyecto de una (los secretos van incluidos)
scp -r Rincon_Indie_csharp usuario@mi-vm:~/
```

Si necesitas otra config (`ProjectId`, JWT secret, modelo de IA), edita
`appsettings.Production.json` **antes** de construir la imagen — una vez horneada, cambiarla
implica rebuild.

## 2. Construir la imagen

```bash
docker build -t rinconindie-api:1.0 .
```

Build multi-etapa: compila en Release con el SDK, la imagen final solo lleva el runtime.
Los dos archivos de secretos quedan horneados aquí dentro. Sube el tag (`1.1`, `1.2`...) en
cada despliegue nuevo para poder identificar qué versión corre.

## 3. Correr el contenedor

```bash
docker run -d \
  --name rinconindie-api \
  --restart unless-stopped \
  -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads \
  rinconindie-api:1.0
```

- `--restart unless-stopped`: se levanta solo si la VM reinicia o el contenedor cae.
- `-p 8080:8080`: cambia el puerto de la izquierda si el 8080 ya está ocupado en la VM.
- `-v rinconindie_uploads:/app/uploads`: las imágenes que suban los usuarios persisten fuera
  del contenedor. Como el volumen arranca vacío, Docker copia automáticamente `img1.jpg` e
  `img2.jpg` (las del seed) en el primer arranque.

No hace falta nada más — config, JWT secret y credenciales de Firebase ya están dentro de
la imagen.

## 4. Verificar

```bash
docker ps                                        # debe aparecer "Up"
docker logs -f rinconindie-api                   # "Now listening on: http://[::]:8080"
curl http://localhost:8080/health                # 200 {"status":"Healthy",...}
curl -I http://localhost:8080/uploads/img1.jpg   # 200 image/jpeg
```

`/health` en 200 significa que Firestore está conectado y la API responde. Si da 500, revisa
la tabla de troubleshooting más abajo.

## Actualizar a una versión nueva

```bash
git pull                              # y copiar los secretos si cambiaron
docker build -t rinconindie-api:1.1 .
docker rm -f rinconindie-api
docker run -d --name rinconindie-api --restart unless-stopped -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads rinconindie-api:1.1
```

El volumen se reutiliza entre versiones, así que las imágenes subidas por usuarios no se
pierden. De vez en cuando conviene limpiar tags viejos con `docker image prune -f`.

## Operación diaria

| Acción | Comando |
|---|---|
| Logs en vivo | `docker logs -f rinconindie-api` |
| Reiniciar | `docker restart rinconindie-api` |
| Detener / arrancar | `docker stop` / `docker start rinconindie-api` |
| Uso de recursos | `docker stats rinconindie-api` |
| Entrar al contenedor | `docker exec -it rinconindie-api sh` |
| Cambiar config | Editar `appsettings.Production.json` → rebuild + recreate (sección "Actualizar") |

## HTTPS

El contenedor sirve HTTP en el 8080; el TLS se termina delante, con un reverse proxy. Ejemplo
con Caddy (certificados automáticos vía Let's Encrypt):

```bash
sudo apt install -y caddy
```

`/etc/caddy/Caddyfile`:

```
midominio.com {
    reverse_proxy localhost:8080
}
```

```bash
sudo systemctl reload caddy
```

Para producción, restringe `Cors:AllowedOrigins` en `appsettings.Production.json` a la URL
real del frontend (ej. `https://www.rinconindie.com`) — dejarlo vacío permite cualquier
origen. Rebuild después de cambiarlo.

## Troubleshooting

| Síntoma | Causa | Solución |
|---|---|---|
| 500 en `/health`, log `FileNotFoundException: appsettings.Production.json` | Faltó copiar el archivo antes del build | Copiarlo a `RinconIndie.Api/` y rebuild |
| 500 en `/health`, log `FileNotFoundException: firebase-credentials.json` | Igual, pero con las credenciales | Copiarlo y rebuild |
| 500 en `/health`, error de permisos de Google | Service Account inválido o sin acceso al proyecto | Verificar el JSON y permisos en la consola de Firebase |
| Falla al guardar imágenes de comentarios | Volumen sin permisos de escritura | `docker exec -u root rinconindie-api chown -R $APP_UID /app/uploads` (o recrear el volumen) |
| `429 Too Many Requests` | Rate limiting activo — es esperado | Esperar la ventana, no es un bug del despliegue |
| `docker: permission denied` | Tu usuario no está en el grupo `docker` | `sudo usermod -aG docker $USER` y re-login |
| Puerto 8080 ocupado | Otro servicio lo usa | Cambiar el mapeo, ej. `-p 8090:8080` |
| Cambios de código o config no se reflejan | Se olvidó el rebuild | Repetir "Actualizar" completo |
| Arranque aborta mencionando `Gemini:Model` o `Jwt:Secret` | Falta una clave obligatoria en `appsettings.Production.json` | Completarla y rebuild — la config es obligatoria, sin defaults en código |
