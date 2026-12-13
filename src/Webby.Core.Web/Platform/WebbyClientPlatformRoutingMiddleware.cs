using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Webby.Core.Contract.Platform;

namespace Webby.Core.Web.Platform
{
    /// <summary>
    /// Redirects a request to a configured path prefix based on the requester's detected platform
    /// (<see cref="WebbyPlatformRoutingOptions"/>) — e.g. send mobile browsers to a "/mobile" route
    /// tree. Runs as plain middleware (before <c>UseRouting</c>), not an MVC filter, because the
    /// redirect target may fall completely outside whatever route would otherwise have matched.
    /// A no-op when no rule is configured, so adding this to the pipeline is always safe.
    /// </summary>
    public sealed class WebbyClientPlatformRoutingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly WebbyPlatformRoutingOptions _options;

        public WebbyClientPlatformRoutingMiddleware(RequestDelegate next, IOptions<WebbyPlatformRoutingOptions> options)
        {
            _next = next;
            _options = options.Value;
        }

        public Task InvokeAsync(HttpContext context, IClientPlatformAccessor platformAccessor)
        {
            if (_options.Rules.Count > 0 && !LooksLikeStaticAsset(context.Request.Path))
            {
                var platform = platformAccessor.Current;

                foreach (var rule in _options.Rules)
                {
                    if (!context.Request.Path.StartsWithSegments(rule.RedirectPathPrefix) && rule.Matches(platform))
                    {
                        context.Response.Redirect(rule.RedirectPathPrefix + context.Request.Path + context.Request.QueryString);
                        return Task.CompletedTask;
                    }
                }
            }

            return _next(context);
        }

        // Rules redirect whole page requests, not individual asset requests — a mobile-targeted
        // "/css/app.css" would otherwise get rewritten to "/mobile/css/app.css" and 404.
        private static bool LooksLikeStaticAsset(PathString path)
        {
            var value = path.Value;
            if (string.IsNullOrEmpty(value)) return false;

            var lastSegment = value[(value.LastIndexOf('/') + 1)..];
            return lastSegment.Contains('.');
        }
    }
}
