using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class DatabaseScriptService
{
    private const string ScriptResourcePrefix =
        "SachinCoat.Infrastructure.Persistence.DatabaseQueries.";

    private readonly SachinCoatDbContext _context;
    private readonly ILogger<DatabaseScriptService> _logger;

    public DatabaseScriptService(
        SachinCoatDbContext context,
        ILogger<DatabaseScriptService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteScriptsAsync()
    {
        var assembly = typeof(DatabaseScriptService).Assembly;
        var scripts = assembly
            .GetManifestResourceNames()
            .Where(name => name.StartsWith(
                ScriptResourcePrefix,
                StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        if (scripts.Count == 0)
        {
            throw new FileNotFoundException(
                "No embedded database scripts were found in the Infrastructure assembly.");
        }

        foreach (var resourceName in scripts)
        {
            var fileName = resourceName[ScriptResourcePrefix.Length..];

            try
            {
                _logger.LogInformation(
                    "Executing database script: {FileName}",
                    fileName);

                await using var stream =
                    assembly.GetManifestResourceStream(resourceName)
                    ?? throw new FileNotFoundException(
                        $"Database script resource not found: {resourceName}");
                using var reader = new StreamReader(stream);
                var sql = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(sql))
                {
                    _logger.LogWarning(
                        "Skipping empty database script: {FileName}",
                        fileName);

                    continue;
                }

                await _context.Database.ExecuteSqlRawAsync(sql);

                _logger.LogInformation(
                    "Database script executed successfully: {FileName}",
                    fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Database script execution failed: {FileName}",
                    fileName);

                throw;
            }
        }
    }
}