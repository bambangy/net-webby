using Webby.Core.Shared;

namespace Webby.Core.Contract.Security
{
    public interface IAuthService
    {
        Task<IResultStatus> SignInAsync(string userName, string password, CancellationToken ct = default);

        Task SignOutAsync(CancellationToken ct = default);
    }
}
