using Microsoft.EntityFrameworkCore;
using Webby.Core.Contract;
using Webby.Core.Contract.Security;
using Webby.Core.Data;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Infrastructure.Data
{
    public class CmsDbContext : WebbyDbContextBase
    {
        protected override string ModuleSchemaName => "cms";

        // Used by the Migrator, which constructs this directly outside DI.
        public CmsDbContext(DbContextOptions<CmsDbContext> options) : base(options)
        {
        }

        // Picked automatically by AddDbContext/ActivatorUtilities when running under DI, so audit
        // stamping (WebbyDbContextBase.ApplyAuditInformation) has a real current user and clock.
        public CmsDbContext(DbContextOptions<CmsDbContext> options, ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)
            : base(options, currentUserService, dateTimeProvider)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Page> Pages => Set<Page>();
    }
}
