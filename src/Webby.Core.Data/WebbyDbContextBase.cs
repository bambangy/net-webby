using Microsoft.EntityFrameworkCore;

namespace Webby.Core.Data
{
    public abstract class WebbyDbContextBase : DbContext
    {
        protected abstract string ModuleSchemaName { get; }

        protected WebbyDbContextBase(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
            modelBuilder.ApplyModuleSchema(ModuleSchemaName, Database.ProviderName);
        }
    }
}
