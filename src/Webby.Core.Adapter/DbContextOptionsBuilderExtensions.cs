using Microsoft.EntityFrameworkCore;
using Webby.Core.Data;

namespace Webby.Core.Adapter
{
    public static class DbContextOptionsBuilderExtensions
    {
        public static DbContextOptionsBuilder UseWebbyProvider(
            this DbContextOptionsBuilder builder,
            DatabaseProviderOptions options,
            string migrationsAssembly) => options.Provider switch
        {
            DatabaseProvider.MySql or DatabaseProvider.MariaDb =>
                builder.UseMySql(
                    options.ConnectionString,
                    ServerVersion.AutoDetect(options.ConnectionString),
                    sql => sql.MigrationsAssembly(migrationsAssembly)),
            DatabaseProvider.PostgreSql =>
                builder.UseNpgsql(
                    options.ConnectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly)),
            DatabaseProvider.SqlServer =>
                builder.UseSqlServer(
                    options.ConnectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly)),
            _ => throw new InvalidOperationException($"Unsupported provider: {options.Provider}"),
        };
    }
}
