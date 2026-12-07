# Se construye desde la raíz del repo: docker build -f src/Control/Control.Api/Dockerfile . Lucho

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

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

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Control.Api.dll"]
