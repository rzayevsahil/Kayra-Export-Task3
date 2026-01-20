# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/backend/shared/KayraExportTask3.Shared.Common/KayraExportTask3.Shared.Common.csproj", "src/backend/shared/KayraExportTask3.Shared.Common/"]
COPY ["src/backend/shared/KayraExportTask3.Shared.EventBus/KayraExportTask3.Shared.EventBus.csproj", "src/backend/shared/KayraExportTask3.Shared.EventBus/"]
COPY ["src/backend/services/product-service/KayraExportTask3.ProductService/KayraExportTask3.ProductService.csproj", "src/backend/services/product-service/KayraExportTask3.ProductService/"]
COPY ["src/backend/services/log-service/KayraExportTask3.LogService/KayraExportTask3.LogService.csproj", "src/backend/services/log-service/KayraExportTask3.LogService/"]

# Restore dependencies
RUN dotnet restore "src/backend/services/log-service/KayraExportTask3.LogService/KayraExportTask3.LogService.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/backend/services/log-service/KayraExportTask3.LogService"
RUN dotnet build "KayraExportTask3.LogService.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
WORKDIR "/src/src/backend/services/log-service/KayraExportTask3.LogService"
# Temporarily move Product Service appsettings files to avoid conflict during publish
RUN mkdir -p /tmp/product-appsettings && \
    mv /src/src/backend/services/product-service/KayraExportTask3.ProductService/appsettings.json /tmp/product-appsettings/ 2>/dev/null || true && \
    mv /src/src/backend/services/product-service/KayraExportTask3.ProductService/appsettings.Development.json /tmp/product-appsettings/ 2>/dev/null || true
RUN dotnet publish "KayraExportTask3.LogService.csproj" -c Release -o /app/publish /p:UseAppHost=false
# Restore Product Service appsettings files
RUN mv /tmp/product-appsettings/appsettings.json /src/src/backend/services/product-service/KayraExportTask3.ProductService/ 2>/dev/null || true && \
    mv /tmp/product-appsettings/appsettings.Development.json /src/src/backend/services/product-service/KayraExportTask3.ProductService/ 2>/dev/null || true

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

# Install wget for health checks
RUN apt-get update && apt-get install -y wget && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KayraExportTask3.LogService.dll"]
