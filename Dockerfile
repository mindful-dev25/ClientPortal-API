# Multi-stage build for ClientPortal-API (.NET 10).
# The runtime image runs as the non-root "app" user and listens on 8080 (ASPNETCORE_HTTP_PORTS).

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ClientPortal-API.csproj", "Directory.Build.props", "Directory.Packages.props", "global.json", "./"]
RUN dotnet restore "./ClientPortal-API.csproj"
COPY . .
RUN dotnet build "ClientPortal-API.csproj" -c Release -o /app/build --no-restore

FROM build AS publish
RUN dotnet publish "ClientPortal-API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClientPortal-API.dll"]
