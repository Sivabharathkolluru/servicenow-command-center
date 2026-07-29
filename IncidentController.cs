using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Security.Claims;
using ServiceNowCommandCenter.API.Data;
using ServiceNowCommandCenter.API.DTOs;
using ServiceNowCommandCenter.API.Services;

namespace ServiceNowCommandCenter.API.Controllers
{
    /// <summary>
    /// Incidents API Controller
    /// Handles all incident-related operations including CRUD, filtering, and AI analysis
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class IncidentsController : ControllerBase
    {
        private readonly CommandCenterContext _context;
        private readonly IServiceNowService _serviceNowService;
        private readonly IAIService _aiService;
        private readonly ISLACalculationService _slaService;
        private readonly IDuplicateDetectionService _duplicateService;
        private readonly ILogger<IncidentsController> _logger;

        public IncidentsController(
            CommandCenterContext context,
            IServiceNowService serviceNowService,
            IAIService aiService,
            ISLACalculationService slaService,
            IDuplicateDetectionService duplicateService,
            ILogger<IncidentsController> logger)
        {
            _context = context;
            _serviceNowService = serviceNowService;
            _aiService = aiService;
            _slaService = slaService;
            _duplicateService = duplicateService;
            _logger = logger;
        }

        /// <summary>
        /// Get all incidents with advanced filtering and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedResponse<IncidentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaginatedResponse<IncidentDto>>> GetIncidents(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? priority = null,
            [FromQuery] string? state = null,
            [FromQuery] string? assignmentGroup = null,
            [FromQuery] string? searchQuery = null,
            [FromQuery] string? sortBy = "created",
            [FromQuery] bool ascending = false,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Fetching incidents with filters - Priority: {Priority}, State: {State}, Page: {Page}", 
                    priority ?? "All", state ?? "All", page);

                if (page < 1 || pageSize < 1 || pageSize > 100)
                    return BadRequest("Page must be >= 1 and pageSize must be between 1 and 100");

                // Build query
                var query = _context.Incidents.AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(priority))
                    query = query.Where(i => i.Priority == priority);

                if (!string.IsNullOrWhiteSpace(state))
                    query = query.Where(i => i.State == state);

                if (!string.IsNullOrWhiteSpace(assignmentGroup))
                    query = query.Where(i => i.AssignmentGroupId.ToString() == assignmentGroup);

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    var searchLower = searchQuery.ToLower();
                    query = query.Where(i =>
                        i.Number.ToLower().Contains(searchLower) ||
                        i.ShortDescription.ToLower().Contains(searchLower) ||
                        i.Caller!.ToLower().Contains(searchLower) ||
                        i.Description.ToLower().Contains(searchLower)
                    );
                }

                // Apply sorting
                query = sortBy?.ToLower() switch
                {
                    "priority" => ascending ? query.OrderBy(i => i.Priority) : query.OrderByDescending(i => i.Priority),
                    "state" => ascending ? query.OrderBy(i => i.State) : query.OrderByDescending(i => i.State),
                    "updated" => ascending ? query.OrderBy(i => i.UpdatedDate) : query.OrderByDescending(i => i.UpdatedDate),
                    _ => ascending ? query.OrderBy(i => i.CreatedDate) : query.OrderByDescending(i => i.CreatedDate),
                };

                // Get total count
                var totalCount = await query.CountAsync(cancellationToken);
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Paginate
                var incidents = await query
                    .Include(i => i.SLAMetrics)
                    .Include(i => i.WorkNotes)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(i => new IncidentDto
                    {
                        Id = i.Id,
                        Number = i.Number,
                        ShortDescription = i.ShortDescription,
                        Description = i.Description,
                        Priority = i.Priority,
                        State = i.State,
                        AssignedTo = i.AssignedTo,
                        Category = i.Category,
                        Caller = i.Caller,
                        SLAStatus = i.SLAStatus,
                        CreatedDate = i.CreatedDate,
                        UpdatedDate = i.UpdatedDate,
                        ResolvedDate = i.ResolvedDate,
                        WorkNoteCount = i.WorkNotes.Count
                    })
                    .ToListAsync(cancellationToken);

                return Ok(new PaginatedResponse<IncidentDto>
                {
                    Data = incidents,
                    Page = page,
                    PageSize = pageSize,
                    Total = totalCount,
                    TotalPages = totalPages
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching incidents");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get incident by ID with all details
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IncidentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IncidentDetailDto>> GetIncident(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var incident = await _context.Incidents
                    .Include(i => i.SLAMetrics)
                    .Include(i => i.WorkNotes)
                    .Include(i => i.Attachments)
                    .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

                if (incident == null)
                    return NotFound("Incident not found");

                // Log view
                LogAuditTrail("View", "Incident", id);

                var dto = new IncidentDetailDto
                {
                    Id = incident.Id,
                    Number = incident.Number,
                    ShortDescription = incident.ShortDescription,
                    Description = incident.Description,
                    Priority = incident.Priority,
                    State = incident.State,
                    AssignedTo = incident.AssignedTo,
                    Category = incident.Category,
                    SubCategory = incident.SubCategory,
                    Caller = incident.Caller,
                    SLAStatus = incident.SLAStatus,
                    CreatedDate = incident.CreatedDate,
                    UpdatedDate = incident.UpdatedDate,
                    ResolvedDate = incident.ResolvedDate,
                    SLAMetrics = incident.SLAMetrics.Select(s => new SLAMetricDto
                    {
                        Id = s.Id,
                        SLAType = s.SLAType,
                        Status = s.Status,
                        TargetDateTime = s.TargetDateTime,
                        PercentageComplete = s.PercentageComplete
                    }).ToList(),
                    WorkNotes = incident.WorkNotes.Select(w => new WorkNoteDto
                    {
                        Id = w.Id,
                        Content = w.Content,
                        CreatedBy = w.CreatedBy,
                        CreatedDate = w.CreatedDate,
                        IsPublic = w.IsPublic
                    }).ToList(),
                    AttachmentCount = incident.Attachments.Count
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching incident {IncidentId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new incident
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IncidentDto>> CreateIncident(
            [FromBody] CreateIncidentDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var incident = new Incident
                {
                    Number = GenerateIncidentNumber(),
                    ShortDescription = dto.ShortDescription,
                    Description = dto.Description,
                    Priority = dto.Priority ?? "P4",
                    State = "New",
                    Caller = dto.Caller,
                    Category = dto.Category,
                    ConfigurationItem = dto.ConfigurationItem,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                _context.Incidents.Add(incident);
                await _context.SaveChangesAsync(cancellationToken);

                // Sync to ServiceNow if enabled
                _ = _serviceNowService.CreateIncidentAsync(incident, cancellationToken);

                // Log audit trail
                LogAuditTrail("Create", "Incident", incident.Id);

                _logger.LogInformation("Incident {IncidentNumber} created successfully", incident.Number);

                return CreatedAtAction(nameof(GetIncident), new { id = incident.Id },
                    MapToDto(incident));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating incident");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an incident
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IncidentDto>> UpdateIncident(
            int id,
            [FromBody] UpdateIncidentDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var incident = await _context.Incidents.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
                if (incident == null)
                    return NotFound("Incident not found");

                // Track changes for audit
                var changes = new Dictionary<string, object>();

                if (!string.IsNullOrWhiteSpace(dto.State) && incident.State != dto.State)
                {
                    changes["State"] = incident.State;
                    incident.State = dto.State;
                }

                if (!string.IsNullOrWhiteSpace(dto.Priority) && incident.Priority != dto.Priority)
                {
                    changes["Priority"] = incident.Priority;
                    incident.Priority = dto.Priority;
                }

                if (!string.IsNullOrWhiteSpace(dto.AssignedTo) && incident.AssignedTo != dto.AssignedTo)
                {
                    changes["AssignedTo"] = incident.AssignedTo;
                    incident.AssignedTo = dto.AssignedTo;
                }

                incident.UpdatedDate = DateTime.UtcNow;

                if (dto.State == "Resolved")
                    incident.ResolvedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);

                // Log audit trail with changes
                LogAuditTrail("Update", "Incident", id, changes);

                _logger.LogInformation("Incident {IncidentNumber} updated", incident.Number);

                return Ok(MapToDto(incident));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating incident {IncidentId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Find potential duplicate incidents
        /// </summary>
        [HttpGet("{id}/duplicates")]
        [ProducesResponseType(typeof(List<DuplicateResultDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DuplicateResultDto>>> FindDuplicates(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var incident = await _context.Incidents.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
                if (incident == null)
                    return NotFound("Incident not found");

                _logger.LogInformation("Finding duplicates for incident {IncidentId}", id);

                var duplicates = await _duplicateService.FindDuplicateIncidentsAsync(incident, cancellationToken);

                return Ok(duplicates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding duplicates");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get dashboard metrics
        /// </summary>
        [HttpGet("metrics/dashboard")]
        [ProducesResponseType(typeof(DashboardMetricsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<DashboardMetricsDto>> GetDashboardMetrics(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var incidents = await _context.Incidents.ToListAsync(cancellationToken);

                var metrics = new DashboardMetricsDto
                {
                    TotalOpen = incidents.Count(i => i.State != "Closed"),
                    P1Count = incidents.Count(i => i.Priority == "P1"),
                    P2Count = incidents.Count(i => i.Priority == "P2"),
                    P3Count = incidents.Count(i => i.Priority == "P3"),
                    P4Count = incidents.Count(i => i.Priority == "P4"),
                    SLABreached = incidents.Count(i => i.SLAStatus == "Breached"),
                    ResolvedToday = incidents.Count(i =>
                        i.ResolvedDate.HasValue &&
                        i.ResolvedDate.Value.Date == DateTime.UtcNow.Date),
                    UnassignedCount = incidents.Count(i => string.IsNullOrWhiteSpace(i.AssignedTo))
                };

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching dashboard metrics");
                return StatusCode(500, "Internal server error");
            }
        }

        #region Private Helpers

        private IncidentDto MapToDto(Incident incident)
        {
            return new IncidentDto
            {
                Id = incident.Id,
                Number = incident.Number,
                ShortDescription = incident.ShortDescription,
                Description = incident.Description,
                Priority = incident.Priority,
                State = incident.State,
                AssignedTo = incident.AssignedTo,
                Category = incident.Category,
                Caller = incident.Caller,
                SLAStatus = incident.SLAStatus,
                CreatedDate = incident.CreatedDate,
                UpdatedDate = incident.UpdatedDate,
                ResolvedDate = incident.ResolvedDate,
                WorkNoteCount = 0
            };
        }

        private string GenerateIncidentNumber()
        {
            return $"INC{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        }

        private void LogAuditTrail(string action, string entityType, int entityId, Dictionary<string, object>? changes = null)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var audit = new AuditLog
            {
                UserId = int.TryParse(userId, out var id) ? id : 0,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Changes = changes != null ? System.Text.Json.JsonSerializer.Serialize(changes) : null,
                CreatedDate = DateTime.UtcNow
            };

            _context.AuditLogs.Add(audit);
            _ = _context.SaveChangesAsync();
        }

        #endregion
    }
}

// ============================================================================
// DATA TRANSFER OBJECTS (DTOs)
// ============================================================================

namespace ServiceNowCommandCenter.API.DTOs
{
    public class IncidentDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string? AssignedTo { get; set; }
        public string? Category { get; set; }
        public string? Caller { get; set; }
        public string SLAStatus { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public int WorkNoteCount { get; set; }
    }

    public class IncidentDetailDto : IncidentDto
    {
        public string? SubCategory { get; set; }
        public List<SLAMetricDto> SLAMetrics { get; set; } = new();
        public List<WorkNoteDto> WorkNotes { get; set; } = new();
        public int AttachmentCount { get; set; }
    }

    public class CreateIncidentDto
    {
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Priority { get; set; }
        public string? Caller { get; set; }
        public string? Category { get; set; }
        public string? ConfigurationItem { get; set; }
    }

    public class UpdateIncidentDto
    {
        public string? State { get; set; }
        public string? Priority { get; set; }
        public string? AssignedTo { get; set; }
    }

    public class SLAMetricDto
    {
        public int Id { get; set; }
        public string SLAType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime TargetDateTime { get; set; }
        public int PercentageComplete { get; set; }
    }

    public class WorkNoteDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsPublic { get; set; }
    }

    public class DuplicateResultDto
    {
        public int IncidentId { get; set; }
        public string IncidentNumber { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public decimal SimilarityScore { get; set; }
    }

    public class DashboardMetricsDto
    {
        public int TotalOpen { get; set; }
        public int P1Count { get; set; }
        public int P2Count { get; set; }
        public int P3Count { get; set; }
        public int P4Count { get; set; }
        public int SLABreached { get; set; }
        public int ResolvedToday { get; set; }
        public int UnassignedCount { get; set; }
    }

    public class PaginatedResponse<T>
    {
        public List<T> Data { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }
    }
}
