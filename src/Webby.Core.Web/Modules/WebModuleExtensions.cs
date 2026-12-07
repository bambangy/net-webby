using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Modules;
using Webby.Core.Pipeline;

namespace Webby.Core.Web.Modules
{
    /// <summary>
    /// Web-hosting-specific wrapper around Core.Pipeline's generic module bootstrap, so
    /// Presentation.Web registers/maps every Webby.Modules.*.Web module through one pair of calls.
    /// </summary>
    public static class WebModuleExtensions
    {
        public static IServiceCollection AddWebbyWebModules(
            this IServiceCollection services,
            IConfiguration configuration,
            params IModule[] modules)
        {
            services.AddControllersWithViews(); // auto-discovers [Area] controllers/views from each module's RCL
            services.AddModules(configuration, modules); // delegates to Core.Pipeline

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
