using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using StackExchange.Redis;

var builder = WebApplicationBuilder.CreateBuilder(args);

// ============================================================================
// LOGGING CONFIGURATION
// ============================================================================
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "ServiceNow Command Center API")
    .CreateLogger();

builder.Host.UseSerilog();

// ============================================================================
// SERVICES REGISTRATION
// ============================================================================

// Add database context
builder.Services.AddDbContext<CommandCenterContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(300);
        sqlOptions.EnableRetryOnFailure();
    });
});

// Add Redis caching
var redisConnection = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redisConnection))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "CommandCenter:";
    });
}
else
{
    builder.Services.AddMemoryCache();
}

// Add authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", corsPolicyBuilder =>
    {
        corsPolicyBuilder
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:5173",
                builder.Configuration["Frontend:Url"] ?? ""
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Add SignalR
builder.Services.AddSignalR();

// Add controllers
builder.Services.AddControllers();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ServiceNow Command Center API",
        Version = "v1",
        Description = "Enterprise IT Operations Management API",
    });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add application services
builder.Services.AddScoped<IServiceNowService, ServiceNowService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<ISLACalculationService, SLACalculationService>();
builder.Services.AddScoped<IDuplicateDetectionService, DuplicateDetectionService>();
builder.Services.AddScoped<IReportGenerationService, ReportGenerationService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Add HttpClientFactory with Polly resilience
builder.Services.AddHttpClient<ServiceNowClient>()
    .AddTransientHttpErrorPolicy(p =>
        p.WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt =>
                TimeSpan.FromMilliseconds(Math.Pow(2, retryAttempt) * 100),
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                Log.Warning($"Retrying HTTP request (Attempt {retryCount})");
            }
        )
    );

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<CommandCenterContext>()
    .AddCheck("Redis", () =>
    {
        if (string.IsNullOrEmpty(redisConnection))
            return HealthCheckResult.Unhealthy("Redis not configured");
        
        try
        {
            var connection = ConnectionMultiplexer.Connect(redisConnection);
            return connection.IsConnected ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch
        {
            return HealthCheckResult.Unhealthy("Redis connection failed");
        }
    });

// ============================================================================
// BUILD AND CONFIGURE MIDDLEWARE PIPELINE
// ============================================================================

var app = builder.Build();

// Database migration
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CommandCenterContext>();
    db.Database.Migrate();
}

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ServiceNow Command Center API v1");
        c.RoutePrefix = "api/docs";
    });
}

// Middleware pipeline
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

// Error handling middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

// Audit logging middleware
app.UseMiddleware<AuditLoggingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint
app.MapHealthChecks("/health");

// API Routes
app.MapControllers();

// SignalR Hubs
app.MapHub<CommandCenterHub>("/hub/command-center");

// Default route
app.MapGet("/", () => "ServiceNow Command Center API v1").WithName("Root").WithOpenApi();

// ============================================================================
// STARTUP LOGGING AND INITIALIZATION
// ============================================================================

Log.Information("🚀 ServiceNow Command Center API starting...");
Log.Information($"Environment: {app.Environment.EnvironmentName}");
Log.Information($"Database: {builder.Configuration.GetConnectionString("DefaultConnection")}");

try
{
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ Application terminated unexpectedly");
}
finally
{
    Log.Information("🛑 ServiceNow Command Center API stopped");
    Log.CloseAndFlush();
}
