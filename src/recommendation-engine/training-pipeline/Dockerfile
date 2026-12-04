# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copia só o .csproj primeiro: o layer de restore só invalida quando as
# dependências mudam, não a cada alteração de código.
COPY ["TrainingPipeline.csproj", "./"]
RUN dotnet restore "TrainingPipeline.csproj"

COPY . .
RUN dotnet publish "TrainingPipeline.csproj" \
    -c Release -o /app/publish \
    --no-restore \
    -p:UseAppHost=false

# ---------- runtime ----------
# Worker batch (roda e encerra): usa a imagem `runtime`, não `aspnet`,
# pois não expõe HTTP. Sem EXPOSE e sem healthcheck por isso.
FROM mcr.microsoft.com/dotnet/runtime:9.0-alpine AS runtime
WORKDIR /app

ENV DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_gcServer=0

COPY --from=build /app/publish .

# Usuário não-root (UID 1654) já provido pela imagem oficial do .NET.
USER $APP_UID

ENTRYPOINT ["dotnet", "TrainingPipeline.dll"]
