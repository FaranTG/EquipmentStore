FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS base
WORKDIR /app
RUN mkdir -p wwwroot/uploads && chown -R app:app wwwroot/uploads
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /src

COPY ["src/EquipmentStore.Shared/EquipmentStore.Shared.csproj", "src/EquipmentStore.Shared/"]
COPY ["src/EquipmentStore.Core/EquipmentStore.Core.csproj", "src/EquipmentStore.Core/"]
COPY ["src/EquipmentStore.Infrastructure/EquipmentStore.Infrastructure.csproj", "src/EquipmentStore.Infrastructure/"]
COPY ["src/EquipmentStore.Api/EquipmentStore.Api.csproj", "src/EquipmentStore.Api/"]

RUN dotnet restore "src/EquipmentStore.Api/EquipmentStore.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/EquipmentStore.Api/EquipmentStore.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EquipmentStore.Api.dll"]