using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;

namespace ServiceNowCommandCenter.API.Data
{
    /// <summary>
    /// Entity Framework Core DbContext for ServiceNow Command Center
    /// Manages all entities and database interactions
    /// </summary>
    public class CommandCenterContext : DbContext
    {
        public CommandCenterContext(DbContextOptions<CommandCenterContext> options)
            : base(options)
        {
        }

        #region DbSets
        
        // Core Entities
        public DbSet<Incident> Incidents { get; set; } = null!;
        public DbSet<SLAMetric> SLAMetrics { get; set; } = null!;
        public DbSet<TeamMember> TeamMembers { get; set; } = null!;
        public DbSet<Change> Changes { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<WorkNote> WorkNotes { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public DbSet<AIInsight> AIInsights { get; set; } = null!;
        
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ====== INCIDENT CONFIGURATION ======
            modelBuilder.Entity<Incident>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Number).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ShortDescription).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(4000);
                entity.Property(e => e.Priority).IsRequired().HasMaxLength(10);
                entity.Property(e => e.State).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedDate).IsRequired();
                entity.Property(e => e.UpdatedDate).IsRequired();
                entity.Property(e => e.ResolvedDate);
                
                // Indexes for performance
                entity.HasIndex(e => e.Number).IsUnique();
                entity.HasIndex(e => e.Priority);
                entity.HasIndex(e => e.State);
                entity.HasIndex(e => e.AssignmentGroupId);
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => e.SLAStatus);
                
                // Relationships
                entity.HasMany(e => e.WorkNotes)
                    .WithOne(w => w.Incident)
                    .HasForeignKey(w => w.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasMany(e => e.Attachments)
                    .WithOne(a => a.Incident)
                    .HasForeignKey(a => a.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ====== SLA METRIC CONFIGURATION ======
            modelBuilder.Entity<SLAMetric>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.SLAType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                
                entity.HasIndex(e => e.IncidentId);
                entity.HasIndex(e => e.Status);
                
                entity.HasOne(e => e.Incident)
                    .WithMany(i => i.SLAMetrics)
                    .HasForeignKey(e => e.IncidentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ====== TEAM MEMBER CONFIGURATION ======
            modelBuilder.Entity<TeamMember>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.AssignmentGroup).IsRequired().HasMaxLength(100);
                
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.AssignmentGroup);
                entity.HasIndex(e => e.IsActive);
            });

            // ====== CHANGE CONFIGURATION ======
            modelBuilder.Entity<Change>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Number).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(4000);
                entity.Property(e => e.ChangeType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                
                entity.HasIndex(e => e.Number).IsUnique();
                entity.HasIndex(e => e.ScheduledStart);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ChangeType);
            });

            // ====== USER CONFIGURATION ======
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
                
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Role);
            });

            // ====== WORK NOTE CONFIGURATION ======
            modelBuilder.Entity<WorkNote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Content).IsRequired().HasMaxLength(4000);
                entity.Property(e => e.CreatedDate).IsRequired();
                
                entity.HasIndex(e => e.IncidentId);
                entity.HasIndex(e => e.CreatedDate);
            });

            // ====== ATTACHMENT CONFIGURATION ======
            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UploadedDate).IsRequired();
                
                entity.HasIndex(e => e.IncidentId);
            });

            // ====== AUDIT LOG CONFIGURATION ======
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Changes).HasMaxLength(4000);
                entity.Property(e => e.CreatedDate).IsRequired();
                
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Action);
                entity.HasIndex(e => e.EntityType);
                entity.HasIndex(e => e.CreatedDate);
            });

            // ====== AI INSIGHT CONFIGURATION ======
            modelBuilder.Entity<AIInsight>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.IncidentId).IsRequired();
                entity.Property(e => e.InsightType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Content).IsRequired().HasMaxLength(4000);
                entity.Property(e => e.Confidence).HasColumnType("decimal(3,2)");
                entity.Property(e => e.GeneratedDate).IsRequired();
                
                entity.HasIndex(e => e.IncidentId);
                entity.HasIndex(e => e.InsightType);
            });

            // Seed data (optional)
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seed initial data for demonstration
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed team members
            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember
                {
                    Id = 1,
                    Name = "John Smith",
                    Email = "john.smith@company.com",
                    Role = "Engineer",
                    AssignmentGroup = "L2-Support",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                },
                new TeamMember
                {
                    Id = 2,
                    Name = "Sarah Johnson",
                    Email = "sarah.johnson@company.com",
                    Role = "Manager",
                    AssignmentGroup = "L3-Support",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                }
            );
        }
    }

    // ============================================================================
    // ENTITY MODELS
    // ============================================================================

    public class Incident
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = "P4"; // P1, P2, P3, P4
        public string State { get; set; } = "New"; // New, In Progress, Resolved, Closed
        public string? AssignedTo { get; set; }
        public int? AssignmentGroupId { get; set; }
        public string? ConfigurationItem { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Caller { get; set; }
        public string? ContactType { get; set; }
        public string SLAStatus { get; set; } = "At Risk"; // At Risk, Breached, On Track
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public int? TicketCount { get; set; }

        // Navigation properties
        public ICollection<SLAMetric> SLAMetrics { get; set; } = new List<SLAMetric>();
        public ICollection<WorkNote> WorkNotes { get; set; } = new List<WorkNote>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }

    public class SLAMetric
    {
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public string SLAType { get; set; } = string.Empty; // Response, Resolution
        public string Status { get; set; } = string.Empty; // On Track, At Risk, Breached
        public DateTime TargetDateTime { get; set; }
        public DateTime? RemainingTime { get; set; }
        public int PercentageComplete { get; set; }

        public Incident Incident { get; set; } = null!;
    }

    public class TeamMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string AssignmentGroup { get; set; } = string.Empty;
        public int? TicketsAssigned { get; set; }
        public int? TicketsResolved { get; set; }
        public decimal? AverageResolutionTime { get; set; }
        public decimal? SLAAchievementPercent { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
    }

    public class Change
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ChangeType { get; set; } = string.Empty; // Standard, Emergency, Normal
        public string Status { get; set; } = string.Empty; // Pending, Approved, Scheduled, In Progress, Complete
        public DateTime ScheduledStart { get; set; }
        public DateTime ScheduledEnd { get; set; }
        public string? AssignedTo { get; set; }
        public string? RiskLevel { get; set; }
        public bool IsBlackout { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Engineer"; // Admin, Manager, Engineer, ReadOnly
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }

    public class WorkNote
    {
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsPublic { get; set; }

        public Incident Incident { get; set; } = null!;
    }

    public class Attachment
    {
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime UploadedDate { get; set; }

        public Incident Incident { get; set; } = null!;
    }

    public class AuditLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; } = string.Empty; // Create, Update, Delete, View
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string? Changes { get; set; } // JSON serialized changes
        public DateTime CreatedDate { get; set; }
    }

    public class AIInsight
    {
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public string InsightType { get; set; } = string.Empty; // Summary, RootCause, Recommendation
        public string Content { get; set; } = string.Empty;
        public decimal? Confidence { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
