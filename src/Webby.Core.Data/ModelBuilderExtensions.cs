using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Webby.Core.Data.Entities;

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

        private static readonly MethodInfo ApplySoftDeleteFilterMethod =
            typeof(ModelBuilderExtensions).GetMethod(nameof(ApplySoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!;

        /// <summary>
        /// Every entity implementing <see cref="ISoftDeleteEntity"/> gets a global query filter
        /// excluding rows with <c>DeletedTime</c> set, so a module's normal queries never need to
        /// repeat <c>Where(e =&gt; e.DeletedTime == null)</c> by hand. Use
        /// <c>IgnoreQueryFilters()</c> on a query that needs to see soft-deleted rows.
        /// </summary>
        public static ModelBuilder ApplySoftDeleteQueryFilters(this ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ISoftDeleteEntity).IsAssignableFrom(entityType.ClrType))
                {
                    ApplySoftDeleteFilterMethod.MakeGenericMethod(entityType.ClrType).Invoke(null, new object[] { modelBuilder });
                }
            }

            return modelBuilder;
        }

        private static void ApplySoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
            where TEntity : class, ISoftDeleteEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e => e.DeletedTime == null);
        }
    }
}
