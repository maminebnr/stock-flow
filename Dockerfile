# ---------- 1. Construction : l'image avec le SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Les .csproj d'abord : tant qu'ils ne changent pas, le restore reste en cache
COPY src/StockFlow.Domain/StockFlow.Domain.csproj src/StockFlow.Domain/
COPY src/StockFlow.Application/StockFlow.Application.csproj src/StockFlow.Application/
COPY src/StockFlow.Infrastructure/StockFlow.Infrastructure.csproj src/StockFlow.Infrastructure/
COPY src/StockFlow.Api/StockFlow.Api.csproj src/StockFlow.Api/
RUN dotnet restore src/StockFlow.Api/StockFlow.Api.csproj

COPY src/ src/
RUN dotnet publish src/StockFlow.Api/StockFlow.Api.csproj -c Release -o /app/publish --no-restore

# ---------- 2. Exécution : l'image légère ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Utilisateur sans privilèges, fourni par l'image
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "StockFlow.Api.dll"]