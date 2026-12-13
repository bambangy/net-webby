using Microsoft.EntityFrameworkCore;
using Webby.Core.Contract;
using Webby.Core.Contract.Security;
using Webby.Core.Data.Entities;

namespace Webby.Core.Data
{
    public abstract class WebbyDbContextBase : DbContext
    {
        private readonly ICurrentUserService? _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        protected abstract string ModuleSchemaName { get; }

        /// <summary>
        /// Used by code that isn't running through DI (e.g. the Migrator, which constructs module
        /// <c>DbContext</c>s directly) — audit stamping falls back to no current user and the
        /// system clock. A module's own <c>DbContext</c> should still also expose the overload
        /// below, which DI (<c>AddDbContext</c>) picks automatically when
        /// <see cref="ICurrentUserService"/>/<see cref="IDateTimeProvider"/> are registered.
        /// </summary>
        protected WebbyDbContextBase(DbContextOptions options)
            : this(options, currentUserService: null, dateTimeProvider: null)
        {
        }

        protected WebbyDbContextBase(DbContextOptions options, ICurrentUserService? currentUserService, IDateTimeProvider? dateTimeProvider)
            : base(options)
        {
            _currentUserService = currentUserService;
            _dateTimeProvider = dateTimeProvider ?? new SystemDateTimeProvider();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
            modelBuilder.ApplyModuleSchema(ModuleSchemaName, Database.ProviderName);
            modelBuilder.ApplySoftDeleteQueryFilters();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditInformation();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>
        /// Stamps <see cref="IAuditableEntity"/> created/updated columns and turns a delete of an
        /// <see cref="ISoftDeleteEntity"/> into an update (<c>DeletedTime</c>/<c>DeletedBy</c> set,
        /// row kept) instead of an actual <c>DELETE</c> — so a module never has to do either by
        /// hand, and <see cref="ModelBuilderExtensions.ApplySoftDeleteQueryFilters"/> keeps the row
        /// out of normal queries afterwards.
        /// </summary>
        private void ApplyAuditInformation()
        {
            var now = _dateTimeProvider.UtcNow;
            var userName = _currentUserService is { IsAuthenticated: true } ? _currentUserService.UserName : null;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeleteEntity softDeleteEntity)
                {
                    entry.State = EntityState.Modified;
                    softDeleteEntity.DeletedTime = now;
                    softDeleteEntity.DeletedBy = userName;
                    continue;
                }

                if (entry.Entity is IAuditableEntity auditableEntity)
                {
                    if (entry.State == EntityState.Added)
                    {
                        auditableEntity.CreatedTime = now;
                        auditableEntity.CreatedBy = userName ?? "System";
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditableEntity.LastUpdateTime = now;
                        auditableEntity.LastUpdatedBy = userName;
                    }
                }
            }
        }
    }
}
