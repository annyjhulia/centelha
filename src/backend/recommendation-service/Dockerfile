# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copia só o .csproj primeiro: o layer de restore só invalida quando as
# dependências mudam, não a cada alteração de código.
COPY ["RecommendationService.csproj", "./"]
RUN dotnet restore "RecommendationService.csproj"

COPY . .
RUN dotnet publish "RecommendationService.csproj" \
    -c Release -o /app/publish \
    --no-restore \
    -p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_gcServer=0

COPY --from=build /app/publish .

# Usuário não-root (UID 1654) já provido pela imagem oficial do .NET.
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "RecommendationService.dll"]
