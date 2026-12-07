using Microsoft.EntityFrameworkCore;
using Webby.Modules.Security.Domain.Entities;
using Webby.Modules.Security.Domain.Repositories;
using Webby.Modules.Security.Infrastructure.Data;

namespace Webby.Modules.Security.Infrastructure.Repositories
{
    public class SecurityUserRepository : ISecurityUserRepository
    {
        private readonly SecurityDbContext _context;

        public SecurityUserRepository(SecurityDbContext context)
        {
            _context = context;
        }

        public Task<SecurityUser?> GetByNormalizedUserNameAsync(string normalizedUserName, CancellationToken ct = default)
            => _context.Users.SingleOrDefaultAsync(u => u.NormalizedUserName == normalizedUserName, ct);

        public async Task AddAsync(SecurityUser user, CancellationToken ct = default)
        {
            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
        }

        public void Update(SecurityUser user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
    }
}
