# Se construye desde la raíz del repo: docker build -f src/Notificaciones/Notificaciones.Worker/Dockerfile . Lucho

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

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

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Notificaciones.Worker.dll"]
