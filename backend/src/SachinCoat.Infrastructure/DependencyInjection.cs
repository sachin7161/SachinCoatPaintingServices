using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SachinCoat.Application.Interfaces;
using SachinCoat.Infrastructure.Identity;
using SachinCoat.Infrastructure.Persistence.Seeder;
using SachinCoat.Infrastructure.Services;
using System.Text;

namespace SachinCoat.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DB_CONNECTION is not configured.");
        }

        // --------------------------------------------
        // Database Context
        // --------------------------------------------


        services.AddDbContext<SachinCoatDbContext>(
            options =>
            {
                options.UseSqlServer(connectionString);

                options.ConfigureWarnings(warnings =>
                    warnings.Ignore(
                        RelationalEventId.PendingModelChangesWarning));
            });


        // --------------------------------------------
        // Services
        // --------------------------------------------

        services.AddScoped<DatabaseScriptService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICityService, CityService>();

        services.AddScoped<IAreaService, AreaService>();

        services.AddScoped<IPincodeService, PincodeService>();

        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IBusinessProfileService, BusinessProfileService>();
       services.AddScoped<IMediaFileService, MediaFileService>();
        services.AddScoped<IBusinessMediaService, BusinessMediaService>();
       services.AddScoped<IClientService, ClientService>();
      services.AddScoped<IContactService, ContactService>();
    services.AddScoped<IServiceService, ServiceService>();
     services.AddScoped<IEnquiryService, EnquiryService>();
services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IProjectMediaService, ProjectMediaService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
       services.AddScoped<IWorkerService, WorkerService>();
        services.AddScoped<IWorkerAssignmentService, WorkerAssignmentService>();
        services.AddScoped<
    IWorkerLocationLogService,
    WorkerLocationLogService>();
        services.AddScoped<
    IWorkerServiceAreaService,
    WorkerServiceAreaService>();

        // --------------------------------------------
        // Identity
        // --------------------------------------------

        services.AddIdentityCore<AppUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<SachinCoatDbContext>();

        // --------------------------------------------
        // JWT Configuration
        // --------------------------------------------

        var jwtSecret =
            Environment.GetEnvironmentVariable("JWT_SECRET");

        var jwtIssuer =
            Environment.GetEnvironmentVariable("JWT_ISSUER");

        var jwtAudience =
            Environment.GetEnvironmentVariable("JWT_AUDIENCE");

        if (string.IsNullOrWhiteSpace(jwtSecret))
        {
            throw new InvalidOperationException(
                "JWT_SECRET is not configured.");
        }

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSecret)),

                    ClockSkew = TimeSpan.Zero
                };
        });

        return services;
    }
}