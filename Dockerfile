# Imagen de la API para Render (Web Service con runtime Docker).

# ---------- Etapa 1: compilar y publicar ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY TechZone.Api/TechZone.Api.csproj TechZone.Api/
RUN dotnet restore TechZone.Api/TechZone.Api.csproj
COPY . .
RUN dotnet publish TechZone.Api/TechZone.Api.csproj -c Release -o /app/publish --no-restore

# ---------- Etapa 2: imagen final solo con el runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Mismas variables que en Render: producción y puerto 10000.
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "TechZone.Api.dll"]
