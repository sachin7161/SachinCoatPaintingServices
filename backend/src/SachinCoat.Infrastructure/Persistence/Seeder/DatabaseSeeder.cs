using Microsoft.AspNetCore.Identity;
using SachinCoat.Infrastructure.Identity;

namespace SachinCoat.Infrastructure.Persistence.Seeder;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        SachinCoatDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // --------------------------------------------
        // Read roles from .env
        // --------------------------------------------

        var rolesValue =
            Environment.GetEnvironmentVariable("IDENTITY_ROLES");

        var roles = (rolesValue ?? "Staff")
            .Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries)
            .Select(role => role.Trim())
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        const string superAdminRole = "Super Admin";
        if (!roles.Contains(superAdminRole, StringComparer.OrdinalIgnoreCase))
        {
            roles.Add(superAdminRole);
        }

        // --------------------------------------------
        // Create missing roles
        // --------------------------------------------

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole
                    {
                        Name = role
                    });

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to create role '{role}': {errors}");
                }
            }
        }

        // --------------------------------------------
        // Initial Super Admin
        // --------------------------------------------

        var adminEmail =
            Environment.GetEnvironmentVariable("ADMIN_EMAIL")
            ?? "admin@sachincoat.com";

        var existingAdmin =
            await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin == null)
        {
            // --------------------------------------------
            // Create initial Super Admin user
            // --------------------------------------------

            var adminPassword =
                Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "ADMIN_PASSWORD must be configured before the initial administrator can be created.");
            }

            var adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "SachinCoat Super Admin",
                EmailConfirmed = true
            };

            var userResult =
                await userManager.CreateAsync(
                    adminUser,
                    adminPassword);

            if (!userResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    userResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create initial Super Admin user: {errors}");
            }

            existingAdmin = adminUser;
        }

        if (!await userManager.IsInRoleAsync(existingAdmin, superAdminRole))
        {
            var roleResult = await userManager.AddToRoleAsync(
                existingAdmin,
                superAdminRole);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to assign Super Admin role: {errors}");
            }
        }
    }
}