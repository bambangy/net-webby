using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Platform;

namespace Webby.Core.Web.Platform
{
    public static class WebbyPlatformExtensions
    {
        /// <summary>
        /// Registers <see cref="IClientPlatformAccessor"/> (and the <see cref="IHttpContextAccessor"/>
        /// it reads from) plus <see cref="WebbyPlatformRoutingOptions"/>. Called automatically by
        /// <c>AddWebbyWebModules</c> — only call this directly if wiring up Core.Web's MVC toolkit
        /// without going through that extension.
        /// </summary>
        public static IServiceCollection AddWebbyClientPlatform(
            this IServiceCollection services,
            Action<WebbyPlatformRoutingOptions>? configurePlatformRouting = null)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IClientPlatformAccessor, HttpClientPlatformAccessor>();

            if (configurePlatformRouting is not null)
            {
                services.Configure(configurePlatformRouting);
            }

            return services;
        }

        /// <summary>
        /// Adds <see cref="WebbyClientPlatformRoutingMiddleware"/> to the pipeline. Place it before
        /// <c>UseRouting()</c> (and, if used, before <c>app.MapStaticAssets()</c>'s endpoints are
        /// reached) so a platform redirect can land anywhere, not just within whatever route would
        /// otherwise have matched.
        /// </summary>
        public static IApplicationBuilder UseWebbyClientPlatformRouting(this IApplicationBuilder app)
            => app.UseMiddleware<WebbyClientPlatformRoutingMiddleware>();
    }
}
