#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/Cadastro.Api/Cadastro.Api.csproj", "src/Cadastro.Api/"]
COPY ["src/Cadastro.Application/Cadastro.Application.csproj", "src/Cadastro.Application/"]
COPY ["src/Cadastro.Infra.Data/Cadastro.Infra.Data.csproj", "src/Cadastro.Infra.Data/"]
COPY ["src/Cadastro.Domain/Cadastro.Domain.csproj", "src/Cadastro.Domain/"]
RUN dotnet restore "src/Cadastro.Api/Cadastro.Api.csproj"
COPY . .
WORKDIR "/src/src/Cadastro.Api"
RUN dotnet build "Cadastro.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Cadastro.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cadastro.Api.dll"]
