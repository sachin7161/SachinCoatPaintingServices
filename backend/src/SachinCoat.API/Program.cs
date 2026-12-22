
using DotNetEnv;
using Microsoft.AspNetCore.Authorization;
using SachinCoat.API.Middleware;
using SachinCoat.Infrastructure;
using SachinCoat.Infrastructure.Persistence;
using Serilog;
using Microsoft.OpenApi;

Env.Load();

// ============================================================
// Serilog Configuration
// ============================================================

var logLevel =
    Environment.GetEnvironmentVariable("LOG_LEVEL") ?? "Information";

var efCoreLogLevel =
    Environment.GetEnvironmentVariable("EF_CORE_LOG_LEVEL") ?? "Warning";

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        logLevel, true, out var applicationLogLevel))
{
    applicationLogLevel = Serilog.Events.LogEventLevel.Information;
}

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        efCoreLogLevel, true, out var efCoreMinimumLevel))
{
    efCoreMinimumLevel = Serilog.Events.LogEventLevel.Warning;
}

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(applicationLogLevel)
    .MinimumLevel.Override(
        "Microsoft.EntityFrameworkCore",
        efCoreMinimumLevel)
    .MinimumLevel.Override(
        "Microsoft.AspNetCore",
        Serilog.Events.LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/sachincoat-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

// ============================================================
// Builder Configuration
// ============================================================

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

builder.Services.AddControllers();

var adminPolicy = new AuthorizationPolicyBuilder()
    .RequireRole("Admin", "Super Admin")
    .Build();

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = adminPolicy;
    options.FallbackPolicy = adminPolicy;
});

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

// ============================================================
// CORS Configuration
// ============================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ============================================================
// Swagger + JWT Bearer Authorization
// ============================================================

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SachinCoat API",
        Version = "v1",
        Description = "SachinCoat Painting Services API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// ============================================================
// Build Application
// ============================================================

var app = builder.Build();
app.UseCors("AllowAngular");


await DatabaseInitializer.InitializeAsync(app.Services);

// ============================================================
// Middleware Pipeline
// ============================================================

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SachinCoat API v1");
    options.RoutePrefix = "swagger";
});

app.UseStaticFiles();

app.UseHttpsRedirection();

// CORS must run before Authentication and Authorization

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
