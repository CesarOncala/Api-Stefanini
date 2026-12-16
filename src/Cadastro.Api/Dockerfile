# syntax=docker/dockerfile:1
# Build from the repository root:
#   docker build -f src/Cadastro.Api/Dockerfile -t cadastro-api .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, from the project files only, so this layer is cached until a dependency changes.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/Cadastro.Api/Cadastro.Api.csproj src/Cadastro.Api/
COPY src/Cadastro.Application/Cadastro.Application.csproj src/Cadastro.Application/
COPY src/Cadastro.Domain/Cadastro.Domain.csproj src/Cadastro.Domain/
COPY src/Cadastro.Infra.Data/Cadastro.Infra.Data.csproj src/Cadastro.Infra.Data/
COPY src/Cadastro.Infra.CrossCutting.IoC/Cadastro.Infra.CrossCutting.IoC.csproj src/Cadastro.Infra.CrossCutting.IoC/
RUN dotnet restore src/Cadastro.Api/Cadastro.Api.csproj

COPY src/ src/
RUN dotnet publish src/Cadastro.Api/Cadastro.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Non-root user shipped with the official .NET images.
USER $APP_UID
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Cadastro.Api.dll"]
