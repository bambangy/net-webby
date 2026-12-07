using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Webby.Core.Adapter;
using Webby.Core.Data;
using Webby.Modules.Security.Infrastructure.Data;

namespace Webby.Presentation.Migrator.DesignTime
{
    /// <summary>
    /// Lets `dotnet ef migrations add/database update` construct SecurityDbContext without
    /// starting the full web host — discovered by EF's design-time tooling via this startup project.
    /// </summary>
    public class SecurityDbContextFactory : IDesignTimeDbContextFactory<SecurityDbContext>
    {
        public SecurityDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .Build();

            var dbOptions = configuration.GetSection("Database").Get<DatabaseProviderOptions>()
                ?? throw new InvalidOperationException("Missing Database configuration.");

            var builder = new DbContextOptionsBuilder<SecurityDbContext>();
            builder.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.Security.Infrastructure");

            return new SecurityDbContext(builder.Options);
        }
    }
}
