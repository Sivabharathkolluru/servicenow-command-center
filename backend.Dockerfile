# ============================================================================
# STAGE 1: Build .NET Application
# ============================================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /build

# Copy project file
COPY ServiceNowCommandCenter.API.csproj ./

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY . .

# Build application
RUN dotnet build -c Release -o /build/output

# Publish
RUN dotnet publish -c Release -o /publish --no-build

# ============================================================================
# STAGE 2: Runtime Image
# ============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine

WORKDIR /app

# Install curl for health checks
RUN apk add --no-cache curl

# Copy published application from build stage
COPY --from=build /publish .

# Create non-root user for security
RUN addgroup -g 101 -S appuser && \
    adduser -S -D -H -u 101 -h /var/cache/app -s /sbin/nologin appuser

# Set permissions
RUN chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=5 \
    CMD curl -f http://localhost:8080/health || exit 1

# Start application
ENTRYPOINT ["dotnet", "ServiceNowCommandCenter.API.dll"]
