using Webby.Core.Shared;

namespace Webby.Modules.Security.Shared
{
    public sealed class UserStatus : SmartEnum<UserStatus>
    {
        public UserStatus(string value) : base(value)
        {
        }

        public static readonly UserStatus Active = new("ACTIVE");
        public static readonly UserStatus Disabled = new("DISABLED");
        public static readonly UserStatus Locked = new("LOCKED");
    }
}
