using Microsoft.EntityFrameworkCore;
using Webby.Core.Contract;
using Webby.Core.Contract.Security;
using Webby.Core.Data;
using Webby.Modules.Security.Domain.Entities;

namespace Webby.Modules.Security.Infrastructure.Data
{
    public class SecurityDbContext : WebbyDbContextBase
    {
        protected override string ModuleSchemaName => "security";

        // Used by the Migrator, which constructs this directly outside DI.
        public SecurityDbContext(DbContextOptions<SecurityDbContext> options) : base(options)
        {
        }

        // Picked automatically by AddDbContext/ActivatorUtilities when running under DI, so audit
        // stamping (WebbyDbContextBase.ApplyAuditInformation) has a real current user and clock.
        public SecurityDbContext(DbContextOptions<SecurityDbContext> options, ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)
            : base(options, currentUserService, dateTimeProvider)
        {
        }

        public DbSet<SecurityUser> Users => Set<SecurityUser>();
    }
}
