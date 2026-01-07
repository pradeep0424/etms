using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ETMS.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for <see cref="EtmsDbContext"/>.
/// Used by EF Core tools for migrations.
/// </summary>
public sealed class EtmsDbContextFactory
    : IDesignTimeDbContextFactory<EtmsDbContext>
{
    private const string ApiProjectName = "ETMS.Api";
    private const string ConnectionStringName = "DefaultConnection";

    public EtmsDbContext CreateDbContext(string[] args)
    {
        var basePath = ResolveApiProjectPath();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var options = new DbContextOptionsBuilder<EtmsDbContext>()
            .UseSqlServer(
                configuration.GetConnectionString(ConnectionStringName),
                sql => sql.EnableRetryOnFailure())
            .Options;

        return new EtmsDbContext(options);
    }

    // ---------------- Helpers ----------------

    private static string ResolveApiProjectPath()
    {
        var currentDir = Directory.GetCurrentDirectory();

        // Common structure:
        // /src/ETMS.Infrastructure
        // /src/ETMS.Api
        return Path.Combine(currentDir, "..", ApiProjectName);
    }
}
