# Multi-stage build for ClientPortal-API (.NET 10).
# The assembly is still named ClientPortal-API.dll (the server's systemd unit runs it).
# The runtime image runs as the non-root "app" user and listens on 8080 (ASPNETCORE_HTTP_PORTS).

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Project files first, so the restore layer is cached until a dependency changes.
COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "./"]
COPY ["src/ClientPortal.Domain/ClientPortal.Domain.csproj", "src/ClientPortal.Domain/"]
COPY ["src/ClientPortal.Application/ClientPortal.Application.csproj", "src/ClientPortal.Application/"]
COPY ["src/ClientPortal.Infrastructure/ClientPortal.Infrastructure.csproj", "src/ClientPortal.Infrastructure/"]
COPY ["src/ClientPortal.Api/ClientPortal.Api.csproj", "src/ClientPortal.Api/"]
RUN dotnet restore "src/ClientPortal.Api/ClientPortal.Api.csproj"
COPY . .
RUN dotnet build "src/ClientPortal.Api/ClientPortal.Api.csproj" -c Release -o /app/build --no-restore

FROM build AS publish
RUN dotnet publish "src/ClientPortal.Api/ClientPortal.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClientPortal-API.dll"]
