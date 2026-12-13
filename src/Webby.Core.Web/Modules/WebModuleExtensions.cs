using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Modules;
using Webby.Core.Pipeline;
using Webby.Core.Web.Diagnostics;
using Webby.Core.Web.Filters;
using Webby.Core.Web.Platform;

namespace Webby.Core.Web.Modules
{
    /// <summary>
    /// Web-hosting-specific wrapper around Core.Pipeline's generic module bootstrap, so
    /// Presentation.Web registers/maps every Webby.Modules.*.Web module through one pair of calls.
    /// Also registers the cross-module toolkit every module's controllers get for free: the
    /// generic <see cref="WebbyExceptionFilter"/>, platform detection
    /// (<see cref="Contract.Platform.IClientPlatformAccessor"/>), and the flattened area
    /// view-location format.
    /// </summary>
    public static class WebModuleExtensions
    {
        public static IServiceCollection AddWebbyWebModules(
            this IServiceCollection services,
            IConfiguration configuration,
            params IModule[] modules)
            => services.AddWebbyWebModules(configuration, (IEnumerable<IModule>)modules);

        /// <summary>
        /// Same as the <c>params IModule[]</c> overload, but also lets the composition root add its
        /// own exception-type-to-redirect mappings on top of <see cref="WebbyExceptionFilterOptions"/>'s
        /// defaults (e.g. <c>o =&gt; o.Redirect&lt;MyModuleException&gt;("/error/403")</c>), and/or its
        /// own platform-based redirect rules on <see cref="WebbyPlatformRoutingOptions"/> (e.g.
        /// <c>p =&gt; p.When(x =&gt; x.IsMobile, "/mobile")</c>). Platform detection itself
        /// (<see cref="Contract.Platform.IClientPlatformAccessor"/>) is always registered — passing
        /// <c>configurePlatformRouting</c> only adds redirect rules on top of it, and
        /// <see cref="WebbyClientPlatformRoutingMiddleware"/> still needs
        /// <c>app.UseWebbyClientPlatformRouting()</c> in Program.cs to actually run.
        /// </summary>
        public static IServiceCollection AddWebbyWebModules(
            this IServiceCollection services,
            IConfiguration configuration,
            IEnumerable<IModule> modules,
            Action<WebbyExceptionFilterOptions>? configureExceptionHandling = null,
            Action<WebbyPlatformRoutingOptions>? configurePlatformRouting = null)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add<WebbyExceptionFilter>(); // module-independent exception -> redirect/JSON handling for every controller action
            });
            services.AddModules(configuration, modules); // delegates to Core.Pipeline
            services.AddWebbyClientPlatform(configurePlatformRouting);
            services.AddWebbyCorrelation();

            if (configureExceptionHandling is not null)
            {
                services.Configure(configureExceptionHandling);
            }

            // Each module's .Web project IS exactly one area — there's no need for its own
            // Controllers/Views to additionally nest under Areas/{AreaName}/ on disk. Flatten the
            // area view-location search to the same Views/{controller}/{action}.cshtml shape as a
            // non-area project. Trade-off: compiled views from every referenced module RCL are
            // merged into one global view lookup by virtual path — two modules both shipping
            // Views/Account/Login.cshtml WILL collide at runtime. Keep controller names unique
            // across modules (e.g. a module-prefixed controller name) if this becomes a problem.
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.AreaViewLocationFormats.Clear();
                options.AreaViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
            });

            return services;
        }

        public static IEndpointRouteBuilder UseWebbyWebModules(this IEndpointRouteBuilder endpoints)
            => endpoints.UseModules(); // delegates to Core.Pipeline
    }
}
