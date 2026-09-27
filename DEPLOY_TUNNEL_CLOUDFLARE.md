# Exponer la API local con un túnel de Cloudflare

Este documento registra cómo está expuesta la API de producción **hoy** y cuál es su
limitación principal. El despliegue definitivo (VM + Docker + dominio propio) está descrito
en [DEPLOY_DOCKER.md](DEPLOY_DOCKER.md); este túnel es una solución intermedia que permite
tener el backend vivo sin abrir puertos ni comprar dominio.

## Estado actual

| Pieza | Valor |
|---|---|
| API corriendo en | VM personal, Docker (`DEPLOY_DOCKER.md`), puerto 8080 |
| Expuesta vía | Túnel *quick* de Cloudflare (`cloudflared tunnel --url ...`) |
| URL pública | `https://reproduced-msie-documents-technical.trycloudflare.com` |
| Quién la consume | El frontend publicado en Netlify, vía `RinconIndie.Web/wwwroot/appsettings.Production.json` (commit `ae14f85`) |

## ⚠️ La URL es efímera — esto es lo importante

El comando `cloudflared tunnel --url <puerto>` (quick tunnel) genera un subdominio
**aleatorio y temporal** en `*.trycloudflare.com`. Esa URL:

- **Cambia cada vez que se reinicia el túnel** (reinicio de la VM, caída del proceso,
  actualización de `cloudflared`).
- No está garantizada: Cloudflare no ofrece SLA sobre `trycloudflare.com` (es un servicio de
  prueba).
- Cuando la URL rota, el frontend publicado sigue llamando a la vieja → **login, comentarios,
  IA, newsletter y visitas dejan de funcionar** hasta que se actualice
  `appsettings.Production.json` y se haga push (Netlify reconstruye solo).

El resto del sitio (pantallas con datos fijos: Reviews, Noticias, Guías) sigue funcionando
porque no toca la API.

### Cómo regenerar el túnel y reconectar el frontend

```bash
# 1. Levantar el túnel de nuevo (en la VM, con la API ya corriendo en :8080)
cloudflared tunnel --url http://localhost:8080
# → imprime la nueva URL https://<nuevo-subdominio>.trycloudflare.com

# 2. Actualizar el frontend con la nueva URL
# Editar RinconIndie.Web/wwwroot/appsettings.Production.json:
#   "ApiBaseUrl": "https://<nuevo-subdominio>.trycloudflare.com/"

# 3. Push → GitHub Actions redespliega Netlify automáticamente
git add RinconIndie.Web/wwwroot/appsettings.Production.json
git commit -m "Actualiza la URL del túnel de Cloudflare"
git push origin frontend
```

Si tu frontend está desplegado de otra forma, basta con cambiar `ApiBaseUrl` y republicar.

## Limitaciones adicionales del quick tunnel

| Limitación | Impacto |
|---|---|
| URL aleatoria no configurable | No sirve para dominio propio ni CORS fijo |
| Sin SLA ni garantía de disponibilidad | Solo para desarrollo/demos, no producción real |
| Sin credenciales: cualquiera con la URL puede usarla | Mitigado por el rate limiting y la auth JWT de la API, pero conviene no difundir la URL |
| Terminación TLS en Cloudflare, HTTP plano hacia el túnel | Aceptable para pruebas; en producción real conviene TLS de extremo a extremo |

## Alternativa estable (recomendada a futuro)

Si el frontend va a vivir en producción de verdad, hay dos caminos:

1. **Named tunnel de Cloudflare** (gratis, requiere dominio propio delegado a Cloudflare):
   `cloudflared tunnel create rincon-indie` + un registro DNS fijo
   (`api.rinconindie.com → el túnel`). La URL ya no rota y el paso "actualizar el frontend"
   desaparece.
2. **Despliegue tradicional** con dominio propio y reverse proxy (Caddy), según
   [DEPLOY_DOCKER.md](DEPLOY_DOCKER.md) § HTTPS.

En cualquiera de los dos casos, actualizar después `Cors:AllowedOrigins` del backend con el
dominio real del frontend (hoy vacío = cualquier origen).

Ver también la sección [HTTPS](DEPLOY_DOCKER.md#https) de la guía de Docker.

## Registro histórico

| Fecha | Evento |
|---|---|
| 2026-09-23 | Commit `ae14f85`: el frontend pasa a consumir el backend vía el túnel `reproduced-msie-documents-technical` |
| 2026-09 | Primera documentación del túnel y su rotación de URL |
