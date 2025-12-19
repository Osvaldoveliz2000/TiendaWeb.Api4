# TiendaWeb.Api Dockerfile (.NET 8)

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy csproj and restore
COPY TiendaWeb.Api.csproj ./
RUN dotnet restore "TiendaWeb.Api.csproj"

# copy everything else and publish
COPY . .
RUN dotnet publish "TiendaWeb.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TiendaWeb.Api.dll"]
