using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SachinCoat.Infrastructure.Persistence.Seeder;

public class SachinCoatDbContextFactory
    : IDesignTimeDbContextFactory<SachinCoatDbContext>
{
    public SachinCoatDbContext CreateDbContext(string[] args)
    {
        Env.Load();

        var connectionString =
            Environment.GetEnvironmentVariable("DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DB_CONNECTION is not configured.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<SachinCoatDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new SachinCoatDbContext(
            optionsBuilder.Options);
    }
}