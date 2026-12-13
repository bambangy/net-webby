using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Diagnostics;

namespace Webby.Core.Web.Diagnostics
{
    public static class WebbyDiagnosticsExtensions
    {
        /// <summary>
        /// Registers <see cref="ICorrelationIdAccessor"/> (and the <see cref="Microsoft.AspNetCore.Http.IHttpContextAccessor"/>
        /// it reads from). Called automatically by <c>AddWebbyWebModules</c>.
        /// </summary>
        public static IServiceCollection AddWebbyCorrelation(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICorrelationIdAccessor, HttpCorrelationIdAccessor>();
            return services;
        }

        /// <summary>
        /// Adds <see cref="CorrelationIdMiddleware"/> to the pipeline. Place it early — before
        /// <c>UseRouting()</c> — so even a request that never reaches a controller still gets
        /// correlated and the header echoed back.
        /// </summary>
        public static IApplicationBuilder UseWebbyCorrelationId(this IApplicationBuilder app)
            => app.UseMiddleware<CorrelationIdMiddleware>();
    }
}
