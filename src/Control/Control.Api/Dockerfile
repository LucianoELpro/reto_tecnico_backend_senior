# Se construye desde la raíz del repo: docker build -f src/Control/Control.Api/Dockerfile .

# ---------- Etapa 1: compilar con el SDK completo ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo los .csproj y las reglas comunes: si no cambian, Docker reutiliza la capa del restore.
# .editorconfig: mismas reglas del analizador que en local (TreatWarningsAsErrors).
COPY .editorconfig Directory.Build.props Directory.Packages.props ./
COPY src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj           src/BuildingBlocks/BuildingBlocks.Application/
COPY src/BuildingBlocks/BuildingBlocks.Web/BuildingBlocks.Web.csproj                           src/BuildingBlocks/BuildingBlocks.Web/
COPY src/BuildingBlocks/BuildingBlocks.Persistence/BuildingBlocks.Persistence.csproj           src/BuildingBlocks/BuildingBlocks.Persistence/
COPY src/BuildingBlocks/BuildingBlocks.Messaging.RabbitMq/BuildingBlocks.Messaging.RabbitMq.csproj src/BuildingBlocks/BuildingBlocks.Messaging.RabbitMq/
COPY src/Control/Control.Domain/Control.Domain.csproj                                           src/Control/Control.Domain/
COPY src/Control/Control.Application/Control.Application.csproj                                 src/Control/Control.Application/
COPY src/Control/Control.Infrastructure/Control.Infrastructure.csproj                           src/Control/Control.Infrastructure/
COPY src/Control/Control.Api/Control.Api.csproj                                                 src/Control/Control.Api/
RUN dotnet restore src/Control/Control.Api/Control.Api.csproj

COPY src/ src/
RUN dotnet publish src/Control/Control.Api/Control.Api.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: imagen final, solo el runtime de ASP.NET ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# Usuario sin privilegios que ya trae la imagen oficial (nunca root).
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Control.Api.dll"]
