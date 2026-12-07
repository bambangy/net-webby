using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Webby.Core.Contract.Security;
using Webby.Core.Shared;
using Webby.Core.Shared.Enums;
using Webby.Modules.Security.Domain.Repositories;
using Webby.Modules.Security.Infrastructure.Security;
using Webby.Modules.Security.Shared;

namespace Webby.Modules.Security.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly ISecurityUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            ISecurityUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IResultStatus> SignInAsync(string userName, string password, CancellationToken ct = default)
        {
            var normalizedUserName = userName.Trim().ToUpperInvariant();
            var user = await _userRepository.GetByNormalizedUserNameAsync(normalizedUserName, ct);

            if (user is null || !_passwordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            {
                return new ResultStatus
                {
                    Errors = new List<IErrorState> { ErrorState.Make(ErrorCode.InvalidCredentials, "Invalid username or password.") },
                };
            }

            if (user.Status != UserStatus.Active)
            {
                return new ResultStatus
                {
                    Errors = new List<IErrorState> { ErrorState.Make(ErrorCode.UserDisabled, "This account is not active.") },
                };
            }

            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No active HttpContext to sign in against.");

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
            };
            var identity = new ClaimsIdentity(claims, SecurityConstants.AuthScheme);
            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(SecurityConstants.AuthScheme, principal);

            return new ResultStatus();
        }

        public async Task SignOutAsync(CancellationToken ct = default)
        {
            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No active HttpContext to sign out of.");

            await httpContext.SignOutAsync(SecurityConstants.AuthScheme);
        }
    }
}
