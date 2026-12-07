using Microsoft.EntityFrameworkCore;

namespace Webby.Core.Data
{
    public static class ModelBuilderExtensions
    {
        private static readonly HashSet<string> SchemaCapableProviders = new()
        {
            "Npgsql.EntityFrameworkCore.PostgreSQL",
            "Microsoft.EntityFrameworkCore.SqlServer",
        };

        /// <summary>
        /// Isolates a module's tables within the single shared database: uses a real schema on
        /// providers that support one (Postgres/SQL Server), or a table-name prefix otherwise
        /// (MySQL/MariaDB via Pomelo, which has no separate-schema concept).
        /// </summary>
        public static ModelBuilder ApplyModuleSchema(this ModelBuilder modelBuilder, string moduleSchemaName, string? providerName)
        {
            if (providerName is not null && SchemaCapableProviders.Contains(providerName))
            {
                modelBuilder.HasDefaultSchema(moduleSchemaName);
                return modelBuilder;
            }

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (tableName is not null && !tableName.StartsWith(moduleSchemaName + "_", StringComparison.Ordinal))
                {
                    entityType.SetTableName($"{moduleSchemaName}_{tableName}");
                }
            }

            return modelBuilder;
        }
    }
}
