using Microsoft.AspNetCore.Http;
using Webby.Core.Contract.Platform;
using Webby.Core.Shared;

namespace Webby.Core.Web.Platform
{
    /// <summary>
    /// Default <see cref="IClientPlatformAccessor"/>: reads the current request's User-Agent off
    /// <see cref="IHttpContextAccessor"/> and parses it with <see cref="ClientPlatformParser"/>.
    /// Registered scoped by <c>AddWebbyWebModules</c> — re-parses per access rather than caching,
    /// since a scoped instance only ever sees one request's <c>HttpContext</c> anyway.
    /// </summary>
    public sealed class HttpClientPlatformAccessor : IClientPlatformAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpClientPlatformAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public ClientPlatformInfo Current
        {
            get
            {
                var userAgent = _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();
                return ClientPlatformParser.Parse(userAgent);
            }
        }
    }
}
