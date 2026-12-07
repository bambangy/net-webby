using Webby.Modules.Security.Domain.Entities;

namespace Webby.Modules.Security.Domain.Repositories
{
    public interface ISecurityUserRepository
    {
        Task<SecurityUser?> GetByNormalizedUserNameAsync(string normalizedUserName, CancellationToken ct = default);

        Task AddAsync(SecurityUser user, CancellationToken ct = default);

        void Update(SecurityUser user);
    }
}
