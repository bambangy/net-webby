using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Webby.Core.Data.HealthChecks
{
    public static class WebbyHealthCheckExtensions
    {
        /// <summary>
        /// Adds a <see cref="WebbyDbContextHealthCheck{TContext}"/> for a module's own
        /// <c>DbContext</c> — call from that module's <c>IModule.RegisterServices</c>, e.g.
        /// <c>services.AddHealthChecks().AddWebbyDbContextCheck&lt;SecurityDbContext&gt;("security-db")</c>.
        /// Safe to call once per module even though each calls <c>AddHealthChecks()</c> itself —
        /// it's idempotent and checks accumulate across calls.
        /// </summary>
        public static IHealthChecksBuilder AddWebbyDbContextCheck<TContext>(this IHealthChecksBuilder builder, string name)
            where TContext : DbContext
        {
            return builder.AddCheck<WebbyDbContextHealthCheck<TContext>>(name, tags: new[] { "database", "ready" });
        }
    }
}
