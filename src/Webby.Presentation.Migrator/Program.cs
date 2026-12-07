using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Webby.Core.Adapter;
using Webby.Core.Data;
using Webby.Modules.Cms.Infrastructure.Data;
using Webby.Modules.Security.Infrastructure.Data;

// appsettings.Development.json carries the real (gitignored) connection string for local dev;
// appsettings.json keeps a committed placeholder.
var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{environment}.json", optional: true)
    .Build();

var dbOptions = configuration.GetSection("Database").Get<DatabaseProviderOptions>()
    ?? throw new InvalidOperationException("Missing Database configuration.");

// One shared database — each entry below migrates its module's own schema/prefixed tables
// within that same database. Append new modules here as they're built (Cms, Membership, ...).
var modules = new List<(string Name, Func<DbContext> ContextFactory)>
{
    ("Security", () =>
    {
        var builder = new DbContextOptionsBuilder<SecurityDbContext>();
        builder.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.Security.Infrastructure");
        return new SecurityDbContext(builder.Options);
    }),
    ("Cms", () =>
    {
        var builder = new DbContextOptionsBuilder<CmsDbContext>();
        builder.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.Cms.Infrastructure");
        return new CmsDbContext(builder.Options);
    }),
};

var requestedModule = args.FirstOrDefault(a => !a.StartsWith("--"));

foreach (var (name, contextFactory) in modules)
{
    if (requestedModule is not null && !string.Equals(requestedModule, name, StringComparison.OrdinalIgnoreCase))
    {
        continue;
    }

    Console.WriteLine($"Migrating module '{name}'...");
    using var context = contextFactory();
    await context.Database.MigrateAsync();
    Console.WriteLine($"Module '{name}' migrated.");
}
