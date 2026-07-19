using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CozyComfort.Api.Data;

public sealed class CozyComfortDbContextFactory : IDesignTimeDbContextFactory<CozyComfortDbContext>
{
    public CozyComfortDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
        {
            basePath = Path.Combine(basePath, "src", "CozyComfort.Api");
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("CozyComfortDb")
            ?? throw new InvalidOperationException("Connection string 'CozyComfortDb' is missing.");

        var options = new DbContextOptionsBuilder<CozyComfortDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new CozyComfortDbContext(options);
    }
}
