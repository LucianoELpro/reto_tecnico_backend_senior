# Se construye desde la raíz del repo: docker build -f src/Notificaciones/Notificaciones.Worker/Dockerfile .

# ---------- Etapa 1: compilar con el SDK completo ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo los .csproj y las reglas comunes: si no cambian, Docker reutiliza la capa del restore.
# .editorconfig: mismas reglas del analizador que en local (TreatWarningsAsErrors).
COPY .editorconfig Directory.Build.props Directory.Packages.props ./
COPY src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj               src/BuildingBlocks/BuildingBlocks.Application/
COPY src/BuildingBlocks/BuildingBlocks.Web/BuildingBlocks.Web.csproj                               src/BuildingBlocks/BuildingBlocks.Web/
COPY src/BuildingBlocks/BuildingBlocks.Persistence/BuildingBlocks.Persistence.csproj               src/BuildingBlocks/BuildingBlocks.Persistence/
COPY src/BuildingBlocks/BuildingBlocks.Messaging.RabbitMq/BuildingBlocks.Messaging.RabbitMq.csproj src/BuildingBlocks/BuildingBlocks.Messaging.RabbitMq/
COPY src/Notificaciones/Notificaciones.Domain/Notificaciones.Domain.csproj                         src/Notificaciones/Notificaciones.Domain/
COPY src/Notificaciones/Notificaciones.Application/Notificaciones.Application.csproj               src/Notificaciones/Notificaciones.Application/
COPY src/Notificaciones/Notificaciones.Infrastructure/Notificaciones.Infrastructure.csproj         src/Notificaciones/Notificaciones.Infrastructure/
COPY src/Notificaciones/Notificaciones.Worker/Notificaciones.Worker.csproj                         src/Notificaciones/Notificaciones.Worker/
RUN dotnet restore src/Notificaciones/Notificaciones.Worker/Notificaciones.Worker.csproj

COPY src/ src/
RUN dotnet publish src/Notificaciones/Notificaciones.Worker/Notificaciones.Worker.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: imagen final, solo el runtime de ASP.NET ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# Usuario sin privilegios que ya trae la imagen oficial (nunca root).
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Notificaciones.Worker.dll"]
