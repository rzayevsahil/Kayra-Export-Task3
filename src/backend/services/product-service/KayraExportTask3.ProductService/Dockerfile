# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/backend/shared/KayraExportTask3.Shared.Common/KayraExportTask3.Shared.Common.csproj", "src/backend/shared/KayraExportTask3.Shared.Common/"]
COPY ["src/backend/shared/KayraExportTask3.Shared.EventBus/KayraExportTask3.Shared.EventBus.csproj", "src/backend/shared/KayraExportTask3.Shared.EventBus/"]
COPY ["src/backend/services/product-service/KayraExportTask3.ProductService/KayraExportTask3.ProductService.csproj", "src/backend/services/product-service/KayraExportTask3.ProductService/"]

# Restore dependencies
RUN dotnet restore "src/backend/services/product-service/KayraExportTask3.ProductService/KayraExportTask3.ProductService.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/backend/services/product-service/KayraExportTask3.ProductService"
RUN dotnet build "KayraExportTask3.ProductService.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "KayraExportTask3.ProductService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

# Install wget for health checks
RUN apt-get update && apt-get install -y wget && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KayraExportTask3.ProductService.dll"]
