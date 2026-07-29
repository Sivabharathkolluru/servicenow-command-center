-- ============================================================================
-- ServiceNow Command Center Database Schema
-- SQL Server 2019+
-- ============================================================================

-- ============================================================================
-- USERS TABLE
-- ============================================================================
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(256) NOT NULL UNIQUE,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'Engineer',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    LastLoginDate DATETIME,
    LastPasswordChangeDate DATETIME
);

CREATE INDEX idx_Users_Email ON Users(Email);
CREATE INDEX idx_Users_Username ON Users(Username);
CREATE INDEX idx_Users_Role ON Users(Role);

-- ============================================================================
-- TEAM MEMBERS TABLE
-- ============================================================================
CREATE TABLE TeamMembers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    Role NVARCHAR(50) NOT NULL,
    AssignmentGroup NVARCHAR(100) NOT NULL,
    TicketsAssigned INT,
    TicketsResolved INT,
    AverageResolutionTime DECIMAL(10,2),
    SLAAchievementPercent DECIMAL(5,2),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    LastActivityDate DATETIME
);

CREATE INDEX idx_TeamMembers_Email ON TeamMembers(Email);
CREATE INDEX idx_TeamMembers_AssignmentGroup ON TeamMembers(AssignmentGroup);
CREATE INDEX idx_TeamMembers_IsActive ON TeamMembers(IsActive);

-- ============================================================================
-- INCIDENTS TABLE
-- ============================================================================
CREATE TABLE Incidents (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Number NVARCHAR(20) NOT NULL UNIQUE,
    ShortDescription NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX),
    Priority NVARCHAR(10) NOT NULL DEFAULT 'P4',
    State NVARCHAR(50) NOT NULL DEFAULT 'New',
    AssignedTo NVARCHAR(256),
    AssignmentGroupId INT REFERENCES TeamMembers(Id),
    ConfigurationItem NVARCHAR(500),
    Category NVARCHAR(100),
    SubCategory NVARCHAR(100),
    Caller NVARCHAR(256),
    ContactType NVARCHAR(50),
    SLAStatus NVARCHAR(20) NOT NULL DEFAULT 'At Risk',
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    ResolvedDate DATETIME,
    ClosedDate DATETIME,
    TicketCount INT DEFAULT 1,
    
    -- Relationships
    CreatedById INT,
    UpdatedById INT
);

CREATE INDEX idx_Incidents_Number ON Incidents(Number);
CREATE INDEX idx_Incidents_Priority ON Incidents(Priority);
CREATE INDEX idx_Incidents_State ON Incidents(State);
CREATE INDEX idx_Incidents_AssignmentGroupId ON Incidents(AssignmentGroupId);
CREATE INDEX idx_Incidents_Caller ON Incidents(Caller);
CREATE INDEX idx_Incidents_CreatedDate ON Incidents(CreatedDate);
CREATE INDEX idx_Incidents_SLAStatus ON Incidents(SLAStatus);
CREATE INDEX idx_Incidents_State_Priority ON Incidents(State, Priority);

-- ============================================================================
-- SLA METRICS TABLE
-- ============================================================================
CREATE TABLE SLAMetrics (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IncidentId INT NOT NULL REFERENCES Incidents(Id) ON DELETE CASCADE,
    SLAType NVARCHAR(50) NOT NULL,  -- 'Response', 'Resolution'
    Status NVARCHAR(20) NOT NULL DEFAULT 'On Track',  -- 'On Track', 'At Risk', 'Breached'
    TargetDateTime DATETIME NOT NULL,
    RemainingTime INT,  -- Minutes
    PercentageComplete INT DEFAULT 0,
    BreachedDateTime DATETIME,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT PK_SLAMetrics PRIMARY KEY (Id)
);

CREATE INDEX idx_SLAMetrics_IncidentId ON SLAMetrics(IncidentId);
CREATE INDEX idx_SLAMetrics_Status ON SLAMetrics(Status);
CREATE INDEX idx_SLAMetrics_SLAType ON SLAMetrics(SLAType);

-- ============================================================================
-- WORK NOTES TABLE
-- ============================================================================
CREATE TABLE WorkNotes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IncidentId INT NOT NULL REFERENCES Incidents(Id) ON DELETE CASCADE,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedBy NVARCHAR(256),
    CreatedById INT REFERENCES Users(Id),
    IsPublic BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX idx_WorkNotes_IncidentId ON WorkNotes(IncidentId);
CREATE INDEX idx_WorkNotes_CreatedDate ON WorkNotes(CreatedDate);

-- ============================================================================
-- ATTACHMENTS TABLE
-- ============================================================================
CREATE TABLE Attachments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IncidentId INT NOT NULL REFERENCES Incidents(Id) ON DELETE CASCADE,
    FileName NVARCHAR(500) NOT NULL,
    FilePath NVARCHAR(1000) NOT NULL,
    ContentType NVARCHAR(100),
    FileSize BIGINT,
    UploadedBy NVARCHAR(256),
    UploadedById INT REFERENCES Users(Id),
    UploadedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    IsDeleted BIT NOT NULL DEFAULT 0
);

CREATE INDEX idx_Attachments_IncidentId ON Attachments(IncidentId);

-- ============================================================================
-- CHANGES TABLE
-- ============================================================================
CREATE TABLE Changes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Number NVARCHAR(20) NOT NULL UNIQUE,
    Title NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX),
    ChangeType NVARCHAR(50) NOT NULL,  -- 'Standard', 'Emergency', 'Normal'
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    Priority NVARCHAR(10),
    ScheduledStart DATETIME NOT NULL,
    ScheduledEnd DATETIME NOT NULL,
    AssignedTo NVARCHAR(256),
    RiskLevel NVARCHAR(20),  -- 'Low', 'Medium', 'High', 'Critical'
    IsBlackout BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(256),
    CreatedById INT REFERENCES Users(Id)
);

CREATE INDEX idx_Changes_Number ON Changes(Number);
CREATE INDEX idx_Changes_Status ON Changes(Status);
CREATE INDEX idx_Changes_ScheduledStart ON Changes(ScheduledStart);
CREATE INDEX idx_Changes_ChangeType ON Changes(ChangeType);

-- ============================================================================
-- AI INSIGHTS TABLE
-- ============================================================================
CREATE TABLE AIInsights (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IncidentId INT NOT NULL REFERENCES Incidents(Id) ON DELETE CASCADE,
    InsightType NVARCHAR(50) NOT NULL,  -- 'Summary', 'RootCause', 'Recommendation'
    Content NVARCHAR(MAX) NOT NULL,
    Confidence DECIMAL(3,2),  -- 0.00 to 1.00
    GeneratedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    IsAccurate BIT,
    FeedbackScore INT  -- 1-5 rating
);

CREATE INDEX idx_AIInsights_IncidentId ON AIInsights(IncidentId);
CREATE INDEX idx_AIInsights_InsightType ON AIInsights(InsightType);

-- ============================================================================
-- AUDIT LOG TABLE
-- ============================================================================
CREATE TABLE AuditLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT REFERENCES Users(Id),
    Action NVARCHAR(100) NOT NULL,  -- 'Create', 'Update', 'Delete', 'View'
    EntityType NVARCHAR(100) NOT NULL,
    EntityId INT,
    Changes NVARCHAR(MAX),  -- JSON serialized changes
    IPAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX idx_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX idx_AuditLogs_Action ON AuditLogs(Action);
CREATE INDEX idx_AuditLogs_EntityType ON AuditLogs(EntityType);
CREATE INDEX idx_AuditLogs_CreatedDate ON AuditLogs(CreatedDate);

-- ============================================================================
-- NOTIFICATIONS TABLE
-- ============================================================================
CREATE TABLE Notifications (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    IncidentId INT REFERENCES Incidents(Id) ON DELETE CASCADE,
    NotificationType NVARCHAR(50) NOT NULL,  -- 'P1Alert', 'SLAWarning', 'Assignment'
    Title NVARCHAR(256) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    ReadDate DATETIME
);

CREATE INDEX idx_Notifications_UserId ON Notifications(UserId);
CREATE INDEX idx_Notifications_IsRead ON Notifications(IsRead);
CREATE INDEX idx_Notifications_CreatedDate ON Notifications(CreatedDate);

-- ============================================================================
-- PERFORMANCE METRICS TABLE
-- ============================================================================
CREATE TABLE PerformanceMetrics (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TeamMemberId INT NOT NULL REFERENCES TeamMembers(Id) ON DELETE CASCADE,
    MetricDate DATE NOT NULL,
    TicketsCreated INT DEFAULT 0,
    TicketsResolved INT DEFAULT 0,
    TicketsClosed INT DEFAULT 0,
    AverageResolutionTime DECIMAL(10,2),  -- Minutes
    SLAAchievementPercent DECIMAL(5,2),
    FirstResponseTimeAvg DECIMAL(10,2),  -- Minutes
    CustomerSatisfaction DECIMAL(3,2),  -- 0.00-5.00
    RecordedDate DATETIME NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX idx_PerformanceMetrics_TeamMemberId ON PerformanceMetrics(TeamMemberId);
CREATE INDEX idx_PerformanceMetrics_MetricDate ON PerformanceMetrics(MetricDate);

-- ============================================================================
-- VIEWS FOR COMMON QUERIES
-- ============================================================================

-- Active incidents by priority
CREATE VIEW v_ActiveIncidentsByPriority AS
SELECT 
    Priority,
    State,
    COUNT(*) as Count,
    AVG(DATEDIFF(HOUR, CreatedDate, GETUTCDATE())) as AvgAgeHours
FROM Incidents
WHERE State NOT IN ('Resolved', 'Closed')
GROUP BY Priority, State;

-- Team performance summary
CREATE VIEW v_TeamPerformanceSummary AS
SELECT 
    tm.Id,
    tm.Name,
    tm.Email,
    tm.AssignmentGroup,
    COUNT(i.Id) as TotalIncidents,
    SUM(CASE WHEN i.State = 'Resolved' THEN 1 ELSE 0 END) as ResolvedIncidents,
    CONVERT(DECIMAL(5,2), 
        CASE WHEN COUNT(i.Id) > 0 
            THEN (SUM(CASE WHEN i.State = 'Resolved' THEN 1 ELSE 0 END) * 100.0) / COUNT(i.Id)
            ELSE 0
        END) as ResolutionRate,
    AVG(CAST(DATEDIFF(HOUR, i.CreatedDate, 
        CASE WHEN i.ResolvedDate IS NOT NULL THEN i.ResolvedDate ELSE GETUTCDATE() END) AS DECIMAL)) as AvgResolutionHours
FROM TeamMembers tm
LEFT JOIN Incidents i ON i.AssignedTo = tm.Email
WHERE tm.IsActive = 1
GROUP BY tm.Id, tm.Name, tm.Email, tm.AssignmentGroup;

-- SLA status overview
CREATE VIEW v_SLAStatusOverview AS
SELECT 
    Priority,
    SLAStatus,
    COUNT(*) as Count,
    CONVERT(DECIMAL(5,2), (COUNT(*) * 100.0) / 
        (SELECT COUNT(*) FROM Incidents WHERE State NOT IN ('Resolved', 'Closed'))) as PercentageOfOpen
FROM Incidents
WHERE State NOT IN ('Resolved', 'Closed')
GROUP BY Priority, SLAStatus;

-- ============================================================================
-- STORED PROCEDURES FOR COMMON OPERATIONS
-- ============================================================================

-- Get dashboard metrics
CREATE PROCEDURE sp_GetDashboardMetrics
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM Incidents WHERE State NOT IN ('Resolved', 'Closed')) as TotalOpen,
        (SELECT COUNT(*) FROM Incidents WHERE Priority = 'P1' AND State NOT IN ('Resolved', 'Closed')) as CriticalOpen,
        (SELECT COUNT(*) FROM Incidents WHERE SLAStatus = 'Breached') as SLABreached,
        (SELECT COUNT(*) FROM Incidents WHERE ResolvedDate >= CAST(GETUTCDATE() AS DATE)) as ResolvedToday,
        (SELECT COUNT(*) FROM Incidents WHERE AssignedTo IS NULL AND State NOT IN ('Resolved', 'Closed')) as Unassigned
END;

-- Get incidents with filters
CREATE PROCEDURE sp_GetIncidents
    @Priority NVARCHAR(10) = NULL,
    @State NVARCHAR(50) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        Id, Number, ShortDescription, Priority, State, 
        AssignedTo, Caller, SLAStatus, CreatedDate, UpdatedDate
    FROM Incidents
    WHERE 
        (@Priority IS NULL OR Priority = @Priority) AND
        (@State IS NULL OR State = @State)
    ORDER BY CreatedDate DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) as TotalCount
    FROM Incidents
    WHERE 
        (@Priority IS NULL OR Priority = @Priority) AND
        (@State IS NULL OR State = @State);
END;

-- Update SLA status
CREATE PROCEDURE sp_UpdateSLAStatus
    @IncidentId INT
AS
BEGIN
    DECLARE @ResponseTargetDate DATETIME;
    DECLARE @ResolutionTargetDate DATETIME;
    DECLARE @Priority NVARCHAR(10);
    
    -- Get incident priority
    SELECT @Priority = Priority FROM Incidents WHERE Id = @IncidentId;
    
    -- Calculate SLA targets based on priority
    SELECT @ResponseTargetDate = 
        CASE @Priority
            WHEN 'P1' THEN DATEADD(HOUR, 1, CreatedDate)
            WHEN 'P2' THEN DATEADD(HOUR, 4, CreatedDate)
            WHEN 'P3' THEN DATEADD(HOUR, 8, CreatedDate)
            ELSE DATEADD(HOUR, 24, CreatedDate)
        END,
        @ResolutionTargetDate =
        CASE @Priority
            WHEN 'P1' THEN DATEADD(HOUR, 4, CreatedDate)
            WHEN 'P2' THEN DATEADD(HOUR, 12, CreatedDate)
            WHEN 'P3' THEN DATEADD(HOUR, 24, CreatedDate)
            ELSE DATEADD(HOUR, 48, CreatedDate)
        END
    FROM Incidents
    WHERE Id = @IncidentId;
    
    -- Update SLA status
    UPDATE Incidents
    SET SLAStatus = 
        CASE 
            WHEN @ResolutionTargetDate < GETUTCDATE() THEN 'Breached'
            WHEN DATEDIFF(HOUR, GETUTCDATE(), @ResolutionTargetDate) < 4 THEN 'At Risk'
            ELSE 'On Track'
        END
    WHERE Id = @IncidentId;
END;

-- ============================================================================
-- SECURITY & CONSTRAINTS
-- ============================================================================

-- Add foreign key constraints
ALTER TABLE Incidents ADD CONSTRAINT FK_Incidents_CreatedBy FOREIGN KEY (CreatedById) REFERENCES Users(Id);
ALTER TABLE Incidents ADD CONSTRAINT FK_Incidents_UpdatedBy FOREIGN KEY (UpdatedById) REFERENCES Users(Id);

-- Add check constraints for data validation
ALTER TABLE SLAMetrics ADD CONSTRAINT CK_SLAMetrics_PercentageComplete CHECK (PercentageComplete >= 0 AND PercentageComplete <= 100);
ALTER TABLE PerformanceMetrics ADD CONSTRAINT CK_PerformanceMetrics_SLA CHECK (SLAAchievementPercent >= 0 AND SLAAchievementPercent <= 100);

-- Add default constraints
ALTER TABLE Users ADD CONSTRAINT DF_Users_IsActive DEFAULT 1 FOR IsActive;
ALTER TABLE TeamMembers ADD CONSTRAINT DF_TeamMembers_IsActive DEFAULT 1 FOR IsActive;

-- ============================================================================
-- MAINTENANCE JOBS (Recommendations)
-- ============================================================================

/*
-- Daily: Purge old audit logs (keep 90 days)
DELETE FROM AuditLogs WHERE CreatedDate < DATEADD(DAY, -90, GETUTCDATE());

-- Daily: Update SLA statuses
EXEC sp_UpdateSLAStatus @IncidentId = NULL;

-- Weekly: Update team member metrics
UPDATE TeamMembers SET
    TicketsAssigned = (SELECT COUNT(*) FROM Incidents WHERE AssignedTo = Email AND State NOT IN ('Resolved', 'Closed')),
    TicketsResolved = (SELECT COUNT(*) FROM Incidents WHERE AssignedTo = Email AND State = 'Resolved'),
    AverageResolutionTime = (SELECT AVG(DATEDIFF(MINUTE, CreatedDate, ResolvedDate)) FROM Incidents WHERE AssignedTo = Email AND ResolvedDate IS NOT NULL);

-- Index maintenance
ALTER INDEX ALL ON Incidents REBUILD;
ALTER INDEX ALL ON WorkNotes REBUILD;
*/

-- ============================================================================
-- END OF SCHEMA
-- ============================================================================
