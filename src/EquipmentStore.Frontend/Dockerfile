FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /src

COPY ["src/EquipmentStore.Shared/EquipmentStore.Shared.csproj", "src/EquipmentStore.Shared/"]
COPY ["src/EquipmentStore.Frontend/EquipmentStore.Frontend.csproj", "src/EquipmentStore.Frontend/"]

RUN dotnet restore "src/EquipmentStore.Frontend/EquipmentStore.Frontend.csproj"

COPY src/ src/
RUN dotnet publish "src/EquipmentStore.Frontend/EquipmentStore.Frontend.csproj" -c Release -o /app/publish --no-restore

FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
COPY --from=build /app/publish/wwwroot .
COPY src/EquipmentStore.Frontend/nginx.conf /etc/nginx/nginx.conf
EXPOSE 80

ARG API_URL=http://localhost:5213
RUN printf '{"ApiBaseUrl":"%s"}' "$API_URL" > appsettings.json