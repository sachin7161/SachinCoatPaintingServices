using Microsoft.AspNetCore.Identity;
using SachinCoat.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Infrastructure.Persistence.Seeder
{
    public class DatabaseSeeder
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

            // --------------------------------------------
            // Create missing roles
            // --------------------------------------------

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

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
                    Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
                    ?? "Admin@123";

                var adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "SachinCoat Super Admin",
                    EmailConfirmed = true
                };

                var userResult = await userManager.CreateAsync(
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

                // --------------------------------------------
                // Assign Super Admin role
                // --------------------------------------------

                if (roles.Contains(
                    "Super Admin",
                    StringComparer.OrdinalIgnoreCase))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        adminUser,
                        "Super Admin");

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
    }
}
