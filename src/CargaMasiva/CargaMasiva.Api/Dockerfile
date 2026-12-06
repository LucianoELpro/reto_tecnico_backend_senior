# Se construye desde la raíz del repo: docker build -f src/CargaMasiva/CargaMasiva.Api/Dockerfile .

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
COPY src/CargaMasiva/CargaMasiva.Domain/CargaMasiva.Domain.csproj                                   src/CargaMasiva/CargaMasiva.Domain/
COPY src/CargaMasiva/CargaMasiva.Application/CargaMasiva.Application.csproj                         src/CargaMasiva/CargaMasiva.Application/
COPY src/CargaMasiva/CargaMasiva.Infrastructure/CargaMasiva.Infrastructure.csproj                   src/CargaMasiva/CargaMasiva.Infrastructure/
COPY src/CargaMasiva/CargaMasiva.Api/CargaMasiva.Api.csproj                                         src/CargaMasiva/CargaMasiva.Api/
RUN dotnet restore src/CargaMasiva/CargaMasiva.Api/CargaMasiva.Api.csproj

COPY src/ src/
RUN dotnet publish src/CargaMasiva/CargaMasiva.Api/CargaMasiva.Api.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: imagen final, solo el runtime de ASP.NET ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# Usuario sin privilegios que ya trae la imagen oficial (nunca root).
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "CargaMasiva.Api.dll"]
