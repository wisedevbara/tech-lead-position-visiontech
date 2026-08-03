# VisionTech C# API - Single-stage Dockerfile
# Uses .NET 8 SDK which includes both SDK and runtime

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS runtime
ARG BUILD_CONFIGURATION=Release
WORKDIR /app

# Install security updates and create non-root user
RUN apt-get update && \
    apt-get upgrade -y --no-install-recommends && \
    apt-get install -y --no-install-recommends wget && \
    rm -rf /var/lib/apt/lists/* && \
    useradd -m -s /bin/bash appuser

# Copy all source code
COPY src/ ./src/

# Restore packages first for better caching
WORKDIR /app/src/VisionTech.Api
RUN dotnet restore "VisionTech.Api.csproj"

# Publish the application
RUN dotnet publish "VisionTech.Api.csproj" \
    -c Release \
    -o /app/publish

# Copy published output
RUN cp -r /app/publish/* /app/ && \
    mkdir -p /app/Logs && \
    chown -R appuser:appuser /app

# Ensure runtime working dir points at the published DLLs
WORKDIR /app

# Environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_EnableWriteXorExit=0
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Health check
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD wget -qO- http://localhost:8080/api/health || exit 1

# Switch to non-root user
USER appuser

# Expose port
EXPOSE 8080

# Run application
ENTRYPOINT ["dotnet", "VisionTech.Api.dll"]
