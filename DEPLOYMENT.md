# ServiceNow Command Center - Deployment Guide

## 📋 Table of Contents

1. [Local Development Setup](#local-development-setup)
2. [Docker Deployment](#docker-deployment)
3. [Azure App Service Deployment](#azure-app-service-deployment)
4. [Database Setup](#database-setup)
5. [Environment Configuration](#environment-configuration)
6. [Security Considerations](#security-considerations)
7. [Monitoring & Logging](#monitoring--logging)
8. [Scaling & Performance](#scaling--performance)

---

## Local Development Setup

### Prerequisites

- Node.js 18+ or 20+
- .NET 8 SDK
- SQL Server 2019+ or SQL Server Express
- Redis 7.0+
- Git
- Visual Studio Code (recommended)

### Step 1: Clone Repository

```bash
git clone https://github.com/your-org/servicenow-command-center.git
cd servicenow-command-center
```

### Step 2: Environment Configuration

```bash
# Copy environment template
cp .env.example .env

# Edit with your values
nano .env
```

**Required values:**
- `SERVICENOW_INSTANCE`: Your ServiceNow instance URL
- `SERVICENOW_CLIENT_ID` & `SERVICENOW_CLIENT_SECRET`: OAuth credentials
- `OPENAI_API_KEY`: For AI features
- `JWT_SECRET_KEY`: Strong secret key (min 32 chars)

### Step 3: Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev
```

Frontend runs on `http://localhost:5173`

### Step 4: Backend Setup

```bash
cd backend/ServiceNowCommandCenter.API

# Restore packages
dotnet restore

# Update database
dotnet ef database update

# Start API
dotnet run
```

Backend API runs on `https://localhost:5001` or `http://localhost:5000`

### Step 5: Database Setup

**For SQL Server:**

```bash
# Login to SQL Server
sqlcmd -S localhost -U sa -P YourPassword

# Create database
CREATE DATABASE CommandCenter;
GO

# Exit
EXIT
```

Then run Entity Framework migrations:

```bash
cd backend/ServiceNowCommandCenter.API
dotnet ef database update
```

**For SQLite (Development):**

Update `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=CommandCenter.db"
  }
}
```

Then:

```bash
dotnet ef database update
```

### Step 6: Verify Installation

- Frontend: `http://localhost:5173` (Vite dev server)
- Backend: `http://localhost:5000/health`
- Swagger Docs: `http://localhost:5000/api/docs`
- Adminer (DB): `http://localhost:8080` (docker-compose only)

---

## Docker Deployment

### Quick Start with Docker Compose

```bash
# Copy environment file
cp .env.example .env

# Edit environment variables
nano .env

# Start all services
docker-compose up -d

# Check logs
docker-compose logs -f api

# Stop services
docker-compose down
```

**Services started:**
- Frontend: `http://localhost:3000`
- Backend API: `http://localhost:5000`
- SQL Server: `localhost:1433`
- Redis: `localhost:6379`
- Adminer (DB UI): `http://localhost:8080`
- Redis Commander: `http://localhost:8081`

### Verify Docker Services

```bash
# Check running containers
docker-compose ps

# View logs for specific service
docker-compose logs api

# Execute command in container
docker-compose exec api dotnet test

# Clean up (remove volumes)
docker-compose down -v
```

### Rebuild After Code Changes

```bash
# Rebuild image
docker-compose build --no-cache api

# Restart service
docker-compose up -d api
```

### Database Migration in Docker

```bash
# Run migrations in container
docker-compose exec api dotnet ef database update

# Seed data
docker-compose exec api dotnet ef database update --context CommandCenterContext
```

---

## Azure App Service Deployment

### Prerequisites

- Azure CLI installed
- Azure subscription
- Azure Container Registry (optional)
- Azure SQL Database or SQL Server VM

### Step 1: Create Azure Resources

```bash
# Login to Azure
az login

# Set variables
RESOURCE_GROUP="rg-command-center"
LOCATION="westus2"
APP_NAME="command-center-api"
SQL_SERVER="commandcenter-sql"
SQL_DB="CommandCenter"
APP_PLAN="plan-command-center"

# Create resource group
az group create \
  --name $RESOURCE_GROUP \
  --location $LOCATION

# Create SQL Server
az sql server create \
  --resource-group $RESOURCE_GROUP \
  --name $SQL_SERVER \
  --admin-user sqladmin \
  --admin-password YourPassword123!

# Create SQL Database
az sql db create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $SQL_DB \
  --sku Basic

# Create App Service Plan
az appservice plan create \
  --name $APP_PLAN \
  --resource-group $RESOURCE_GROUP \
  --sku B2 \
  --is-linux

# Create Web App (Backend)
az webapp create \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --plan $APP_PLAN \
  --runtime "DOTNETCORE|8.0"

# Create Web App (Frontend)
az webapp create \
  --name "$APP_NAME-frontend" \
  --resource-group $RESOURCE_GROUP \
  --plan $APP_PLAN \
  --runtime "NODE|18"
```

### Step 2: Configure Application Settings

```bash
# Backend Configuration
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_NAME \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="Server=tcp:$SQL_SERVER.database.windows.net,1433;Initial Catalog=$SQL_DB;Persist Security Info=False;User ID=sqladmin;Password=YourPassword123!;MultipleActiveResultSets=False;Encrypt=True;Connection Timeout=30;" \
    Jwt__SecretKey="your-long-secret-key-min-32-chars" \
    ServiceNow__InstanceUrl="https://your-instance.service-now.com" \
    ServiceNow__ClientId="your-client-id" \
    ServiceNow__ClientSecret="your-client-secret" \
    OpenAI__ApiKey="your-openai-key"
```

### Step 3: Deploy Application

**Using GitHub Actions:**

1. Create `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Deploy Backend
      uses: azure/webapps-deploy@v2
      with:
        app-name: command-center-api
        slot-name: production
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: ./backend/publish
    
    - name: Deploy Frontend
      uses: azure/webapps-deploy@v2
      with:
        app-name: command-center-api-frontend
        slot-name: production
        publish-profile: ${{ secrets.AZURE_WEBAPP_FRONTEND_PROFILE }}
        package: ./frontend/dist
```

2. Add publish profile to GitHub Secrets

**Manual Deployment:**

```bash
# Build and publish
cd backend/ServiceNowCommandCenter.API
dotnet publish -c Release -o ./publish

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name $APP_NAME \
  --src <zip-file-path>
```

### Step 4: Configure Custom Domain

```bash
# Add custom domain
az webapp config hostname add \
  --resource-group $RESOURCE_GROUP \
  --webapp-name $APP_NAME \
  --hostname api.yourdomain.com
```

---

## Database Setup

### SQL Server Schema

```sql
-- Create database
CREATE DATABASE CommandCenter;
GO

USE CommandCenter;
GO

-- Create tables (handled by Entity Framework migrations)
-- But for reference:

-- Incidents table
CREATE TABLE Incidents (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Number NVARCHAR(20) UNIQUE NOT NULL,
    ShortDescription NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX),
    Priority NVARCHAR(10) NOT NULL,
    State NVARCHAR(50) NOT NULL,
    AssignedTo NVARCHAR(256),
    CreatedDate DATETIME NOT NULL,
    UpdatedDate DATETIME NOT NULL,
    ResolvedDate DATETIME,
    INDEX idx_Priority (Priority),
    INDEX idx_State (State),
    INDEX idx_CreatedDate (CreatedDate)
);
GO

-- Create indexes for performance
CREATE INDEX idx_IncidentState ON Incidents(State);
CREATE INDEX idx_IncidentPriority ON Incidents(Priority);
CREATE INDEX idx_IncidentCreated ON Incidents(CreatedDate);
CREATE INDEX idx_IncidentNumber ON Incidents(Number);
```

### Database Backup & Restore

```bash
# Backup database
sqlcmd -S localhost -U sa -P Password \
  -Q "BACKUP DATABASE CommandCenter TO DISK='/var/opt/mssql/backup/CommandCenter_$(date +%Y%m%d_%H%M%S).bak'"

# Restore database
sqlcmd -S localhost -U sa -P Password \
  -Q "RESTORE DATABASE CommandCenter FROM DISK='/var/opt/mssql/backup/CommandCenter_20231215_120000.bak'"
```

---

## Environment Configuration

### appsettings.Production.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:commandcenter-sql.database.windows.net,1433;Initial Catalog=CommandCenter;Persist Security Info=False;User ID=sqladmin;Password=YourPassword123!;MultipleActiveResultSets=False;Encrypt=True;Connection Timeout=30;",
    "Redis": "redis.azure.com:6379"
  },
  "Jwt": {
    "SecretKey": "your-very-long-secret-key-min-32-characters-change-in-production",
    "Issuer": "command-center",
    "Audience": "command-center-users",
    "ExpirationMinutes": 60
  },
  "ServiceNow": {
    "InstanceUrl": "https://your-instance.service-now.com",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "Timeout": 30000
  },
  "OpenAI": {
    "ApiKey": "your-openai-api-key",
    "Model": "gpt-4",
    "Temperature": 0.7
  },
  "Frontend": {
    "Url": "https://yourdomain.com"
  }
}
```

### Vite Production Build

```bash
cd frontend

# Build for production
VITE_API_URL=https://api.yourdomain.com npm run build

# Output in dist/ directory
```

---

## Security Considerations

### 1. API Security

```csharp
// Enable CORS only for trusted origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", builder =>
    {
        builder
            .WithOrigins("https://yourdomain.com")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
```

### 2. JWT Token Configuration

- Use strong secret key (minimum 64 characters)
- Set appropriate expiration time (15-60 minutes)
- Implement refresh token rotation
- Use HTTPS/TLS only

### 3. SQL Injection Prevention

```csharp
// Use parameterized queries (done automatically by EF Core)
var incidents = await context.Incidents
    .Where(i => i.Priority == priority)  // Parameterized
    .ToListAsync();
```

### 4. CORS Configuration

```typescript
// Frontend - Only allow trusted API
const api = axios.create({
    baseURL: import.meta.env.VITE_API_URL,
    withCredentials: true
});
```

### 5. Secrets Management

Use Azure Key Vault for secrets:

```bash
# Add secret to Key Vault
az keyvault secret set \
  --vault-name command-center-kv \
  --name jwt-secret-key \
  --value "your-secret-key"

# Reference in app
ConnectionString: @Microsoft.KeyVault(SecretUri=https://command-center-kv.vault.azure.net/secrets/jwt-secret-key)
```

### 6. HTTPS Enforcement

```csharp
// In Program.cs
app.UseHttpsRedirection();

// Add HSTS
app.UseHsts();
```

---

## Monitoring & Logging

### Application Insights Integration

```csharp
// In Program.cs
builder.Services.AddApplicationInsightsTelemetry(
    builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]);
```

### Structured Logging

```csharp
using Serilog;

Log.Information("Incident {IncidentId} created", incidentId);
Log.Warning("SLA breach detected for {IncidentNumber}", incidentNumber);
Log.Error(exception, "Error processing incident");
```

### Health Checks

```bash
# Check API health
curl http://localhost:5000/health

# Expected response
{"status":"Healthy","checks":{"Database":"Healthy","Redis":"Healthy"}}
```

---

## Scaling & Performance

### Database Optimization

```sql
-- Add indexes for common queries
CREATE INDEX idx_IncidentState_Priority ON Incidents(State, Priority);
CREATE INDEX idx_IncidentAssignedTo ON Incidents(AssignedTo);

-- Enable statistics
UPDATE STATISTICS Incidents;
```

### Caching Strategy

```csharp
// Cache incident metrics for 5 minutes
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = connectionString;
    options.InstanceName = "CommandCenter:";
});

// Use caching
var key = $"incidents:metrics:{priority}";
var cached = await _cache.GetStringAsync(key);
```

### API Rate Limiting

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter(policyName: "fixed", options =>
    {
        options.PermitLimit = 100;
        options.Window = TimeSpan.FromMinutes(1);
    });
});
```

---

## Health Check Commands

```bash
# Frontend
curl http://localhost:3000/health

# Backend
curl http://localhost:5000/health

# Database (via API)
curl http://localhost:5000/api/health/database

# Redis (via API)
curl http://localhost:5000/api/health/cache
```

---

## Troubleshooting

### Database Connection Issues

```bash
# Test SQL Server connection
sqlcmd -S localhost -U sa -P YourPassword -Q "SELECT 1"

# Check connection string
# Verify server address, username, password
```

### Redis Connection Issues

```bash
# Test Redis connection
redis-cli ping

# Check configuration
# Verify host, port, password
```

### API not starting

```bash
# Check logs
dotnet run --verbosity=diagnostic

# Verify all dependencies
dotnet restore
```

### Frontend build issues

```bash
# Clear cache
rm -rf node_modules package-lock.json
npm install

# Rebuild
npm run build
```

---

## References

- [Azure App Service Documentation](https://docs.microsoft.com/azure/app-service/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [SignalR Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/)
- [Docker Best Practices](https://docs.docker.com/develop/dev-best-practices/)
