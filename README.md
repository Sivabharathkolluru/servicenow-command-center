# ServiceNow IT Operations Command Center

A modern, enterprise-grade web application for IT Support Engineers, Service Desk, L2/L3 Engineers, Incident Managers, and Team Leads to manage incidents, monitor SLAs, and analyze team performance with AI-powered insights.

## 🎯 Key Features

- **Real-Time Incident Dashboard** - Live incident metrics with advanced filtering and search
- **SLA Monitoring** - Automated SLA tracking with color-coded alerts and countdown timers
- **AI-Powered Insights** - Intelligent incident summaries, root cause analysis, and duplicate detection
- **Team Performance Analytics** - Comprehensive workload distribution and engineer rankings
- **Change Calendar** - Visual calendar for maintenance windows and change tracking
- **Automated Reporting** - Daily reports exported to PDF/Excel with email delivery
- **Teams & Email Notifications** - Real-time alerts for critical incidents and SLA breaches
- **Role-Based Access Control** - Admin, Manager, Engineer, Read-Only permissions
- **Dark & Light Mode** - Windows 11 inspired Fluent UI design system

## 📋 Tech Stack

**Frontend:**
- React 19 with TypeScript
- Material UI & Tailwind CSS
- Chart.js for data visualization
- React Query for server state
- Redux Toolkit for app state
- SignalR for real-time updates

**Backend:**
- .NET 8 Web API
- Entity Framework Core
- JWT Authentication
- Azure AD Integration
- SignalR for WebSocket connections

**Database:**
- SQL Server or SQLite
- Entity Framework Core Migrations

**AI & Integrations:**
- OpenAI GPT-4 API
- ServiceNow REST API
- Microsoft Teams API
- SendGrid for Email
- Azure App Service

**Infrastructure:**
- Docker & Docker Compose
- GitHub Actions CI/CD
- Azure App Service
- Redis for Caching

## 📁 Project Structure

```
ServiceNowCommandCenter/
├── frontend/                          # React 19 SPA
│   ├── src/
│   │   ├── components/
│   │   │   ├── Dashboard/
│   │   │   │   ├── IncidentDashboard.tsx
│   │   │   │   ├── SLAMonitoring.tsx
│   │   │   │   ├── TeamPerformance.tsx
│   │   │   │   └── ChangeCalendar.tsx
│   │   │   ├── Incident/
│   │   │   │   ├── IncidentDetail.tsx
│   │   │   │   ├── IncidentForm.tsx
│   │   │   │   └── DuplicateDetection.tsx
│   │   │   ├── AI/
│   │   │   │   ├── IncidentSummary.tsx
│   │   │   │   ├── WorkNotesGenerator.tsx
│   │   │   │   └── ChatAssistant.tsx
│   │   │   ├── Shared/
│   │   │   │   ├── Navigation.tsx
│   │   │   │   ├── ThemeProvider.tsx
│   │   │   │   └── NotificationCenter.tsx
│   │   │   └── Reports/
│   │   │       ├── DailyReport.tsx
│   │   │       └── ReportExport.tsx
│   │   ├── hooks/
│   │   │   ├── useIncidents.ts
│   │   │   ├── useAuth.ts
│   │   │   └── useNotifications.ts
│   │   ├── services/
│   │   │   ├── serviceNowApi.ts
│   │   │   ├── commandCenterApi.ts
│   │   │   └── aiService.ts
│   │   ├── store/
│   │   │   ├── slices/
│   │   │   │   ├── incidentSlice.ts
│   │   │   │   ├── authSlice.ts
│   │   │   │   └── uiSlice.ts
│   │   │   └── store.ts
│   │   ├── theme/
│   │   │   ├── fluent-ui-theme.ts
│   │   │   ├── colors.ts
│   │   │   └── typography.ts
│   │   ├── types/
│   │   │   ├── incident.ts
│   │   │   ├── sla.ts
│   │   │   └── api.ts
│   │   ├── utils/
│   │   │   ├── formatters.ts
│   │   │   ├── validators.ts
│   │   │   └── errorHandler.ts
│   │   ├── App.tsx
│   │   └── main.tsx
│   ├── package.json
│   ├── tsconfig.json
│   ├── tailwind.config.ts
│   ├── vite.config.ts
│   └── Dockerfile
│
├── backend/                           # .NET 8 Web API
│   ├── ServiceNowCommandCenter.API/
│   │   ├── Controllers/
│   │   │   ├── IncidentController.cs
│   │   │   ├── SLAController.cs
│   │   │   ├── TeamPerformanceController.cs
│   │   │   ├── ChangeController.cs
│   │   │   ├── AIController.cs
│   │   │   └── ReportController.cs
│   │   ├── Services/
│   │   │   ├── ServiceNowService.cs
│   │   │   ├── AIService.cs
│   │   │   ├── SLACalculationService.cs
│   │   │   ├── DuplicateDetectionService.cs
│   │   │   ├── ReportGenerationService.cs
│   │   │   └── NotificationService.cs
│   │   ├── Hubs/
│   │   │   └── CommandCenterHub.cs
│   │   ├── Models/
│   │   │   ├── Incident.cs
│   │   │   ├── SLAMetric.cs
│   │   │   ├── TeamMember.cs
│   │   │   ├── Change.cs
│   │   │   └── User.cs
│   │   ├── Data/
│   │   │   ├── CommandCenterContext.cs
│   │   │   └── Migrations/
│   │   ├── Middleware/
│   │   │   ├── JwtMiddleware.cs
│   │   │   ├── ErrorHandlingMiddleware.cs
│   │   │   └── AuditLoggingMiddleware.cs
│   │   ├── Configuration/
│   │   │   ├── ServiceNowConfig.cs
│   │   │   ├── AIConfig.cs
│   │   │   └── NotificationConfig.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Dockerfile
│   │   └── ServiceNowCommandCenter.API.csproj
│   │
│   └── ServiceNowCommandCenter.Tests/
│       ├── ServiceTests/
│       ├── ControllerTests/
│       └── IntegrationTests/
│
├── database/
│   ├── schema.sql
│   ├── seedData.sql
│   └── migrations/
│
├── docker-compose.yml
├── .github/
│   └── workflows/
│       ├── ci.yml
│       └── deploy.yml
│
└── docs/
    ├── API_DOCUMENTATION.md
    ├── DEPLOYMENT.md
    ├── ARCHITECTURE.md
    ├── CONTRIBUTING.md
    └── SERVICENOW_SETUP.md
```

## 🚀 Quick Start

### Prerequisites
- Node.js 18+
- .NET 8 SDK
- Docker & Docker Compose
- SQL Server 2019+ or SQLite
- ServiceNow instance with REST API access
- OpenAI API key

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on `http://localhost:5173`

### Backend Setup

```bash
cd backend/ServiceNowCommandCenter.API
dotnet restore
dotnet ef database update
dotnet run
```

Backend API runs on `http://localhost:5000`

### Docker Compose (Full Stack)

```bash
docker-compose up -d
```

This starts:
- React frontend on port 3000
- .NET API on port 5000
- SQL Server on port 1433
- Redis on port 6379

## 🔐 Environment Variables

Create `.env` files in respective directories:

**Frontend (.env)**
```
VITE_API_URL=http://localhost:5000
VITE_SERVICENOW_INSTANCE=https://your-instance.service-now.com
```

**Backend (appsettings.Development.json)**
```json
{
  "ServiceNow": {
    "InstanceUrl": "https://your-instance.service-now.com",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  },
  "OpenAI": {
    "ApiKey": "your-openai-key",
    "Model": "gpt-4"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CommandCenter;User Id=sa;Password=YourPassword;"
  },
  "Jwt": {
    "SecretKey": "your-very-long-secret-key-min-32-chars",
    "Issuer": "command-center",
    "Audience": "command-center-users",
    "ExpirationMinutes": 60
  }
}
```

## 📚 API Documentation

### Authentication
All API endpoints require JWT token in Authorization header:
```
Authorization: Bearer {token}
```

### Key Endpoints

**Incidents**
- `GET /api/incidents` - List incidents with filters
- `GET /api/incidents/{id}` - Get incident details
- `POST /api/incidents` - Create incident
- `PUT /api/incidents/{id}` - Update incident
- `GET /api/incidents/{id}/duplicates` - Find duplicate incidents

**SLA Monitoring**
- `GET /api/sla/metrics` - Get SLA metrics
- `GET /api/sla/{incidentId}/status` - Check SLA status
- `GET /api/sla/breached` - Get breached SLAs

**Team Performance**
- `GET /api/team/performance` - Team statistics
- `GET /api/team/members/{id}/metrics` - Member metrics
- `GET /api/team/leaderboard` - Engineer rankings

**AI Services**
- `POST /api/ai/incident-summary` - Generate incident summary
- `POST /api/ai/work-notes` - Generate work notes
- `POST /api/ai/find-duplicates` - Find duplicate incidents
- `POST /api/ai/chat` - AI chat assistant

**Reports**
- `GET /api/reports/daily` - Daily report
- `POST /api/reports/export` - Export to PDF/Excel

## 🎨 UI/UX Design

The application features a **Windows 11 Fluent UI** inspired design with:

- **Color Palette**: Cool blues, accent reds for alerts, neutral grays
- **Typography**: Segoe UI (Fluent standard) with clear hierarchy
- **Glassmorphism**: Frosted glass effect on cards and panels
- **Rounded Elements**: Consistent 8px border radius
- **Dark Mode**: OLED-optimized dark theme
- **Accessibility**: WCAG 2.1 AA compliant, high contrast modes

## 🔒 Security Features

- ✅ JWT Authentication with Azure AD integration
- ✅ Role-Based Access Control (RBAC)
- ✅ SQL Injection prevention with parameterized queries
- ✅ XSS protection with Content Security Policy
- ✅ CORS configured for trusted origins
- ✅ Rate limiting on API endpoints
- ✅ Audit logging for all data changes
- ✅ Encrypted sensitive data in database

## 🧪 Testing

```bash
# Frontend unit tests
cd frontend
npm run test

# Backend unit tests
cd backend/ServiceNowCommandCenter.API
dotnet test
```

## 📊 Performance Optimization

- Server-side pagination for large datasets
- Redis caching for frequently accessed data
- Lazy loading for incident details
- Image optimization with WebP
- Code splitting and tree shaking
- Database query optimization with indexes
- API response compression

## 📝 Logging & Monitoring

- Structured logging with Serilog (backend)
- Application Insights integration
- Real-time error tracking
- Performance monitoring
- Audit trail for compliance

## 🤝 Contributing

See [CONTRIBUTING.md](./docs/CONTRIBUTING.md) for guidelines.

## 📄 License

Proprietary - Internal Use Only

## 📞 Support & Documentation

- **API Docs**: See [API_DOCUMENTATION.md](./docs/API_DOCUMENTATION.md)
- **Deployment**: See [DEPLOYMENT.md](./docs/DEPLOYMENT.md)
- **Architecture**: See [ARCHITECTURE.md](./docs/ARCHITECTURE.md)
- **ServiceNow Setup**: See [SERVICENOW_SETUP.md](./docs/SERVICENOW_SETUP.md)

---

**Built with ❤️ for IT Operations Excellence**
