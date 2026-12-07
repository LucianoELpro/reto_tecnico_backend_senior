# Se construye desde la raíz del repo: docker build -f src/Auth/Auth.Api/Dockerfile . Lucho

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY .editorconfig Directory.Build.props Directory.Packages.props ./
COPY src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj src/BuildingBlocks/BuildingBlocks.Application/
COPY src/BuildingBlocks/BuildingBlocks.Web/BuildingBlocks.Web.csproj                 src/BuildingBlocks/BuildingBlocks.Web/
COPY src/BuildingBlocks/BuildingBlocks.Persistence/BuildingBlocks.Persistence.csproj src/BuildingBlocks/BuildingBlocks.Persistence/
COPY src/Auth/Auth.Domain/Auth.Domain.csproj                                         src/Auth/Auth.Domain/
COPY src/Auth/Auth.Application/Auth.Application.csproj                               src/Auth/Auth.Application/
COPY src/Auth/Auth.Infrastructure/Auth.Infrastructure.csproj                         src/Auth/Auth.Infrastructure/
COPY src/Auth/Auth.Api/Auth.Api.csproj                                               src/Auth/Auth.Api/
RUN dotnet restore src/Auth/Auth.Api/Auth.Api.csproj

COPY src/ src/
RUN dotnet publish src/Auth/Auth.Api/Auth.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Auth.Api.dll"]
