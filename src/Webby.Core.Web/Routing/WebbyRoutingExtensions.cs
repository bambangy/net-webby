using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Webby.Core.Web.Routing
{
    /// <summary>
    /// The non-module parts of Webby's routing: the single conventional "default" route (which
    /// module/controller/action owns "/") and a catch-all fallback for anything no module or the
    /// default route matched. Module routing itself is each <c>IModule.MapEndpoints</c>, wired up
    /// via <see cref="Modules.WebModuleExtensions.UseWebbyWebModules"/> — call that first, then
    /// these, so the default/fallback routes stay lowest-priority.
    /// </summary>
    public static class WebbyRoutingExtensions
    {
        /// <summary>
        /// Maps the conventional "{controller}/{action}/{id?}" route, optionally defaulted into a
        /// module's Area, from <paramref name="options"/>. Returns the same
        /// <see cref="ControllerActionEndpointConventionBuilder"/> <c>MapControllerRoute</c> does, so
        /// callers can still chain e.g. <c>.WithStaticAssets()</c>.
        /// </summary>
        public static ControllerActionEndpointConventionBuilder MapWebbyDefaultRoute(this IEndpointRouteBuilder endpoints, DefaultRouteOptions options)
            => endpoints.MapControllerRoute(
                name: "default",
                pattern: $"{{controller={options.Controller}}}/{{action={options.Action}}}/{{id?}}",
                defaults: string.IsNullOrWhiteSpace(options.Area) ? null : new { area = options.Area });

        /// <summary>
        /// Catch-all for any request no module route and no default route matched. Redirects to
        /// Webby.Core.Web's generic 404 page by default; pass a different path to point elsewhere.
        /// This is a belt-and-braces complement to <c>app.UseStatusCodePagesWithReExecute("/error/{0}")</c>
        /// in Presentation.Web's Program.cs, not a replacement for it.
        /// </summary>
        public static IEndpointConventionBuilder MapWebbyFallback(this IEndpointRouteBuilder endpoints, string redirectPath = "/error/404")
            => endpoints.MapFallback(context =>
            {
                context.Response.Redirect(redirectPath);
                return Task.CompletedTask;
            });
    }
}
