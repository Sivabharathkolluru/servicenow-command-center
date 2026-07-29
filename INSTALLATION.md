# ServiceNow Command Center - Installation Guide

## 🚀 Quick Start (5 Minutes)

### Option 1: Docker Compose (Recommended)

```bash
# Clone repository
git clone https://github.com/your-org/servicenow-command-center.git
cd servicenow-command-center

# Copy environment template
cp .env.example .env

# Edit configuration (change ServiceNow, OpenAI credentials)
nano .env

# Start all services
docker-compose up -d

# Check status
docker-compose ps

# View logs
docker-compose logs -f api
```

**Access the application:**
- Frontend: `http://localhost:3000`
- Backend API: `http://localhost:5000`
- API Docs: `http://localhost:5000/api/docs`
- Database UI: `http://localhost:8080` (admin/admin)
- Redis UI: `http://localhost:8081`

---

## 📦 Installation Methods

### Option 2: Local Development

#### Prerequisites

- **Node.js**: 18.0.0 or higher
- **npm**: 9.0.0 or higher
- **.NET 8 SDK**: Download from [dotnet.microsoft.com](https://dotnet.microsoft.com)
- **SQL Server Express**: Download from [microsoft.com](https://www.microsoft.com/sql-server/sql-server-downloads)
- **Redis**: Download from [redis.io](https://redis.io/download) or use WSL2 for Windows

#### Step 1: Clone Repository

```bash
git clone https://github.com/your-org/servicenow-command-center.git
cd servicenow-command-center
```

#### Step 2: Setup Frontend

```bash
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev

# Output:
#   VITE v5.0.0  ready in 245 ms
#   ➜  Local:   http://localhost:5173/
#   ➜  press h to show help
```

**Access:** `http://localhost:5173`

#### Step 3: Setup Backend

```bash
cd backend/ServiceNowCommandCenter.API

# Install NuGet packages
dotnet restore

# Create database
dotnet ef database update

# Output:
#   Applying migration '..._InitialCreate'.
#   Done. To undo this action, use 'ef migrations remove'.

# Run API
dotnet run

# Output:
#   Now listening on: https://localhost:7000
#   Now listening on: http://localhost:5000
```

**Access:** `http://localhost:5000`

#### Step 4: Test Installation

```bash
# Frontend health
curl http://localhost:5173

# Backend health
curl http://localhost:5000/health

# API endpoints
curl http://localhost:5000/api/incidents

# Expected: 401 Unauthorized (requires JWT token)
```

---

### Option 3: Docker Compose with Custom Configuration

```bash
# Build custom image
docker-compose build --no-cache

# Start with specific environment
docker-compose --env-file .env.production up -d

# Scale services
docker-compose up -d --scale api=3

# View specific service logs
docker-compose logs api
docker-compose logs sql-server
docker-compose logs redis
```

---

## ⚙️ Environment Configuration

### Create .env File

```bash
cp .env.example .env
```

### Essential Configuration

**ServiceNow Integration:**
```env
SERVICENOW_INSTANCE=https://dev12345.service-now.com
SERVICENOW_CLIENT_ID=your-oauth-client-id
SERVICENOW_CLIENT_SECRET=your-oauth-client-secret
```

**OpenAI (for AI features):**
```env
OPENAI_API_KEY=sk-...
```

**JWT Security:**
```bash
# Generate strong secret key
openssl rand -base64 32
# Then set in .env:
# JWT_SECRET_KEY=<generated-key>
```

**Database:**
```env
SQL_PASSWORD=YourPassword123!
```

**Redis:**
```env
REDIS_PASSWORD=redis123
```

### Configuration Precedence

1. Environment variables (.env file)
2. appsettings.{Environment}.json
3. appsettings.json
4. Default values in code

---

## 🔐 ServiceNow Integration Setup

### 1. Create OAuth Client in ServiceNow

**Steps:**

1. Login to ServiceNow instance
2. Navigate to **System OAuth** → **Application Registry**
3. Click **New** → **Create an OAuth API endpoint for external clients**
4. Fill in details:
   - **Name**: Command Center Integration
   - **Client ID**: Auto-generated
   - **Redirect URL**: `http://localhost:5000/callback` (dev) or `https://yourdomain.com/callback` (prod)

5. Save and copy **Client ID** and **Client Secret**

### 2. Configure in Application

**Backend (appsettings.json):**

```json
{
  "ServiceNow": {
    "InstanceUrl": "https://dev12345.service-now.com",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "ApiVersion": "v2"
  }
}
```

**Test Connection:**

```bash
curl -X GET http://localhost:5000/api/health/servicenow
# Expected: { "status": "Connected", "instance": "dev12345.service-now.com" }
```

### 3. Set Sync Frequency

**Backend (appsettings.json):**

```json
{
  "ServiceNow": {
    "SyncIntervalMinutes": 5,
    "MaxRecordsPerSync": 1000,
    "InitialSyncDays": 30
  }
}
```

---

## 🤖 OpenAI Integration Setup

### 1. Get API Key

1. Visit [openai.com/account/api-keys](https://openai.com/account/api-keys)
2. Create new API key
3. Copy and save securely

### 2. Configure in Application

**Environment:**

```env
OPENAI_API_KEY=sk-...
OPENAI_MODEL=gpt-4
OPENAI_TEMPERATURE=0.7
```

**Backend (appsettings.json):**

```json
{
  "OpenAI": {
    "ApiKey": "sk-...",
    "Model": "gpt-4",
    "Temperature": 0.7,
    "MaxTokens": 2000,
    "Timeout": 30000
  }
}
```

### 3. Test AI Features

```bash
# Generate incident summary
curl -X POST http://localhost:5000/api/ai/incident-summary \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{"incidentId": 1}'
```

---

## 🗄️ Database Setup

### SQL Server Express (Local)

```bash
# Windows Command Prompt
sqlcmd -S localhost\SQLEXPRESS -U sa -P YourPassword

# Create database
CREATE DATABASE CommandCenter;
GO
EXIT

# Run migrations
cd backend/ServiceNowCommandCenter.API
dotnet ef database update
```

### SQL Server in Docker

```bash
# Already configured in docker-compose.yml
# Database automatically created on startup
docker-compose logs sql-server | grep "created"
```

### Verify Installation

```sql
-- Connect to database
sqlcmd -S localhost -U sa -P YourPassword

-- Check tables
SELECT * FROM sys.tables;

-- Query incident count
SELECT COUNT(*) FROM Incidents;

-- Exit
EXIT
```

---

## 🧪 Verify Installation

### Frontend Checklist

```bash
✓ http://localhost:5173 loads
✓ Can see login page
✓ No console errors
✓ Images load correctly
✓ Responsive design works
```

### Backend Checklist

```bash
✓ http://localhost:5000/health returns 200 OK
✓ http://localhost:5000/api/docs shows Swagger
✓ Database connection working
✓ Redis connection working
✓ ServiceNow integration connected
✓ OpenAI API responding
```

### Full Stack Test

```bash
# 1. Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"demo","password":"demo123"}'

# 2. Get JWT token from response, use in next requests
TOKEN="eyJhbGc..."

# 3. Fetch incidents
curl -X GET http://localhost:5000/api/incidents \
  -H "Authorization: Bearer $TOKEN"

# 4. Check dashboard metrics
curl -X GET http://localhost:5000/api/incidents/metrics/dashboard \
  -H "Authorization: Bearer $TOKEN"
```

---

## 📊 Database Migrations

### Create New Migration

```bash
cd backend/ServiceNowCommandCenter.API

# Create migration
dotnet ef migrations add AddNewColumn

# Review migration in Migrations/ folder
# Modify if needed

# Apply migration
dotnet ef database update
```

### Rollback Migration

```bash
# Remove last migration
dotnet ef migrations remove

# Rollback to specific migration
dotnet ef database update PreviousMigrationName
```

---

## 🔧 Troubleshooting Installation

### Frontend Issues

#### Port already in use

```bash
# Kill process on port 5173
# Windows:
netstat -ano | findstr :5173
taskkill /PID <PID> /F

# macOS/Linux:
lsof -ti :5173 | xargs kill -9
```

#### Node modules issues

```bash
# Clear cache and reinstall
rm -rf node_modules package-lock.json
npm install
npm run dev
```

#### Vite build errors

```bash
# Clear Vite cache
rm -rf .vite

# Rebuild
npm run build
```

### Backend Issues

#### Port already in use

```bash
# Windows:
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# macOS/Linux:
lsof -ti :5000 | xargs kill -9
```

#### Database connection failed

```bash
# Check SQL Server running
# Windows:
sqlcmd -S localhost -U sa -P YourPassword -Q "SELECT 1"

# Check connection string in appsettings.json
# Verify SQL_PASSWORD in .env matches
```

#### Migrations failed

```bash
# Remove database and start fresh
dotnet ef database drop -f
dotnet ef database update
```

#### ServiceNow connection failed

```bash
# Verify credentials
# Test API call directly
curl -X GET https://instance.service-now.com/api/now/table/incident \
  -u "username:password" \
  -H "Accept: application/json"
```

### Docker Issues

#### Services won't start

```bash
# Check logs
docker-compose logs

# Remove and rebuild
docker-compose down -v
docker-compose build --no-cache
docker-compose up -d
```

#### Database still starting

```bash
# Wait for SQL Server to be ready
docker-compose exec sql-server /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P YourPassword -Q "SELECT 1"
```

#### Out of disk space

```bash
# Clean up Docker
docker system prune -a -f
docker volume prune -f

# Remove old images
docker image rm <image-id>
```

---

## 📚 Next Steps

1. **Configure ServiceNow**: Set up OAuth client and sync settings
2. **Add Users**: Create admin and engineer accounts
3. **Customize Settings**: Adjust SLA timeframes, notification rules
4. **Import Data**: Migrate existing incidents from ServiceNow
5. **Setup Monitoring**: Configure logging and alerts
6. **Deploy to Production**: Use deployment guide

---

## 🆘 Support

### Getting Help

1. Check logs: `docker-compose logs api`
2. Check documentation: See `DEPLOYMENT.md`
3. Check API docs: `http://localhost:5000/api/docs`
4. Open issue: Include error logs and configuration (without secrets)

### Performance Tips

1. **Database**: Add indexes for frequently filtered columns
2. **Caching**: Increase Redis TTL for stable data
3. **API**: Enable compression and pagination
4. **Frontend**: Use lazy loading and code splitting

### Security Checklist

- [ ] Changed JWT_SECRET_KEY from default
- [ ] Changed SQL_PASSWORD from default
- [ ] Changed REDIS_PASSWORD from default
- [ ] ServiceNow credentials stored in .env (not in code)
- [ ] OpenAI API key stored securely
- [ ] HTTPS enabled in production
- [ ] CORS configured for trusted origins only
- [ ] Database backups enabled

---

## 📝 Version Information

- **Frontend**: React 19
- **Backend**: .NET 8
- **Database**: SQL Server 2019+ or SQLite
- **Cache**: Redis 7.0+
- **Tested OS**: Windows 10/11, macOS 12+, Ubuntu 20.04+

---

## ✅ Installation Complete!

Your ServiceNow Command Center is now running. 

**Next:** Login with default credentials:
- Username: `admin`
- Password: `admin123`

**⚠️ Important**: Change default credentials immediately after first login.
