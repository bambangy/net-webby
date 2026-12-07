using Microsoft.EntityFrameworkCore;
using Webby.Core.Data;
using Webby.Modules.Security.Domain.Entities;

namespace Webby.Modules.Security.Infrastructure.Data
{
    public class SecurityDbContext : WebbyDbContextBase
    {
        protected override string ModuleSchemaName => "security";

        public SecurityDbContext(DbContextOptions<SecurityDbContext> options) : base(options)
        {
        }

        public DbSet<SecurityUser> Users => Set<SecurityUser>();
    }
}
