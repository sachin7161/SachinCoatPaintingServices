using DotNetEnv;
using SachinCoat.API.Middleware;
using SachinCoat.Infrastructure;
using SachinCoat.Infrastructure.Persistence;
using Serilog;
using Serilog;

Env.Load();
// ============================================================
// Serilog Configuration
// ============================================================

var logLevel =
    Environment.GetEnvironmentVariable("LOG_LEVEL")
    ?? "Information";

var efCoreLogLevel =
    Environment.GetEnvironmentVariable("EF_CORE_LOG_LEVEL")
    ?? "Warning";

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        logLevel,
        true,
        out var applicationLogLevel))
{
    applicationLogLevel =
        Serilog.Events.LogEventLevel.Information;
}

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        efCoreLogLevel,
        true,
        out var efCoreMinimumLevel))
{
    efCoreMinimumLevel =
        Serilog.Events.LogEventLevel.Warning;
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




var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();