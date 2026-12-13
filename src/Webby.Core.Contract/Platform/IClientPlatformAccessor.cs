using Webby.Core.Shared;

namespace Webby.Core.Contract.Platform
{
    /// <summary>
    /// Current request's inferred client platform. Implemented in Webby.Core.Web (reads the
    /// current <c>HttpContext</c>'s User-Agent via <see cref="ClientPlatformParser"/>) and
    /// registered automatically by <c>AddWebbyWebModules</c> — a module's controller/service just
    /// takes a constructor dependency on this interface, the same way it would on
    /// <c>ICurrentUserService</c>.
    /// </summary>
    public interface IClientPlatformAccessor
    {
        ClientPlatformInfo Current { get; }
    }
}
