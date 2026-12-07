using Webby.Core.Data.Entities;
using Webby.Modules.Security.Shared;

namespace Webby.Modules.Security.Domain.Entities
{
    /// <summary>
    /// Credential-only record — no profile data (display name, avatar, etc. belong to a future
    /// Membership module).
    /// </summary>
    public sealed class SecurityUser : AuditableEntity
    {
        public required string UserName { get; set; }
        public required string NormalizedUserName { get; set; }
        public required byte[] PasswordHash { get; set; }
        public required byte[] PasswordSalt { get; set; }
        public required UserStatus Status { get; set; }
        public DateTime? LastLoginAtUtc { get; set; }
    }
}
