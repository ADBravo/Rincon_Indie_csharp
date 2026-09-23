# syntax=docker/dockerfile:1

# =============================================================================
# Etapa 1 — Build: compila y publica la API con el SDK completo
# =============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1) Copiar SOLO los .csproj primero: así Docker cachea la capa de restore
#    y no re-instala paquetes NuGet cuando solo cambia el código C#.
COPY RinconIndie.Domain/RinconIndie.Domain.csproj RinconIndie.Domain/
COPY RinconIndie.Application/RinconIndie.Application.csproj RinconIndie.Application/
COPY RinconIndie.Infrastructure/RinconIndie.Infrastructure.csproj RinconIndie.Infrastructure/
COPY RinconIndie.Api/RinconIndie.Api.csproj RinconIndie.Api/
RUN dotnet restore RinconIndie.Api/RinconIndie.Api.csproj

# 2) Copiar el resto del código de los 4 proyectos (tests y scripts NO:
#    .dockerignore los excluye) y publicar en Release.
COPY RinconIndie.Domain/ RinconIndie.Domain/
COPY RinconIndie.Application/ RinconIndie.Application/
COPY RinconIndie.Infrastructure/ RinconIndie.Infrastructure/
COPY RinconIndie.Api/ RinconIndie.Api/
RUN dotnet publish RinconIndie.Api/RinconIndie.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# =============================================================================
# Etapa 2 — Runtime: imagen final liviana (solo ASP.NET Core, sin SDK)
# =============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copiar el resultado del publish y asignarlo al usuario sin privilegios
COPY --from=build --chown=$APP_UID /app/publish .

# Estrategia "secrets horneados" (VM personal, imagen nunca se publica):
# la config de producción (con ApiKey, JWT secret, email) y las credenciales
# de Firebase van DENTRO de la imagen — así el docker run es mínimo.
# ⚠️ appsettings.Production.json y firebase-credentials.json están
# gitignoreados: nunca llegan a GitHub, solo existen aquí y en la VM.
COPY --chown=$APP_UID RinconIndie.Api/appsettings.Production.json ./appsettings.Production.json
COPY --chown=$APP_UID RinconIndie.Api/firebase-credentials.json ./firebase-credentials.json

# Imágenes semilla que usa SeedDatabase (los comentarios de ejemplo las
# referencian como /uploads/img1.jpg e /uploads/img2.jpg). El .dockerignore
# deja pasar SOLO estas dos de toda la carpeta uploads.
# No va dentro de /app/publish porque dotnet publish no empaqueta contenido
# arbitrario del proyecto — se copian explícitamente.
COPY --from=build --chown=$APP_UID /src/RinconIndie.Api/uploads/img1.jpg /app/uploads/img1.jpg
COPY --from=build --chown=$APP_UID /src/RinconIndie.Api/uploads/img2.jpg /app/uploads/img2.jpg

# Carpeta donde FileStorageService guarda las imágenes subidas por usuarios.
# Se crea de antemano con dueño correcto para que funcione con un volumen:
#   -v rinconindie_uploads:/app/uploads
RUN mkdir -p /app/uploads && chown -R $APP_UID /app/uploads

# El contenedor escucha en 8080 (default de las imágenes .NET 8+).
# TLS/HTTPS se termina normalmente en un reverse proxy delante del contenedor.
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Correr como usuario no-root (UID 1654, incluido en la imagen oficial)
USER $APP_UID

ENTRYPOINT ["dotnet", "RinconIndie.Api.dll"]
