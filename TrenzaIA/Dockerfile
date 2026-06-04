# ── ETAPA 1: RUNTIME DE EJECUCIÓN ─────────────────────────────────────────────
# Usamos la imagen ligera de ASP.NET Core 8 para correr la aplicación final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# Render asigna dinámicamente un puerto a través de la variable de entorno PORT
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# ── ETAPA 2: COMPILACIÓN Y RESTAURACIÓN ───────────────────────────────────────
# Usamos el SDK completo de .NET 8 para compilar los subproyectos
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos los archivos de proyecto (.csproj) de cada capa para restaurar dependencias
COPY ["TrenzaIA.Api/TrenzaIA.Api.csproj", "TrenzaIA.Api/"]
COPY ["TrenzaIA.Application/TrenzaIA.Application.csproj", "TrenzaIA.Application/"]
COPY ["TrenzaIA.Infrastructure/TrenzaIA.Infrastructure.csproj", "TrenzaIA.Infrastructure/"]
COPY ["TrenzaIA.Domain/TrenzaIA.Domain.csproj", "TrenzaIA.Domain/"]

# Ejecutamos el restore de la solución aprovechando la caché de Docker
RUN dotnet restore "TrenzaIA.Api/TrenzaIA.Api.csproj"

# Copiamos el resto del código fuente de todas las capas al contenedor
COPY . .
WORKDIR "/src/TrenzaIA.Api"

# Compilamos el proyecto de la API en modo Release
RUN dotnet build "TrenzaIA.Api.csproj" -c Release -o /app/build

# ── ETAPA 3: PUBLICACIÓN DE ARTEFACTOS ────────────────────────────────────────
FROM build AS publish
RUN dotnet publish "TrenzaIA.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── ETAPA 4: IMAGEN FINAL DE PRODUCCIÓN ───────────────────────────────────────
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Definimos el punto de entrada para ejecutar tu API de C#
ENTRYPOINT ["dotnet", "TrenzaIA.Api.dll"]