# ServiceNow Command Center - Architecture & Design

## 📐 System Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                       USER LAYER                                 │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐           │
│  │ Web Browser  │  │  Mobile App  │  │  Desktop    │           │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘           │
└─────────┼──────────────────┼──────────────────┼──────────────────┘
          │                  │                  │
          └──────────────────┼──────────────────┘
                             │
                    ┌────────▼────────┐
                    │  Load Balancer  │
                    │  (HTTPS/WSS)    │
                    └────────┬────────┘
          ┌─────────────────┼─────────────────┐
          │                 │                 │
    ┌─────▼──────┐   ┌─────▼──────┐  ┌──────▼──────┐
    │ Frontend    │   │   Backend  │  │  SignalR   │
    │ (React 19) │   │  (.NET 8)  │  │   Hub      │
    │ SPA        │   │   API      │  │            │
    └─────┬──────┘   └─────┬──────┘  └──────┬──────┘
          │                │                 │
          │    REST API    │    WebSocket    │
          │   /api/*       │    /hub/*       │
          │                │                 │
    ┌─────┴────────────────┴─────────────────┐
    │         API Gateway / Router            │
    │  - Authentication (JWT)                 │
    │  - Rate Limiting                        │
    │  - Request Logging                      │
    └─────┬─────────────────────────────────┘
          │
    ┌─────▼──────────────────────────────────┐
    │        .NET Web API Services            │
    │                                          │
    │  ┌──────────────────────────────────┐  │
    │  │  Incident Service                │  │
    │  │  SLA Service                     │  │
    │  │  Team Performance Service        │  │
    │  │  Change Service                  │  │
    │  │  AI Service                      │  │
    │  │  Notification Service            │  │
    │  └──────────────────────────────────┘  │
    └─────┬──────────────────────────────────┘
          │
    ┌─────┴──────────────┬──────────────┬──────────────┐
    │                    │              │              │
┌───▼────────┐  ┌──────┬▼────┐  ┌────┬▼──┐  ┌────┬▼───┐
│  SQL DB    │  │ Redis │Cache│  │ServiceNow API    │
│            │  │       │     │  │                  │
│ - Incident │  │       │     │  │ - OAuth          │
│ - SLA      │  │ Caching:    │  │ - REST API       │
│ - Team     │  │ - Metrics   │  │ - Data Sync      │
│ - Changes  │  │ - Sessions  │  │                  │
│ - Users    │  │ - Queries   │  │                  │
└────────────┘  └────────────┘  └──────────────────┘

                   ┌──────────────┐
                   │  OpenAI API  │
                   │  - GPT-4     │
                   │  - Embeddings│
                   └──────────────┘

         ┌────────────┬──────────────┬────────────┐
         │            │              │            │
    ┌────▼───┐   ┌────▼───┐  ┌────┬▼───┐   ┌───▼────┐
    │ Teams  │   │ Email  │  │ Slack    │   │ Teams  │
    │ Notif  │   │ SMTP   │  │ Webhooks │   │Events  │
    └────────┘   └────────┘  └──────────┘   └────────┘
```

---

## 🏗️ Layered Architecture

### Frontend Architecture

```
┌──────────────────────────────────────────────┐
│          Presentation Layer                   │
│  ┌──────────────────────────────────────┐   │
│  │  Pages & Routes                       │   │
│  │  - Dashboard, Incidents, Reports     │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  Smart Components                     │   │
│  │  - IncidentDashboard                  │   │
│  │  - SLAMonitoring                      │   │
│  │  - AIAssistant                        │   │
│  │  - TeamPerformance                    │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  UI Components (Shared)               │   │
│  │  - Buttons, Cards, Tables            │   │
│  │  - Forms, Modals, Dialogs            │   │
│  │  - Charts, Gauges, Progress          │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
┌──────────▼───────────────────────────────────┐
│     Business Logic Layer                      │
│  ┌──────────────────────────────────────┐   │
│  │  Redux Store                          │   │
│  │  - Authentication State               │   │
│  │  - UI State                          │   │
│  │  - App Settings                      │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  Custom Hooks                         │   │
│  │  - useIncidents                       │   │
│  │  - useAuth                            │   │
│  │  - useNotifications                   │   │
│  │  - useSLA                            │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
┌──────────▼───────────────────────────────────┐
│         Data Access Layer                     │
│  ┌──────────────────────────────────────┐   │
│  │  API Services                         │   │
│  │  - incidentService.ts                 │   │
│  │  - slaService.ts                      │   │
│  │  - authService.ts                     │   │
│  │  - aiService.ts                       │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  HTTP Client (Axios)                  │   │
│  │  - JWT Token Management              │   │
│  │  - Error Handling                    │   │
│  │  - Request/Response Logging          │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
           └──► REST API / WebSocket
```

### Backend Architecture

```
┌──────────────────────────────────────────────┐
│      Presentation Layer (Controllers)         │
│  ┌──────────────────────────────────────┐   │
│  │  Controllers                          │   │
│  │  - IncidentController                 │   │
│  │  - SLAController                      │   │
│  │  - TeamPerformanceController          │   │
│  │  - ChangeController                  │   │
│  │  - AIController                       │   │
│  │  - ReportController                   │   │
│  │  - AuthController                     │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  Middleware                           │   │
│  │  - JWT Authentication                │   │
│  │  - Error Handling                    │   │
│  │  - CORS                              │   │
│  │  - Rate Limiting                     │   │
│  │  - Request Logging                   │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
┌──────────▼───────────────────────────────────┐
│         Business Logic Layer                  │
│  ┌──────────────────────────────────────┐   │
│  │  Services                             │   │
│  │  - IIncidentService                   │   │
│  │  - ISLACalculationService             │   │
│  │  - ITeamPerformanceService            │   │
│  │  - IAIService                        │   │
│  │  - IServiceNowService                │   │
│  │  - INotificationService              │   │
│  │  - IReportGenerationService          │   │
│  │  - IAuthService                      │   │
│  │                                       │   │
│  │  Services contain:                    │   │
│  │  - Business rules                    │   │
│  │  - Data validation                   │   │
│  │  - External API calls               │   │
│  │  - Calculations                      │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
┌──────────▼───────────────────────────────────┐
│        Data Access Layer                      │
│  ┌──────────────────────────────────────┐   │
│  │  Entity Framework Core               │   │
│  │  - DbContext                          │   │
│  │  - Entities                          │   │
│  │  - Migrations                        │   │
│  │  - Specifications (for queries)      │   │
│  └──────────────────────────────────────┘   │
│                                              │
│  ┌──────────────────────────────────────┐   │
│  │  Repository Pattern (Optional)        │   │
│  │  - IRepository<T>                     │   │
│  │  - Generic CRUD operations           │   │
│  │  - Custom queries                    │   │
│  └──────────────────────────────────────┘   │
└──────────┬───────────────────────────────────┘
           │
       Database/Cache
```

---

## 📦 Technology Stack Details

### Frontend Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| Framework | React 19 | UI rendering |
| Language | TypeScript | Type safety |
| Styling | Tailwind CSS | Utility-first CSS |
| UI Components | Material UI | Pre-built components |
| State Management | Redux Toolkit | Global state |
| Data Fetching | React Query | Server state |
| Routing | React Router v6 | Page navigation |
| Real-time | SignalR Client | WebSocket communication |
| Charts | Recharts | Data visualization |
| HTTP Client | Axios | API requests |
| Build Tool | Vite | Fast bundling |

### Backend Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| Framework | ASP.NET Core 8 | Web API |
| Language | C# | Type-safe backend |
| ORM | Entity Framework Core | Database abstraction |
| Authentication | JWT + Azure AD | User authentication |
| Real-time | SignalR | WebSocket server |
| Caching | Redis | Session/data caching |
| Logging | Serilog | Structured logging |
| Validation | FluentValidation | Input validation |
| Serialization | Newtonsoft.Json | JSON handling |
| AI Integration | Azure OpenAI SDK | GPT-4 access |
| PDF Generation | iTextSharp | Report generation |
| Excel Export | ClosedXML | Spreadsheet export |

### Infrastructure

| Component | Technology | Version |
|-----------|-----------|---------|
| Database | SQL Server | 2019+ or SQLite |
| Cache | Redis | 7.0+ |
| Container | Docker | Latest |
| Orchestration | Docker Compose | 3.9+ |
| CI/CD | GitHub Actions | Built-in |
| Cloud | Azure App Service | Recommended |
| Container Registry | Azure ACR | Recommended |

---

## 🔄 Data Flow

### Incident Creation Flow

```
┌────────────┐
│  Frontend  │
│  (React)   │
└────┬───────┘
     │
     │ 1. POST /api/incidents
     │    (CreateIncidentDto)
     ▼
┌────────────────────┐
│ IncidentController │ (Presentation)
└────┬───────────────┘
     │
     │ 2. Validate request
     │    Check authorization
     ▼
┌────────────────────┐
│ IncidentService    │ (Business Logic)
└────┬───────────────┘
     │
     │ 3. Create Incident entity
     │    Initialize SLA metrics
     │    Generate incident number
     ▼
┌────────────────────┐
│ CommandCenterDB    │ (Data Access)
│ SaveChangesAsync() │
└────┬───────────────┘
     │
     │ 4. INSERT Incidents
     │    INSERT SLAMetrics
     ▼
┌────────────────────┐
│   SQL Server       │ (Persistence)
└────┬───────────────┘
     │
     │ 5. Async: Sync to ServiceNow
     │
     ▼
┌────────────────────┐
│ ServiceNowService  │
└────┬───────────────┘
     │
     │ 6. POST ServiceNow REST API
     │    /api/now/table/incident
     ▼
┌────────────────────┐
│  ServiceNow        │
│  Instance          │
└────────────────────┘

Response back to frontend:
┌────────────┐
│ API (200)  │◄────┐
│ IncidentDto│     │
└────┬───────┘     │
     │              │
     │ JSON Response
     │              │
     ▼              │
┌────────────┐     │
│  Frontend  │─────┘
│  Update UI │
└────────────┘
```

### SLA Monitoring Flow

```
Database ──┬──► SLA Calculation Service ──┬──► Redis Cache (5 min TTL)
           │                               │
           │                               └──► Frontend (REST API)
           │
           └──► SignalR Hub
                   │
                   └──► WebSocket
                       │
                       ├──► Dashboard (real-time)
                       ├──► SLA Monitoring page
                       └──► Notification System
```

### AI Analysis Flow

```
Incident Retrieved
       │
       ▼
┌──────────────────┐
│  AI Service      │
└────┬─────────────┘
     │
     ├─► 1. Generate Executive Summary
     │       Query: "Summarize this incident..."
     │       ▼
     │   GPT-4 API
     │
     ├─► 2. Identify Root Cause
     │       Query: "What's the root cause..."
     │       ▼
     │   GPT-4 API
     │
     ├─► 3. Suggest Resolution
     │       Query: "Recommend resolution..."
     │       ▼
     │   GPT-4 API
     │
     ├─► 4. Find Similar Incidents
     │       Embedding + Vector Search
     │       ▼
     │   Pinecone/Redis
     │
     └─► Store Results
             ▼
         AIInsights Table
             │
             ▼
         API Response
             │
             ▼
         Frontend Display
```

---

## 🔐 Security Architecture

### Authentication Flow

```
1. Login Request
   Username + Password
         │
         ▼
2. AuthController.Login()
         │
   ├─► Hash password
   ├─► Compare with stored hash
   └─► Validate MFA (if enabled)
         │
         ▼
3. Generate JWT Token
   ├─► User ID
   ├─► Username
   ├─► Roles/Claims
   ├─► Expiration (15-60 min)
   └─► Sign with secret key
         │
         ▼
4. Return JWT to Client
         │
         ▼
5. Client stores JWT (secure httpOnly cookie)
         │
         ▼
6. Client includes JWT in Authorization header
   Authorization: Bearer <token>
         │
         ▼
7. Middleware validates JWT
   ├─► Check signature
   ├─► Check expiration
   ├─► Verify issuer/audience
   └─► Extract claims
         │
         ▼
8. Route handler executes with User principal
```

### Authorization Flow

```
Request with JWT
       │
       ▼
┌──────────────────────────┐
│ AuthenticationMiddleware  │
│ - Validate JWT signature  │
│ - Verify expiration       │
└────┬─────────────────────┘
     │
     ▼
┌──────────────────────────┐
│ Authorization Attribute  │
│ [Authorize(Role="Admin")]│
└────┬─────────────────────┘
     │
     ├─► If authorized ──► Continue ──► Controller
     │
     └─► If not authorized ──► 403 Forbidden

Claims-based:
┌──────────────────┐
│ User Claims      │
├──────────────────┤
│ - Role: "Admin"  │
│ - Department: "IT"
│ - Level: 3       │
└──────────────────┘
     │
     ▼
┌──────────────────┐
│ Policy Handler   │
└────┬─────────────┘
     │
     ├─► Evaluate claims
     └─► Allow/Deny access
```

### Data Protection

```
Sensitive Data Handling:

Password:
  Plain Text ──► Hash (bcrypt) ──► Store in DB ──► Never transmit

ServiceNow Credentials:
  Config Files ──► Azure Key Vault ──► Environment Variables
  
JWT Secret:
  Generate strong ──► Store in Key Vault ──► Use for signing
  
Incident Data:
  DB (Encrypted) ──► TLS in Transit ──► Authorization check
```

---

## 📊 Database Design

### Entity Relationships

```
Users (1) ──────────────┐
                        │
                        │ created_by
                        │
Incidents (M) ◄─────────┘
    │
    ├─── (1:M) ──► SLAMetrics
    │
    ├─── (1:M) ──► WorkNotes
    │
    ├─── (1:M) ──► Attachments
    │
    └─── (M:1) ──► TeamMembers
             assigned_to
                        
TeamMembers (1)
    │
    ├─── (1:M) ──► Incidents
    │
    └─── (1:M) ──► PerformanceMetrics

Changes (M) ◄─── (M:1) ──► TeamMembers
    │
    └─── (1:M) ──► Incidents (related_changes)

AIInsights (M) ◄─── (M:1) ──── Incidents
```

### Indexing Strategy

```
High-Priority Indexes:

Incidents:
  - idx_Incidents_State (filtered queries)
  - idx_Incidents_Priority (dashboard)
  - idx_Incidents_CreatedDate (sorting)
  - idx_Incidents_State_Priority (composite)
  - idx_Incidents_AssignedTo (team views)

SLAMetrics:
  - idx_SLAMetrics_Status (SLA monitoring)
  - idx_SLAMetrics_IncidentId (joins)

WorkNotes:
  - idx_WorkNotes_IncidentId (incident history)
  - idx_WorkNotes_CreatedDate (chronological)

AuditLogs:
  - idx_AuditLogs_UserId (user activity)
  - idx_AuditLogs_CreatedDate (audit trail)
  - idx_AuditLogs_EntityType (type filtering)
```

---

## 🚀 Deployment Architecture

### Local Development
```
Developer Machine
├── Frontend (npm run dev)
├── Backend (dotnet run)
├── SQL Server Express
├── Redis Server
└── ServiceNow/OpenAI APIs (external)
```

### Docker Compose (Testing/Staging)
```
Docker Host
├── Frontend Container (Nginx)
├── API Container (.NET)
├── SQL Server Container
├── Redis Container
└── External Services (ServiceNow, OpenAI)
```

### Production (Azure)
```
Azure Resource Group
├── App Service
│   ├── Frontend Web App
│   ├── Backend API App
│   └── Deployment Slots
├── SQL Database (Managed)
├── Azure Cache for Redis
├── Azure KeyVault (Secrets)
├── Application Insights (Monitoring)
├── CDN (Static assets)
└── Front Door (Load balancing)
```

---

## 🔄 Caching Strategy

### Cache Layers

```
L1: Browser Cache
  ├─► CSS/JS bundles (long-lived, versioned)
  ├─► Images/media (long-lived)
  └─► HTML (no-cache)

L2: Redis Cache (Server-side)
  ├─► Incident metrics (5 minutes)
  ├─► Team statistics (10 minutes)
  ├─► SLA status (1 minute)
  ├─► Dashboard data (5 minutes)
  ├─► User sessions (configurable)
  └─► AI insights (24 hours)

L3: Database Query Cache
  ├─► Entity Framework 2nd level cache
  └─► Materialized views (expensive queries)

L4: CDN Cache
  ├─► Static assets
  └─► API responses (GET requests)
```

### Cache Invalidation

```
Event-driven Invalidation:

Incident Updated
  └──► Clear "incident:{id}" cache
  └──► Clear "incidents:list:*" cache
  └──► Clear "dashboard:metrics" cache
  └──► Publish SignalR update

Team Member Updated
  └──► Clear "team:member:{id}" cache
  └──► Clear "team:performance" cache
  └──► Clear "team:leaderboard" cache

SLA Breached
  └──► Clear SLA cache
  └──► Publish notification
```

---

## 📈 Scalability Considerations

### Horizontal Scaling

```
Load Balancer
    ├──► API Server 1
    ├──► API Server 2
    ├──► API Server 3
    └──► API Server N
         │
         ├──► Shared SQL Database
         ├──► Shared Redis Cache
         └──► Shared File Storage
```

### Performance Optimization

1. **Database**
   - Connection pooling
   - Query optimization
   - Index tuning
   - Partitioning large tables

2. **Caching**
   - Redis clustering
   - Cache warming
   - Intelligent invalidation

3. **API**
   - Response compression
   - Pagination
   - Partial responses (DTO projection)
   - Rate limiting

4. **Frontend**
   - Code splitting
   - Lazy loading
   - Image optimization
   - Service worker caching

---

## 📝 Summary

This architecture provides:

✅ **Scalability**: Horizontal scaling with load balancing  
✅ **Security**: JWT auth, role-based access, encrypted data  
✅ **Performance**: Multi-level caching, optimized queries  
✅ **Reliability**: Error handling, logging, health checks  
✅ **Maintainability**: Clean separation of concerns  
✅ **Monitoring**: Comprehensive logging and metrics  
✅ **Flexibility**: Multiple deployment options  

The system is production-ready and designed to handle enterprise workloads with high availability and disaster recovery capabilities.
