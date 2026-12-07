using Microsoft.EntityFrameworkCore;
using Webby.Core.Data;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Infrastructure.Data
{
    public class CmsDbContext : WebbyDbContextBase
    {
        protected override string ModuleSchemaName => "cms";

        public CmsDbContext(DbContextOptions<CmsDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Page> Pages => Set<Page>();
    }
}
