# 🐳 Despliegue con Docker — Rincón Indie API

Guía paso a paso para desplegar esta API en una **VM Linux** usando Docker con la estrategia de **secrets horneados**: la configuración de producción y las credenciales de Firebase van **dentro de la imagen**, así el arranque es un solo comando corto.

> 📌 **Archivos involucrados:** `Dockerfile` y `.dockerignore` en la raíz del repo.
> ⚠️ **Estrategia elegida:** la imagen contiene secretos (`appsettings.Production.json` + `firebase-credentials.json`). Ambos están **gitignoreados** (nunca llegan a GitHub), pero **NUNCA publiques esta imagen en Docker Hub** ni la compartas — contiene tus claves.
> 💡 Si algún día necesitas publicar la imagen, migra a la estrategia de secretos en runtime (env file + mount) — los cambios necesarios están anotados en el propio `Dockerfile`.

---

## 📋 Requisitos previos (VM Linux)

```bash
# Docker Engine instalado (Ubuntu/Debian):
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER   # cerrar sesión y volver a entrar para aplicar

# Verificar:
docker --version
docker info
```

---

## 🚀 Paso a paso

### 1️⃣ Llevar el proyecto a la VM

Copia el proyecto **completo tal cual** (así ya llevas tus secretos incluidos):

```bash
# Opción A: clonar en la VM y copiar los secretos desde tu PC
git clone https://github.com/ADBravo/Rincon_Indie_csharp.git
cd Rincon_Indie_csharp

# ⚠️ Estos 2 archivos NO están en el repo (gitignoreados) — cópialos a mano:
#   RinconIndie.Api/appsettings.Production.json   (config con claves)
#   RinconIndie.Api/firebase-credentials.json     (Service Account de Firebase)
# Ejemplo desde tu PC:
scp RinconIndie.Api/appsettings.Production.json RinconIndie.Api/firebase-credentials.json usuario@mi-vm:/ruta/Rincon_Indie_csharp/RinconIndie.Api/
```

```bash
# Opción B: copiar TODO el proyecto desde tu PC (incluye los secretos de una vez)
scp -r "Rincon_Indie_csharp" usuario@mi-vm:~/
```

> 📎 Si prefieres otra config (otro `ProjectId`, otro JWT secret, otro modelo), edita `RinconIndie.Api/appsettings.Production.json` **antes** de construir la imagen — después de horneada solo cambia con rebuild.

### 2️⃣ Construir la imagen

```bash
cd Rincon_Indie_csharp
docker build -t rinconindie-api:1.0 .
```

> 📎 El build es multi-etapa: compila en Release con el SDK y la imagen final solo lleva el runtime (más liviana).
> 📎 En este paso se hornean `appsettings.Production.json` y `firebase-credentials.json` dentro de la imagen.
> 📎 Sube el tag (`1.1`, `1.2`...) en cada despliegue nuevo.

### 3️⃣ Correr el contenedor (un solo comando)

```bash
docker run -d \
  --name rinconindie-api \
  --restart unless-stopped \
  -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads \
  rinconindie-api:1.0
```

| Flag | Para qué |
| ---- | -------- |
| `--restart unless-stopped` | La API se levanta sola si la VM se reinicia o el contenedor cae |
| `-p 8080:8080` | Puerto de la VM → puerto del contenedor (cambia el de la izq. si 8080 está ocupado) |
| `-v rinconindie_uploads:/app/uploads` | Las imágenes que suban los usuarios persisten fuera del contenedor. Al ser un **volumen nombrado vacío**, Docker copia automáticamente `img1.jpg` e `img2.jpg` (las del seed) en el primer arranque |

**Eso es todo** — la config, las claves y las credenciales de Firebase ya van dentro de la imagen.

### 4️⃣ Verificar que funciona

```bash
docker ps                              # debe aparecer Up
docker logs -f rinconindie-api         # debe decir: Now listening on: http://[::]:8080
curl http://localhost:8080/health      # 200 {"status":"Healthy","database":"Responsive",...}
curl -I http://localhost:8080/uploads/img1.jpg   # 200 image/jpeg
```

✅ Si `/health` responde `200`, Firestore está conectado y la API está lista.
❌ Si responde `500` → ver [Troubleshooting](#-troubleshooting).

---

## 🔄 Actualizar a una versión nueva

```bash
cd Rincon_Indie_csharp
git pull                               # (y copiar los secretos si cambiaron)
docker build -t rinconindie-api:1.1 .
docker rm -f rinconindie-api
docker run -d --name rinconindie-api --restart unless-stopped -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads rinconindie-api:1.1
```

> 📎 El volumen `rinconindie_uploads` se reutiliza entre versiones — las imágenes subidas por usuarios se conservan.
> 🧹 Limpieza periódica de imágenes viejas: `docker image prune -f`

## 🛠️ Comandos de operación diaria

| Acción | Comando |
| ------ | ------- |
| Ver logs en vivo | `docker logs -f rinconindie-api` |
| Reiniciar | `docker restart rinconindie-api` |
| Detener | `docker stop rinconindie-api` |
| Arrancar | `docker start rinconindie-api` |
| Estado / uso de recursos | `docker stats rinconindie-api` |
| Entrar al contenedor | `docker exec -it rinconindie-api sh` |
| Cambiar config (claves, modelo...) | Editar `appsettings.Production.json` → repetir sección "Actualizar" (rebuild + recreate) |

---

## 🔒 HTTPS (recomendado)

El contenedor sirve **HTTP** en el 8080; el TLS se termina en un reverse proxy delante:

```bash
# Ejemplo rápido con Caddy (TLS automático con Let's Encrypt):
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

> 📎 Para producción real, restringe `Cors:AllowedOrigins` en `appsettings.Production.json` a la URL de tu frontend (ej: `https://www.rinconindie.com`) — vacío permite cualquier origen. Luego rebuild.

---

## 🔥 Troubleshooting

| Síntoma | Causa probable | Solución |
| ------- | -------------- | -------- |
| `500` en `/health` + log `FileNotFoundException: appsettings.Production.json` | Copiaste el proyecto sin ese archivo antes del build | Copiarlo a `RinconIndie.Api/` y rebuild |
| `500` en `/health` + log `FileNotFoundException: firebase-credentials.json` | Ídem con las credenciales de Firebase | Copiarlo a `RinconIndie.Api/` y rebuild |
| `500` en `/health` + error de permisos/credenciales de Google | El JSON de Firebase es inválido o el Service Account no tiene acceso al project | Verificar el archivo y los permisos en la consola de Firebase |
| El contenedor arranca pero falla al guardar imágenes de comentarios | Volumen sin permisos de escritura | `docker exec -u root rinconindie-api chown -R $APP_UID /app/uploads` (o recrear el volumen) |
| `429 Too Many Requests` | Rate limiting activo (normal) — Fixed Window por IP | Esperar la ventana; no es error del despliegue |
| `docker: permission denied` al correr comandos | Tu usuario no está en el grupo docker | `sudo usermod -aG docker $USER` y re-login |
| Puerto 8080 ocupado | Otro servicio lo usa | Cambiar el mapeo: `-p 8090:8080` |
| La API no refleja cambios de código o de config | Se olvidó el rebuild | Repetir sección "Actualizar" completa |
| Arranque aborta mencionando `Gemini:Model` / `Jwt:Secret` | Falta una clave obligatoria en `appsettings.Production.json` | Completarla y rebuild (la config es obligatoria, sin defaults en código) |

---

## 🧯 Resumen ultra-rápido (chuleta)

```bash
# Primera vez (proyecto ya copiado a la VM con sus secretos):
cd Rincon_Indie_csharp
docker build -t rinconindie-api:1.0 .
docker run -d --name rinconindie-api --restart unless-stopped -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads rinconindie-api:1.0
curl http://localhost:8080/health

# Actualizar:
git pull && docker build -t rinconindie-api:X.Y . && docker rm -f rinconindie-api
docker run -d --name rinconindie-api --restart unless-stopped -p 8080:8080 \
  -v rinconindie_uploads:/app/uploads rinconindie-api:X.Y
```
