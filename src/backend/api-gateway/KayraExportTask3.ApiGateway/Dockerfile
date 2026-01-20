# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file
COPY ["src/backend/api-gateway/KayraExportTask3.ApiGateway/KayraExportTask3.ApiGateway.csproj", "src/backend/api-gateway/KayraExportTask3.ApiGateway/"]

# Restore dependencies
RUN dotnet restore "src/backend/api-gateway/KayraExportTask3.ApiGateway/KayraExportTask3.ApiGateway.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/backend/api-gateway/KayraExportTask3.ApiGateway"
RUN dotnet build "KayraExportTask3.ApiGateway.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "KayraExportTask3.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

# Install wget for health checks
RUN apt-get update && apt-get install -y wget && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KayraExportTask3.ApiGateway.dll"]
